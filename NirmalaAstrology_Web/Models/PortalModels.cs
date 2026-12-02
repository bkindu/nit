using System;
using System.Collections.Generic;

namespace NirmalaAstrology_Web.Models
{
    public enum PortalTier
    {
        Public = 0,
        Guest = 1,
        RegisteredFree = 2,
        Paid = 3,
        Admin = 4
    }

    public sealed class TieredField<T>
    {
        public bool IsLocked { get; set; }
        public string RequiredPlan { get; set; }
        public string LockMessage { get; set; }
        public T Value { get; set; }

        public static TieredField<T> Unlocked(T value)
        {
            return new TieredField<T> { IsLocked = false, Value = value };
        }

        public static TieredField<T> Locked(string message = null, string requiredPlan = "Paid")
        {
            return new TieredField<T>
            {
                IsLocked = true,
                RequiredPlan = requiredPlan,
                LockMessage = string.IsNullOrWhiteSpace(message) ? "Upgrade to Jyotish Pro to unlock this section." : message,
                Value = default(T)
            };
        }
    }

    public sealed class UserAccessContext
    {
        public int? UserId { get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string GuestToken { get; set; }
        public PortalTier Tier { get; set; }
        public string TierCode { get; set; }
        public string PlanName { get; set; }
        public bool IsAuthenticated { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsPaid { get; set; }
        public bool IsGuest { get; set; }
        public int DailyCalcLimit { get; set; } // 0 = unlimited
        public int DailyCalcUsed { get; set; }
        public int MaxSavedProfiles { get; set; } // 0 = unlimited
        public bool AllowPdfExport { get; set; }
        public bool AllowSaveReports { get; set; }
        public bool AllowPremiumArticles { get; set; }
        public string ActorKey
        {
            get
            {
                if (UserId.HasValue && UserId.Value > 0) return "user:" + UserId.Value;
                if (!string.IsNullOrEmpty(GuestToken)) return "guest:" + GuestToken;
                return "anon";
            }
        }
    }

    public sealed class PortalPlanModel
    {
        public int PlanId { get; set; }
        public string PlanCode { get; set; }
        public string PlanName { get; set; }
        public string PlanNameHi { get; set; }
        public string TierLevel { get; set; }
        public decimal PriceInr { get; set; }
        public int DurationDays { get; set; }
        public int DailyCalcLimit { get; set; }
        public int MaxSavedProfiles { get; set; }
        public bool AllowPdfExport { get; set; }
        public bool AllowSaveReports { get; set; }
        public bool AllowPremiumArticles { get; set; }
        public List<string> Features { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
    }

    public sealed class UserSubscriptionModel
    {
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public string PlanCode { get; set; }
        public string PlanName { get; set; }
        public string Status { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime? EndUtc { get; set; }
        public string GatewayRef { get; set; }
        public bool AutoRenew { get; set; }
    }

    public sealed class UserBirthProfileModel
    {
        public int ProfileId { get; set; }
        public int UserId { get; set; }
        public string ProfileName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public int BirthHour { get; set; }
        public int BirthMinute { get; set; }
        public int? PlaceId { get; set; }
        public string PlaceName { get; set; }
        public string CountryName { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string TimeZone { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class SavedReportModel
    {
        public int SavedReportId { get; set; }
        public int UserId { get; set; }
        public string ModuleCode { get; set; }
        public string Title { get; set; }
        public string InputJson { get; set; }
        public string SummaryJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class PortalMenuItem
    {
        public int MenuId { get; set; }
        public string MenuKey { get; set; }
        public string ParentKey { get; set; }
        public string MenuGroup { get; set; }
        public string TitleEn { get; set; }
        public string TitleHi { get; set; }
        public string IconClass { get; set; }
        public string RouteUrl { get; set; }
        public int SortOrder { get; set; }
        public string MinTier { get; set; }
        public bool IsDesktopModule { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsLockedForUser { get; set; }
    }

    public sealed class FieldTierRuleModel
    {
        public int ConfigId { get; set; }
        public string ModuleCode { get; set; }
        public string FieldKey { get; set; }
        public string FieldLabel { get; set; }
        public string TierLevel { get; set; } // Free or Premium
    }

    public sealed class AuditLogModel
    {
        public long AuditId { get; set; }
        public int? ActorUserId { get; set; }
        public string ActorName { get; set; }
        public string Action { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string DetailsJson { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public sealed class PortalSettingModel
    {
        public string SettingKey { get; set; }
        public string SettingValue { get; set; }
        public string SettingGroup { get; set; }
        public string Description { get; set; }
    }

    public sealed class MantraItem
    {
        public int id { get; set; }
        public string day { get; set; }
        public string deity { get; set; }
        public string title { get; set; }
        public string sanskrit { get; set; }
        public string transliteration { get; set; }
        public string meaning { get; set; }
        public string benefit { get; set; }
        public int count { get; set; }
        public string audioUrl { get; set; }
    }

    public sealed class MantraDataset
    {
        public int version { get; set; } = 1;
        public List<MantraItem> mantras { get; set; } = new List<MantraItem>();
    }

    public sealed class ArticleCategoryModel
    {
        public int CategoryId { get; set; }
        public string Slug { get; set; }
        public string NameEn { get; set; }
        public string NameHi { get; set; }
        public int SortOrder { get; set; }
    }
}
