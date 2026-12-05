using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using NirmalaAstrology_Web.DAL;
using NirmalaAstrology_Web.Models;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// 5-tier RBAC resolver (Public, Guest, RegisteredFree, Paid, Admin),
    /// server-side Free vs Paid field gating, usage rate limiter, dynamic menu loader,
    /// saved profiles/reports, and audit logger.
    /// </summary>
    public sealed class TierAccessService
    {
        public const string GuestCookieName = "NirmalaGuestToken";

        public static PortalTier ParseTier(string tierCode)
        {
            if (string.IsNullOrWhiteSpace(tierCode)) return PortalTier.Public;
            switch (tierCode.Trim().ToUpperInvariant())
            {
                case "ADMIN": return PortalTier.Admin;
                case "PAID":
                case "PREMIUM": return PortalTier.Paid;
                case "REGISTEREDFREE":
                case "FREE": return PortalTier.RegisteredFree;
                case "GUEST": return PortalTier.Guest;
                default: return PortalTier.Public;
            }
        }

        public UserAccessContext ResolveCurrentUser(HttpContextBase httpContext = null)
        {
            var ctx = httpContext ?? (HttpContext.Current != null ? new HttpContextWrapper(HttpContext.Current) : null);
            var access = new UserAccessContext
            {
                Tier = PortalTier.Public,
                TierCode = "Public",
                PlanName = "Public Visitor",
                DailyCalcLimit = 3,
                MaxSavedProfiles = 0
            };

            if (ctx == null) return access;

            // Check Bearer JWT header first for API calls
            string authHeader = ctx.Request.Headers["Authorization"];
            if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var jwtUser = JwtTokenService.ValidateToken(authHeader.Substring(7).Trim());
                if (jwtUser != null)
                {
                    PopulateAuthenticatedAccess(access, jwtUser.Username, jwtUser.Roles);
                    access.DailyCalcUsed = GetTodayUsageCount(access.ActorKey);
                    return access;
                }
            }

            if (ctx.User != null && ctx.User.Identity != null && ctx.User.Identity.IsAuthenticated)
            {
                var roles = new AuthService().LoadRolesForUsername(ctx.User.Identity.Name);
                PopulateAuthenticatedAccess(access, ctx.User.Identity.Name, roles);
                access.DailyCalcUsed = GetTodayUsageCount(access.ActorKey);
                return access;
            }

            // Guest Trial Cookie
            var guestCookie = ctx.Request.Cookies[GuestCookieName];
            if (guestCookie != null && !string.IsNullOrWhiteSpace(guestCookie.Value))
            {
                access.GuestToken = guestCookie.Value.Trim();
                access.Tier = PortalTier.Guest;
                access.TierCode = "Guest";
                access.PlanName = "Guest Trial";
                access.IsGuest = true;
                access.DailyCalcLimit = GetIntSetting("GuestDailyLimit", 3);
                access.DailyCalcUsed = GetTodayUsageCount(access.ActorKey);
            }

            return access;
        }

        private void PopulateAuthenticatedAccess(UserAccessContext access, string username, string[] roles)
        {
            access.IsAuthenticated = true;
            access.Username = username;
            access.DisplayName = username;

            try
            {
                var user = new AuthService().FindByUsername(username);
                if (user != null)
                {
                    access.UserId = user.UserId;
                    access.DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? user.Username : user.DisplayName;
                }
            }
            catch { }

            bool isAdmin = roles != null && roles.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
            bool isPaidRole = roles != null && roles.Any(r => string.Equals(r, "Paid", StringComparison.OrdinalIgnoreCase));

            if (isAdmin)
            {
                access.Tier = PortalTier.Admin;
                access.TierCode = "Admin";
                access.PlanName = "Super Admin (Full Desktop Suite)";
                access.IsAdmin = true;
                access.IsPaid = true;
                access.DailyCalcLimit = 0;
                access.MaxSavedProfiles = 0;
                access.AllowPdfExport = true;
                access.AllowSaveReports = true;
                access.AllowPremiumArticles = true;
                return;
            }

            // Check active subscription in tbl_subscription
            UserSubscriptionModel sub = access.UserId.HasValue ? GetActiveSubscription(access.UserId.Value) : null;
            if (isPaidRole || sub != null)
            {
                access.Tier = PortalTier.Paid;
                access.TierCode = "Paid";
                access.PlanName = sub != null ? sub.PlanName : "Jyotish Pro";
                access.IsPaid = true;
                access.DailyCalcLimit = 0;
                access.MaxSavedProfiles = 0;
                access.AllowPdfExport = true;
                access.AllowSaveReports = true;
                access.AllowPremiumArticles = true;
                return;
            }

            // Registered Free
            access.Tier = PortalTier.RegisteredFree;
            access.TierCode = "RegisteredFree";
            access.PlanName = "Free Account";
            access.DailyCalcLimit = GetIntSetting("FreeDailyLimit", 15);
            access.MaxSavedProfiles = GetIntSetting("FreeMaxProfiles", 3);
            access.AllowPdfExport = false;
            access.AllowSaveReports = true;
            access.AllowPremiumArticles = false;
        }

        public string ActivateGuestTrial(HttpContextBase httpContext)
        {
            string token = "gt_" + Guid.NewGuid().ToString("N").Substring(0, 16);
            var cookie = new HttpCookie(GuestCookieName, token)
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(1),
                Path = "/"
            };
            httpContext.Response.Cookies.Set(cookie);
            LogAudit(null, "GuestTrial", "GUEST_TRIAL_START", "Guest", token, null, httpContext.Request.UserHostAddress);
            return token;
        }

        public bool IsFieldUnlocked(UserAccessContext user, string moduleCode, string fieldKey)
        {
            if (user != null && (user.IsAdmin || user.IsPaid)) return true;
            var rules = GetFieldTierMap();
            string key = (moduleCode ?? "").ToUpperInvariant() + ":" + (fieldKey ?? "").ToUpperInvariant();
            string tier;
            if (rules.TryGetValue(key, out tier))
            {
                return !string.Equals(tier, "Premium", StringComparison.OrdinalIgnoreCase);
            }
            return true;
        }

        public TieredField<T> GateField<T>(UserAccessContext user, string moduleCode, string fieldKey, Func<T> valueFactory, string lockMessage = null)
        {
            if (IsFieldUnlocked(user, moduleCode, fieldKey))
                return TieredField<T>.Unlocked(valueFactory());
            return TieredField<T>.Locked(lockMessage);
        }

        public Dictionary<string, string> GetFieldTierMap()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT module_code, field_key, tier_level FROM tbl_field_tier_config");
                    foreach (DataRow r in dt.Rows)
                    {
                        string k = Convert.ToString(r["module_code"]).ToUpperInvariant() + ":" + Convert.ToString(r["field_key"]).ToUpperInvariant();
                        map[k] = Convert.ToString(r["tier_level"]);
                    }
                }
            }
            catch { }
            return map;
        }

        public List<FieldTierRuleModel> GetAllFieldRules()
        {
            var list = new List<FieldTierRuleModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT config_id, module_code, field_key, field_label, tier_level FROM tbl_field_tier_config ORDER BY module_code, config_id");
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new FieldTierRuleModel
                        {
                            ConfigId = Convert.ToInt32(r["config_id"]),
                            ModuleCode = Convert.ToString(r["module_code"]),
                            FieldKey = Convert.ToString(r["field_key"]),
                            FieldLabel = Convert.ToString(r["field_label"]),
                            TierLevel = Convert.ToString(r["tier_level"])
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        public void UpdateFieldTier(int configId, string tierLevel)
        {
            string clean = string.Equals(tierLevel, "Premium", StringComparison.OrdinalIgnoreCase) ? "Premium" : "Free";
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_field_tier_config SET tier_level=@T WHERE config_id=@Id",
                    new MySqlParameter("@T", clean),
                    new MySqlParameter("@Id", configId));
            }
        }

        public bool TryConsumeCalculationQuota(UserAccessContext user, string moduleCode, out string limitMessage)
        {
            limitMessage = null;
            if (user == null || user.IsAdmin || user.IsPaid || user.DailyCalcLimit <= 0)
                return true;

            int used = GetTodayUsageCount(user.ActorKey);
            if (used >= user.DailyCalcLimit)
            {
                limitMessage = user.Tier == PortalTier.Guest || user.Tier == PortalTier.Public
                    ? "Daily Guest trial limit (" + user.DailyCalcLimit + "/day) reached. Create a Free account or upgrade to Jyotish Pro for unlimited calculations."
                    : "Daily Free limit (" + user.DailyCalcLimit + "/day) reached. Upgrade to Jyotish Pro for unlimited calculations.";
                return false;
            }

            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery(@"INSERT INTO tbl_usage_counter (actor_key, module_code, usage_date, hit_count)
VALUES (@Actor, @Mod, CURDATE(), 1)
ON DUPLICATE KEY UPDATE hit_count = hit_count + 1",
                        new MySqlParameter("@Actor", user.ActorKey),
                        new MySqlParameter("@Mod", moduleCode ?? "GENERAL"));
                }
                user.DailyCalcUsed = used + 1;
            }
            catch { }
            return true;
        }

        public int GetTodayUsageCount(string actorKey)
        {
            if (string.IsNullOrWhiteSpace(actorKey) || actorKey == "anon") return 0;
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var o = db.ExecuteScalar("SELECT COALESCE(SUM(hit_count),0) FROM tbl_usage_counter WHERE actor_key=@A AND usage_date=CURDATE()",
                        new MySqlParameter("@A", actorKey));
                    return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
                }
            }
            catch { return 0; }
        }

        public List<PortalMenuItem> GetMenuForUser(UserAccessContext user)
        {
            var list = new List<PortalMenuItem>();
            PortalTier userTier = user != null ? user.Tier : PortalTier.Public;
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable(@"SELECT menu_id, menu_key, parent_key, menu_group, title_en, title_hi, icon_class, route_url, sort_order, min_tier, is_desktop_module, is_enabled
FROM tbl_menu
WHERE is_enabled = 1
ORDER BY sort_order, menu_id");
                    foreach (DataRow r in dt.Rows)
                    {
                        var minTier = ParseTier(Convert.ToString(r["min_tier"]));
                        string grp = Convert.ToString(r["menu_group"]);
                        // Hide Admin-only menus from non-admins completely
                        if (minTier == PortalTier.Admin && userTier != PortalTier.Admin)
                            continue;
                        if (string.Equals(grp, "Admin", StringComparison.OrdinalIgnoreCase) && userTier != PortalTier.Admin)
                            continue;
                        // Jyotish Software Suite (Desktop) — Admin only, like full desktop reports
                        if (string.Equals(grp, "Desktop", StringComparison.OrdinalIgnoreCase) && userTier != PortalTier.Admin)
                            continue;

                        string menuKey = Convert.ToString(r["menu_key"]);
                        // Admin: full suite access — hide public Kundli, split kundli modules (use Kundli Generation), Account upsell.
                        if (userTier == PortalTier.Admin)
                        {
                            if (string.Equals(menuKey, "kundli", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "home", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "prashan", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "medium", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "detailed", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "lal", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "varsh", StringComparison.OrdinalIgnoreCase))
                                continue;
                            if (string.Equals(grp, "Account", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "pricing", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(menuKey, "account", StringComparison.OrdinalIgnoreCase))
                                continue;
                        }

                        list.Add(new PortalMenuItem
                        {
                            MenuId = Convert.ToInt32(r["menu_id"]),
                            MenuKey = menuKey,
                            ParentKey = r["parent_key"] == DBNull.Value ? null : Convert.ToString(r["parent_key"]),
                            MenuGroup = grp,
                            TitleEn = Convert.ToString(r["title_en"]),
                            TitleHi = r["title_hi"] == DBNull.Value ? Convert.ToString(r["title_en"]) : Convert.ToString(r["title_hi"]),
                            IconClass = Convert.ToString(r["icon_class"]),
                            RouteUrl = Convert.ToString(r["route_url"]),
                            SortOrder = Convert.ToInt32(r["sort_order"]),
                            MinTier = Convert.ToString(r["min_tier"]),
                            IsDesktopModule = Convert.ToInt32(r["is_desktop_module"]) != 0,
                            IsEnabled = true,
                            IsLockedForUser = userTier != PortalTier.Admin && userTier < minTier
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        public List<PortalPlanModel> GetAllPlans(bool activeOnly = true)
        {
            var list = new List<PortalPlanModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    string sql = activeOnly
                        ? "SELECT * FROM tbl_plan WHERE is_active=1 ORDER BY sort_order, plan_id"
                        : "SELECT * FROM tbl_plan ORDER BY sort_order, plan_id";
                    var dt = db.ExecuteDataTable(sql);
                    foreach (DataRow r in dt.Rows)
                    {
                        var p = new PortalPlanModel
                        {
                            PlanId = Convert.ToInt32(r["plan_id"]),
                            PlanCode = Convert.ToString(r["plan_code"]),
                            PlanName = Convert.ToString(r["plan_name"]),
                            PlanNameHi = r["plan_name_hi"] == DBNull.Value ? "" : Convert.ToString(r["plan_name_hi"]),
                            TierLevel = Convert.ToString(r["tier_level"]),
                            PriceInr = Convert.ToDecimal(r["price_inr"]),
                            DurationDays = Convert.ToInt32(r["duration_days"]),
                            DailyCalcLimit = Convert.ToInt32(r["daily_calc_limit"]),
                            MaxSavedProfiles = Convert.ToInt32(r["max_saved_profiles"]),
                            AllowPdfExport = Convert.ToInt32(r["allow_pdf_export"]) != 0,
                            AllowSaveReports = Convert.ToInt32(r["allow_save_reports"]) != 0,
                            AllowPremiumArticles = Convert.ToInt32(r["allow_premium_articles"]) != 0,
                            IsActive = Convert.ToInt32(r["is_active"]) != 0,
                            SortOrder = Convert.ToInt32(r["sort_order"])
                        };
                        var fj = r["features_json"] == DBNull.Value ? null : Convert.ToString(r["features_json"]);
                        if (!string.IsNullOrWhiteSpace(fj))
                        {
                            try { p.Features = JsonConvert.DeserializeObject<List<string>>(fj) ?? new List<string>(); }
                            catch { }
                        }
                        list.Add(p);
                    }
                }
            }
            catch { }
            return list;
        }

        public UserSubscriptionModel GetActiveSubscription(int userId)
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable(@"SELECT s.subscription_id, s.user_id, s.plan_id, s.status, s.start_utc, s.end_utc, s.gateway_ref, s.auto_renew, p.plan_code, p.plan_name
FROM tbl_subscription s
INNER JOIN tbl_plan p ON p.plan_id = s.plan_id
WHERE s.user_id = @Uid AND s.status = 'Active' AND (s.end_utc IS NULL OR s.end_utc >= UTC_TIMESTAMP())
ORDER BY s.subscription_id DESC LIMIT 1",
                        new MySqlParameter("@Uid", userId));
                    if (dt.Rows.Count == 0) return null;
                    var r = dt.Rows[0];
                    return new UserSubscriptionModel
                    {
                        SubscriptionId = Convert.ToInt32(r["subscription_id"]),
                        UserId = Convert.ToInt32(r["user_id"]),
                        PlanId = Convert.ToInt32(r["plan_id"]),
                        PlanCode = Convert.ToString(r["plan_code"]),
                        PlanName = Convert.ToString(r["plan_name"]),
                        Status = Convert.ToString(r["status"]),
                        StartUtc = Convert.ToDateTime(r["start_utc"]),
                        EndUtc = r["end_utc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["end_utc"]),
                        GatewayRef = r["gateway_ref"] == DBNull.Value ? "" : Convert.ToString(r["gateway_ref"]),
                        AutoRenew = Convert.ToInt32(r["auto_renew"]) != 0
                    };
                }
            }
            catch { return null; }
        }

        public void ActivateSubscription(int userId, int planId, string gatewayRef)
        {
            var plan = GetAllPlans(false).FirstOrDefault(p => p.PlanId == planId);
            if (plan == null) throw new InvalidOperationException("Plan not found.");
            DateTime start = DateTime.UtcNow;
            DateTime? end = plan.DurationDays > 0 ? start.AddDays(plan.DurationDays) : (DateTime?)null;

            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("UPDATE tbl_subscription SET status='Expired' WHERE user_id=@U AND status='Active'",
                    new MySqlParameter("@U", userId));
                db.ExecuteNonQuery(@"INSERT INTO tbl_subscription (user_id, plan_id, status, start_utc, end_utc, gateway_ref)
VALUES (@U, @P, 'Active', @S, @E, @Ref)",
                    new MySqlParameter("@U", userId),
                    new MySqlParameter("@P", planId),
                    new MySqlParameter("@S", start),
                    new MySqlParameter("@E", end.HasValue ? (object)end.Value : DBNull.Value),
                    new MySqlParameter("@Ref", gatewayRef ?? "PORTAL"));
                // Also grant Paid role if paid plan
                if (string.Equals(plan.TierLevel, "Paid", StringComparison.OrdinalIgnoreCase))
                {
                    db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_app_user_role (user_id, role_id)
SELECT @U, role_id FROM tbl_app_role WHERE role_code='Paid' LIMIT 1",
                        new MySqlParameter("@U", userId));
                }
            }
        }

        public List<UserBirthProfileModel> GetUserProfiles(int userId)
        {
            var list = new List<UserBirthProfileModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT * FROM tbl_user_profile WHERE user_id=@U ORDER BY is_primary DESC, created_at DESC",
                        new MySqlParameter("@U", userId));
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new UserBirthProfileModel
                        {
                            ProfileId = Convert.ToInt32(r["profile_id"]),
                            UserId = Convert.ToInt32(r["user_id"]),
                            ProfileName = Convert.ToString(r["profile_name"]),
                            Gender = Convert.ToString(r["gender"]),
                            BirthDate = Convert.ToDateTime(r["birth_date"]),
                            BirthHour = Convert.ToInt32(r["birth_hour"]),
                            BirthMinute = Convert.ToInt32(r["birth_minute"]),
                            PlaceId = r["place_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["place_id"]),
                            PlaceName = Convert.ToString(r["place_name"]),
                            CountryName = Convert.ToString(r["country_name"]),
                            Latitude = Convert.ToDecimal(r["latitude"]),
                            Longitude = Convert.ToDecimal(r["longitude"]),
                            TimeZone = Convert.ToString(r["time_zone"]),
                            IsPrimary = Convert.ToInt32(r["is_primary"]) != 0,
                            CreatedAt = Convert.ToDateTime(r["created_at"])
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        public string SaveUserProfile(UserAccessContext user, UserBirthProfileModel model, out int profileId)
        {
            profileId = 0;
            if (user == null || !user.UserId.HasValue) return "Please sign in to save birth profiles.";
            var existing = GetUserProfiles(user.UserId.Value);
            if (model.ProfileId <= 0 && user.MaxSavedProfiles > 0 && existing.Count >= user.MaxSavedProfiles)
                return "Free plan allows up to " + user.MaxSavedProfiles + " saved profiles. Upgrade to Jyotish Pro for unlimited profiles.";

            using (var db = new DatabaseHelper())
            {
                if (model.ProfileId > 0)
                {
                    db.ExecuteNonQuery(@"UPDATE tbl_user_profile SET
  profile_name=@N, gender=@G, birth_date=@D, birth_hour=@H, birth_minute=@M,
  place_id=@Pid, place_name=@P, country_name=@C, latitude=@Lat, longitude=@Lon, time_zone=@Tz
WHERE profile_id=@Id AND user_id=@U",
                        new MySqlParameter("@N", model.ProfileName),
                        new MySqlParameter("@G", model.Gender ?? "Male"),
                        new MySqlParameter("@D", model.BirthDate.Date),
                        new MySqlParameter("@H", model.BirthHour),
                        new MySqlParameter("@M", model.BirthMinute),
                        new MySqlParameter("@Pid", model.PlaceId.HasValue ? (object)model.PlaceId.Value : DBNull.Value),
                        new MySqlParameter("@P", model.PlaceName ?? "New Delhi"),
                        new MySqlParameter("@C", model.CountryName ?? "India"),
                        new MySqlParameter("@Lat", model.Latitude),
                        new MySqlParameter("@Lon", model.Longitude),
                        new MySqlParameter("@Tz", model.TimeZone ?? "5.5"),
                        new MySqlParameter("@Id", model.ProfileId),
                        new MySqlParameter("@U", user.UserId.Value));
                    profileId = model.ProfileId;
                }
                else
                {
                    profileId = db.ExecuteScalarWithIdentity(@"INSERT INTO tbl_user_profile
  (user_id, profile_name, gender, birth_date, birth_hour, birth_minute, place_id, place_name, country_name, latitude, longitude, time_zone, is_primary)
VALUES (@U, @N, @G, @D, @H, @M, @Pid, @P, @C, @Lat, @Lon, @Tz, @Prim)",
                        new MySqlParameter("@U", user.UserId.Value),
                        new MySqlParameter("@N", model.ProfileName),
                        new MySqlParameter("@G", model.Gender ?? "Male"),
                        new MySqlParameter("@D", model.BirthDate.Date),
                        new MySqlParameter("@H", model.BirthHour),
                        new MySqlParameter("@M", model.BirthMinute),
                        new MySqlParameter("@Pid", model.PlaceId.HasValue ? (object)model.PlaceId.Value : DBNull.Value),
                        new MySqlParameter("@P", model.PlaceName ?? "New Delhi"),
                        new MySqlParameter("@C", model.CountryName ?? "India"),
                        new MySqlParameter("@Lat", model.Latitude),
                        new MySqlParameter("@Lon", model.Longitude),
                        new MySqlParameter("@Tz", model.TimeZone ?? "5.5"),
                        new MySqlParameter("@Prim", existing.Count == 0 ? 1 : 0));
                }
            }
            return null;
        }

        public void DeleteUserProfile(int userId, int profileId)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery("DELETE FROM tbl_user_profile WHERE profile_id=@Id AND user_id=@U",
                    new MySqlParameter("@Id", profileId),
                    new MySqlParameter("@U", userId));
            }
        }

        public void SaveReportHistory(int userId, string moduleCode, string title, object inputObj, object summaryObj)
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery(@"INSERT INTO tbl_saved_report (user_id, module_code, title, input_json, summary_json)
VALUES (@U, @Mod, @Title, @In, @Sum)",
                        new MySqlParameter("@U", userId),
                        new MySqlParameter("@Mod", moduleCode ?? "KUNDLI"),
                        new MySqlParameter("@Title", title ?? "Report"),
                        new MySqlParameter("@In", inputObj != null ? JsonConvert.SerializeObject(inputObj) : ""),
                        new MySqlParameter("@Sum", summaryObj != null ? JsonConvert.SerializeObject(summaryObj) : ""));
                }
            }
            catch { }
        }

        public List<SavedReportModel> GetSavedReports(int userId, int limit = 25)
        {
            var list = new List<SavedReportModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT * FROM tbl_saved_report WHERE user_id=@U ORDER BY created_at DESC LIMIT @L",
                        new MySqlParameter("@U", userId),
                        new MySqlParameter("@L", limit));
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new SavedReportModel
                        {
                            SavedReportId = Convert.ToInt32(r["saved_report_id"]),
                            UserId = Convert.ToInt32(r["user_id"]),
                            ModuleCode = Convert.ToString(r["module_code"]),
                            Title = Convert.ToString(r["title"]),
                            InputJson = r["input_json"] == DBNull.Value ? "" : Convert.ToString(r["input_json"]),
                            SummaryJson = r["summary_json"] == DBNull.Value ? "" : Convert.ToString(r["summary_json"]),
                            CreatedAt = Convert.ToDateTime(r["created_at"])
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        public string GetSetting(string key, string fallback = "")
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var o = db.ExecuteScalar("SELECT setting_value FROM tbl_portal_setting WHERE setting_key=@K LIMIT 1",
                        new MySqlParameter("@K", key));
                    if (o != null && o != DBNull.Value) return Convert.ToString(o);
                }
            }
            catch { }
            return fallback;
        }

        public int GetIntSetting(string key, int fallback)
        {
            int v;
            return int.TryParse(GetSetting(key, fallback.ToString()), out v) ? v : fallback;
        }

        public List<PortalSettingModel> GetAllSettings()
        {
            var list = new List<PortalSettingModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    var dt = db.ExecuteDataTable("SELECT setting_key, setting_value, setting_group, description FROM tbl_portal_setting ORDER BY setting_group, setting_key");
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new PortalSettingModel
                        {
                            SettingKey = Convert.ToString(r["setting_key"]),
                            SettingValue = r["setting_value"] == DBNull.Value ? "" : Convert.ToString(r["setting_value"]),
                            SettingGroup = Convert.ToString(r["setting_group"]),
                            Description = r["description"] == DBNull.Value ? "" : Convert.ToString(r["description"])
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        public void SaveSetting(string key, string value)
        {
            using (var db = new DatabaseHelper())
            {
                db.ExecuteNonQuery(@"INSERT INTO tbl_portal_setting (setting_key, setting_value) VALUES (@K, @V)
ON DUPLICATE KEY UPDATE setting_value=@V",
                    new MySqlParameter("@K", key),
                    new MySqlParameter("@V", value ?? ""));
            }
        }

        public void LogAudit(int? actorUserId, string actorName, string action, string entityType, string entityId, object details, string ip)
        {
            try
            {
                using (var db = new DatabaseHelper())
                {
                    db.ExecuteNonQuery(@"INSERT INTO tbl_audit_log (actor_user_id, actor_name, action, entity_type, entity_id, details_json, ip_address)
VALUES (@Uid, @Name, @Act, @ET, @EId, @Det, @Ip)",
                        new MySqlParameter("@Uid", actorUserId.HasValue ? (object)actorUserId.Value : DBNull.Value),
                        new MySqlParameter("@Name", actorName ?? "System"),
                        new MySqlParameter("@Act", action ?? "EVENT"),
                        new MySqlParameter("@ET", entityType ?? ""),
                        new MySqlParameter("@EId", entityId ?? ""),
                        new MySqlParameter("@Det", details != null ? JsonConvert.SerializeObject(details) : ""),
                        new MySqlParameter("@Ip", ip ?? ""));
                }
            }
            catch { }
        }

        public List<AuditLogModel> GetRecentAuditLogs(string filterAction = null, int limit = 100)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using (var db = new DatabaseHelper())
                {
                    string sql = string.IsNullOrWhiteSpace(filterAction)
                        ? "SELECT * FROM tbl_audit_log ORDER BY audit_id DESC LIMIT @L"
                        : "SELECT * FROM tbl_audit_log WHERE action LIKE @A OR actor_name LIKE @A OR entity_type LIKE @A ORDER BY audit_id DESC LIMIT @L";
                    var parms = string.IsNullOrWhiteSpace(filterAction)
                        ? new[] { new MySqlParameter("@L", limit) }
                        : new[] { new MySqlParameter("@A", "%" + filterAction.Trim() + "%"), new MySqlParameter("@L", limit) };
                    var dt = db.ExecuteDataTable(sql, parms);
                    foreach (DataRow r in dt.Rows)
                    {
                        list.Add(new AuditLogModel
                        {
                            AuditId = Convert.ToInt64(r["audit_id"]),
                            ActorUserId = r["actor_user_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["actor_user_id"]),
                            ActorName = r["actor_name"] == DBNull.Value ? "" : Convert.ToString(r["actor_name"]),
                            Action = Convert.ToString(r["action"]),
                            EntityType = r["entity_type"] == DBNull.Value ? "" : Convert.ToString(r["entity_type"]),
                            EntityId = r["entity_id"] == DBNull.Value ? "" : Convert.ToString(r["entity_id"]),
                            DetailsJson = r["details_json"] == DBNull.Value ? "" : Convert.ToString(r["details_json"]),
                            IpAddress = r["ip_address"] == DBNull.Value ? "" : Convert.ToString(r["ip_address"]),
                            CreatedAt = Convert.ToDateTime(r["created_at"])
                        });
                    }
                }
            }
            catch { }
            return list;
        }
    }
}
