using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using NirmalaAstrology_Web.DAL;

namespace NirmalaAstrology_Web.Services
{
    /// <summary>
    /// Ensures additive portal tables (10_portal_rbac_plans_cms.sql), roles, plans,
    /// desktop-parity menu hierarchy, Free/Paid field rules, and settings exist in MySQL.
    /// Never modifies or drops legacy tbl_native / tbl_match_det columns.
    /// </summary>
    public sealed class PortalSchemaService
    {
        private static volatile bool _ensured;
        private static readonly object SyncRoot = new object();

        public void EnsureSchemaAndSeed()
        {
            if (_ensured) return;
            lock (SyncRoot)
            {
                if (_ensured) return;
                try
                {
                    using (var db = new DatabaseHelper())
                    {
                        EnsureTables(db);
                        EnsureArticleColumns(db);
                        SeedRoles(db);
                        SeedPlans(db);
                        SeedCategories(db);
                        SeedMenus(db);
                        SeedFieldTierConfig(db);
                        SeedSettings(db);
                    }
                    try { new MantraCatalogService().SyncJsonToDatabase(); } catch { }
                    _ensured = true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine("[PortalSchemaService] " + ex.Message);
                }
            }
        }

        private static void EnsureTables(DatabaseHelper db)
        {
            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_plan (
  plan_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  plan_code VARCHAR(32) NOT NULL,
  plan_name VARCHAR(100) NOT NULL,
  plan_name_hi VARCHAR(100) NULL,
  tier_level VARCHAR(32) NOT NULL DEFAULT 'Paid',
  price_inr DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  duration_days INT NOT NULL DEFAULT 30,
  daily_calc_limit INT NOT NULL DEFAULT 10,
  max_saved_profiles INT NOT NULL DEFAULT 3,
  allow_pdf_export TINYINT(1) NOT NULL DEFAULT 0,
  allow_save_reports TINYINT(1) NOT NULL DEFAULT 0,
  allow_premium_articles TINYINT(1) NOT NULL DEFAULT 0,
  features_json TEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  sort_order INT NOT NULL DEFAULT 10,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_plan_code (plan_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_subscription (
  subscription_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  plan_id INT NOT NULL,
  status VARCHAR(32) NOT NULL DEFAULT 'Active',
  start_utc DATETIME NOT NULL,
  end_utc DATETIME NULL,
  payment_id INT NULL,
  gateway_ref VARCHAR(120) NULL,
  auto_renew TINYINT(1) NOT NULL DEFAULT 0,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_sub_user_status (user_id, status),
  KEY ix_sub_plan (plan_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_user_profile (
  profile_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  profile_name VARCHAR(120) NOT NULL,
  gender VARCHAR(16) NOT NULL DEFAULT 'Male',
  birth_date DATE NOT NULL,
  birth_hour INT NOT NULL DEFAULT 12,
  birth_minute INT NOT NULL DEFAULT 0,
  place_id INT NULL,
  place_name VARCHAR(120) NOT NULL,
  country_name VARCHAR(80) NOT NULL DEFAULT 'India',
  latitude DECIMAL(10,4) NOT NULL DEFAULT 28.6139,
  longitude DECIMAL(10,4) NOT NULL DEFAULT 77.2090,
  time_zone VARCHAR(16) NOT NULL DEFAULT '5.5',
  is_primary TINYINT(1) NOT NULL DEFAULT 0,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_user_profile_user (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_saved_report (
  saved_report_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  module_code VARCHAR(40) NOT NULL,
  title VARCHAR(180) NOT NULL,
  input_json MEDIUMTEXT NULL,
  summary_json MEDIUMTEXT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_saved_rep_user (user_id, created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_article_category (
  category_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  slug VARCHAR(64) NOT NULL,
  name_en VARCHAR(100) NOT NULL,
  name_hi VARCHAR(100) NULL,
  sort_order INT NOT NULL DEFAULT 10,
  UNIQUE KEY uq_art_cat_slug (slug)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_mantra (
  mantra_id INT NOT NULL PRIMARY KEY,
  day_name VARCHAR(20) NOT NULL,
  deity VARCHAR(120) NOT NULL,
  title VARCHAR(150) NOT NULL,
  sanskrit TEXT NOT NULL,
  transliteration TEXT NULL,
  meaning TEXT NULL,
  benefit TEXT NULL,
  chant_count INT NOT NULL DEFAULT 108,
  audio_url VARCHAR(255) NULL,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_usage_counter (
  usage_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  actor_key VARCHAR(100) NOT NULL,
  module_code VARCHAR(40) NOT NULL,
  usage_date DATE NOT NULL,
  hit_count INT NOT NULL DEFAULT 0,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_usage_actor_mod_day (actor_key, module_code, usage_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_audit_log (
  audit_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  actor_user_id INT NULL,
  actor_name VARCHAR(100) NULL,
  action VARCHAR(80) NOT NULL,
  entity_type VARCHAR(60) NULL,
  entity_id VARCHAR(60) NULL,
  details_json TEXT NULL,
  ip_address VARCHAR(64) NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_audit_created (created_at),
  KEY ix_audit_action (action)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_menu (
  menu_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  menu_key VARCHAR(48) NOT NULL,
  parent_key VARCHAR(48) NULL,
  menu_group VARCHAR(32) NOT NULL DEFAULT 'Portal',
  title_en VARCHAR(100) NOT NULL,
  title_hi VARCHAR(100) NULL,
  icon_class VARCHAR(64) NOT NULL DEFAULT 'bi-stars',
  route_url VARCHAR(180) NOT NULL,
  sort_order INT NOT NULL DEFAULT 10,
  min_tier VARCHAR(32) NOT NULL DEFAULT 'Public',
  is_desktop_module TINYINT(1) NOT NULL DEFAULT 0,
  is_enabled TINYINT(1) NOT NULL DEFAULT 1,
  UNIQUE KEY uq_menu_key (menu_key)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_field_tier_config (
  config_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  module_code VARCHAR(40) NOT NULL,
  field_key VARCHAR(64) NOT NULL,
  field_label VARCHAR(120) NOT NULL,
  tier_level VARCHAR(20) NOT NULL DEFAULT 'Free',
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_field_mod_key (module_code, field_key)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

            db.ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS tbl_portal_setting (
  setting_key VARCHAR(80) NOT NULL PRIMARY KEY,
  setting_value TEXT NULL,
  setting_group VARCHAR(40) NOT NULL DEFAULT 'General',
  description VARCHAR(255) NULL,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
        }

        private static void EnsureArticleColumns(DatabaseHelper db)
        {
            TryAlter(db, "ALTER TABLE tbl_article ADD COLUMN category_id INT NULL");
            TryAlter(db, "ALTER TABLE tbl_article ADD COLUMN tags VARCHAR(255) NULL");
            TryAlter(db, "ALTER TABLE tbl_article ADD COLUMN is_premium TINYINT(1) NOT NULL DEFAULT 0");
        }

        private static void TryAlter(DatabaseHelper db, string sql)
        {
            try { db.ExecuteNonQuery(sql); } catch { }
        }

        private static void SeedRoles(DatabaseHelper db)
        {
            db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_app_role (role_code, role_name) VALUES
  ('Public', 'Public Visitor'),
  ('Guest', 'Guest Trial User'),
  ('RegisteredFree', 'Registered Free User'),
  ('Paid', 'Paid / Premium Subscriber'),
  ('Admin', 'Super Administrator')");
        }

        private static void SeedPlans(DatabaseHelper db)
        {
            db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_plan
  (plan_code, plan_name, plan_name_hi, tier_level, price_inr, duration_days, daily_calc_limit, max_saved_profiles, allow_pdf_export, allow_save_reports, allow_premium_articles, features_json, is_active, sort_order)
VALUES
  ('GUEST', 'Guest Trial', 'अतिथि परीक्षण', 'Guest', 0.00, 1, 3, 0, 0, 0, 0, '[""3 daily calculations"",""Basic Lagna & Panchang"",""Daily Mantra""]', 1, 1),
  ('FREE', 'Free Account', 'निःशुल्क खाता', 'RegisteredFree', 0.00, 0, 15, 3, 0, 1, 0, '[""15 daily calculations"",""Save up to 3 birth profiles"",""Basic Kundali, Numerology & Match Score"",""Full Panchang & Mantras""]', 1, 2),
  ('MONTHLY', 'Jyotish Pro Monthly', 'ज्योतिष प्रो मासिक', 'Paid', 499.00, 30, 0, 0, 1, 1, 1, '[""Unlimited calculations & birth profiles"",""Detailed Horoscope, Vargas, Dashas & Remedies"",""Vastu, Palmistry, Lal Kitab, Varsh Phal & Gochar"",""A4 Print & PDF export"",""Premium Articles""]', 1, 3),
  ('YEARLY', 'Jyotish Pro Yearly', 'ज्योतिष प्रो वार्षिक', 'Paid', 3999.00, 365, 0, 0, 1, 1, 1, '[""Everything in Monthly (Save 33%)"",""Priority PDF exports"",""Unlimited family profiles"",""All Desktop Astrology Modules""]', 1, 4),
  ('LIFETIME', 'Acharya Lifetime', 'आचार्य आजीवन', 'Paid', 11999.00, 0, 0, 0, 1, 1, 1, '[""One-time payment, lifetime access"",""All current & future Jyotish tools"",""Unlimited profiles, reports & PDFs""]', 1, 5)");
        }

        private static void SeedCategories(DatabaseHelper db)
        {
            db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_article_category (slug, name_en, name_hi, sort_order) VALUES
  ('vedic-astrology', 'Vedic Astrology', 'वैदिक ज्योतिष', 1),
  ('panchang-festivals', 'Panchang & Festivals', 'पंचांग और पर्व', 2),
  ('vastu-shastra', 'Vastu Shastra', 'वास्तु शास्त्र', 3),
  ('numerology', 'Numerology', 'अंक ज्योतिष', 4),
  ('palmistry', 'Palmistry', 'हस्तरेखा', 5),
  ('mantras-remedies', 'Mantras & Remedies', 'मंत्र और उपाय', 6)");
        }

        private static void SeedMenus(DatabaseHelper db)
        {
            // Mirrors exact 16 items from VB.NET AppNavigation.vb (AppMenus.TopOrder) + Web Portal + Admin Console
            var rows = new object[][]
            {
                // Core Portal & Desktop Main
                new object[] { "home", null, "Core", "Home", "होम", "bi-house-heart-fill", "/", 1, "Public", 1 },
                new object[] { "panchang", null, "Core", "Panchang", "पंचांग", "bi-calendar2-week-fill", "/Panchang", 2, "Public", 1 },
                new object[] { "rashifal", null, "Core", "Rashifal (Zodiac)", "राशिफल", "bi-brightness-high-fill", "/Zodiac", 3, "Public", 0 },
                new object[] { "kundli", null, "Core", "Kundli", "कुंडली", "bi-compass-fill", "/Kundli", 4, "Public", 1 },
                new object[] { "match", null, "Core", "Match Making", "कुंडली मिलान", "bi-hearts", "/MatchMaking", 5, "Public", 1 },
                new object[] { "numerology", null, "Core", "Numerology", "अंक ज्योतिष", "bi-123", "/Numerology", 6, "Public", 1 },
                new object[] { "palmistry", null, "Core", "Palmistry", "हस्तरेखा", "bi-hand-index-thumb-fill", "/Palmistry", 7, "Public", 1 },
                new object[] { "vastu", null, "Core", "Vastu Shastra", "वास्तु शास्त्र", "bi-bounding-box-circles", "/Vastu", 8, "Public", 0 },
                new object[] { "mantras", null, "Core", "Mantras", "मंत्र संग्रह", "bi-music-note-beamed", "/Mantras", 9, "Public", 0 },
                new object[] { "articles", null, "Core", "Articles & Blog", "लेख और ब्लॉग", "bi-journal-richtext", "/Articles", 10, "Public", 0 },
                new object[] { "book_appointment", null, "Core", "Appointment", "अपॉइंटमेंट", "bi-calendar-check-fill", "/Appointment", 11, "Public", 0 },

                // Desktop Jyotish Suite — single Kundli Generation entry (options on Birth Data form)
                new object[] { "kundli_gen", null, "Desktop", "Kundli Generation", "कुंडली निर्माण", "bi-stars", "/BirthData", 20, "Admin", 1 },
                new object[] { "prashan", null, "Desktop", "Prashan Kundli", "प्रश्न कुंडली", "bi-question-diamond-fill", "/BirthData?report=PRASHAN", 21, "Admin", 0 },
                new object[] { "medium", null, "Desktop", "Medium Horoscope", "मध्यम जन्मपत्रिका", "bi-file-earmark-text", "/BirthData?report=MEDIUM", 22, "Admin", 0 },
                new object[] { "detailed", null, "Desktop", "Detailed Horoscope", "विस्तृत जन्मपत्रिका", "bi-book-half", "/BirthData?report=DETAILED", 23, "Admin", 0 },
                new object[] { "varsh", null, "Desktop", "Varsh Phal", "वर्षफल", "bi-sun-fill", "/VarshPhal", 24, "Admin", 1 },
                new object[] { "muhurat", null, "Desktop", "Muhurat", "मुहूर्त", "bi-clock-history", "/Muhurat", 25, "Admin", 1 },
                new object[] { "vivah", null, "Desktop", "Vivah Muhurta", "विवाह मुहूर्त", "bi-gem", "/VivahMuhurta", 26, "Admin", 1 },
                new object[] { "gochar", null, "Desktop", "Gochar (Transits)", "गोचर फल", "bi-globe2", "/Gochar", 27, "Admin", 1 },
                new object[] { "lal", null, "Desktop", "Lal Kitab", "लाल किताब", "bi-journal-bookmark-fill", "/LalKitab", 28, "Admin", 0 },
                new object[] { "research", null, "Desktop", "Yog Research", "योग शोध", "bi-search-heart", "/Research", 29, "Admin", 1 },
                new object[] { "bio", null, "Desktop", "Bio-Rhythms", "बायो-रिदम", "bi-activity", "/BioRhythms", 30, "Admin", 1 },
                new object[] { "graph", null, "Desktop", "Graphology", "हस्तलेखन विज्ञान", "bi-pen-fill", "/Graphology", 31, "Admin", 1 },
                new object[] { "search", null, "Desktop", "Search Record", "रिकॉर्ड खोजें", "bi-database-fill-check", "/Records", 32, "Admin", 1 },

                // Account & Plans
                new object[] { "pricing", null, "Account", "Pricing & Plans", "सदस्यता योजनाएं", "bi-award-fill", "/Pricing", 40, "Public", 0 },
                new object[] { "account", null, "Account", "My Account", "मेरा खाता", "bi-person-circle", "/Account", 41, "RegisteredFree", 0 },

                // Admin Console
                new object[] { "admin_dash", null, "Admin", "Admin Dashboard", "एडमिन डैशबोर्ड", "bi-speedometer2", "/Admin/Dashboard", 60, "Admin", 0 },
                new object[] { "admin_users", null, "Admin", "Users & Roles", "उपयोगकर्ता और भूमिकाएं", "bi-people-fill", "/Admin/Users", 61, "Admin", 0 },
                new object[] { "admin_plans", null, "Admin", "Plans & Payments", "योजनाएं और भुगतान", "bi-credit-card-2-front-fill", "/Admin/Plans", 62, "Admin", 0 },
                new object[] { "admin_articles", null, "Admin", "Articles CMS", "लेख प्रबंधन", "bi-newspaper", "/Admin/Articles", 63, "Admin", 0 },
                new object[] { "admin_mantras", null, "Admin", "Mantra JSON Editor", "मंत्र संपादक", "bi-file-earmark-code-fill", "/Admin/Mantras", 64, "Admin", 0 },
                new object[] { "admin_master", null, "Admin", "Places Atlas", "स्थान", "bi-geo-alt-fill", "/Admin/MasterData", 65, "Admin", 0 },
                new object[] { "admin_remedies", null, "Admin", "Remedies", "उपाय", "bi-flower2", "/Admin/Remedies", 66, "Admin", 0 },
                new object[] { "admin_mantras_db", null, "Admin", "Mantras DB / Bulk", "मंत्र DB", "bi-table", "/Admin/Mantras/DbList", 67, "Admin", 0 },
                new object[] { "admin_charts", null, "Admin", "Chart Summaries", "कुंडली सार", "bi-diagram-3", "/Admin/ChartSummary", 68, "Admin", 0 },
                new object[] { "admin_reports", null, "Admin", "Reports / PDF / Email", "रिपोर्ट", "bi-file-earmark-pdf", "/Admin/Reports", 69, "Admin", 0 },
                new object[] { "admin_access", null, "Admin", "Free/Paid & Menus", "एक्सेस और मेनू", "bi-sliders", "/Admin/AccessConfig", 70, "Admin", 0 },
                new object[] { "admin_appointments", null, "Admin", "Appointments", "अपॉइंटमेंट्स", "bi-calendar-check-fill", "/Admin/Appointments", 71, "Admin", 0 },
                new object[] { "admin_audit", null, "Admin", "Audit Logs", "ऑडिट लॉग", "bi-shield-check", "/Admin/Audit", 72, "Admin", 0 },
                new object[] { "admin_settings", null, "Admin", "Portal Settings", "पोर्टल सेटिंग्स", "bi-gear-fill", "/Admin/Settings", 73, "Admin", 0 }
            };

            const string sql = @"INSERT IGNORE INTO tbl_menu
  (menu_key, parent_key, menu_group, title_en, title_hi, icon_class, route_url, sort_order, min_tier, is_desktop_module, is_enabled)
VALUES (@Key, @Parent, @Group, @En, @Hi, @Icon, @Url, @Sort, @Tier, @Desk, 1)";
            foreach (var r in rows)
            {
                db.ExecuteNonQuery(sql,
                    new MySqlParameter("@Key", r[0]),
                    new MySqlParameter("@Parent", r[1] ?? (object)DBNull.Value),
                    new MySqlParameter("@Group", r[2]),
                    new MySqlParameter("@En", r[3]),
                    new MySqlParameter("@Hi", r[4]),
                    new MySqlParameter("@Icon", r[5]),
                    new MySqlParameter("@Url", r[6]),
                    new MySqlParameter("@Sort", r[7]),
                    new MySqlParameter("@Tier", r[8]),
                    new MySqlParameter("@Desk", r[9]));
            }

            // Existing DBs: Desktop Admin-only; collapse split kundli/Lal Kitab into Kundli Generation form.
            try
            {
                db.ExecuteNonQuery(@"UPDATE tbl_menu SET min_tier='Admin' WHERE menu_group='Desktop'");
                db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_menu
  (menu_key, parent_key, menu_group, title_en, title_hi, icon_class, route_url, sort_order, min_tier, is_desktop_module, is_enabled)
VALUES ('kundli_gen', NULL, 'Desktop', 'Kundli Generation', 'कुंडली निर्माण', 'bi-stars', '/BirthData', 20, 'Admin', 1, 1)");
                db.ExecuteNonQuery(@"UPDATE tbl_menu SET is_enabled=0 WHERE menu_key IN ('prashan','medium','detailed','lal','varsh')");
                db.ExecuteNonQuery(@"UPDATE tbl_menu SET route_url='/BirthData', sort_order=20, is_enabled=1, title_en='Kundli Generation', title_hi='कुंडली निर्माण', icon_class='bi-stars' WHERE menu_key='kundli_gen'");
                db.ExecuteNonQuery(@"INSERT IGNORE INTO tbl_menu
  (menu_key, parent_key, menu_group, title_en, title_hi, icon_class, route_url, sort_order, min_tier, is_desktop_module, is_enabled)
VALUES ('book_appointment', NULL, 'Core', 'Appointment', 'अपॉइंटमेंट', 'bi-calendar-check-fill', '/Appointment', 11, 'Public', 0, 1)");
                db.ExecuteNonQuery(@"UPDATE tbl_menu SET menu_group='Core', min_tier='Public', is_enabled=1, route_url='/Appointment', title_en='Appointment', title_hi='अपॉइंटमेंट', icon_class='bi-calendar-check-fill', sort_order=11 WHERE menu_key='book_appointment'");
            }
            catch { }
        }

        private static void SeedFieldTierConfig(DatabaseHelper db)
        {
            var rules = new[]
            {
                new[] { "Kundli", "lagna_chart", "Lagna Chart & Planetary Table", "Free" },
                new[] { "Kundli", "navamsa_vargas", "Navamsa & 16 Divisional Charts (D1-D16)", "Premium" },
                new[] { "Kundli", "dashas", "Vimshottari & Yogini Dashas", "Premium" },
                new[] { "Kundli", "yogas_doshas", "Yogas, Mangal/Kaal Sarp/Sade Sati & Remedies", "Premium" },
                new[] { "Kundli", "pdf_export", "A4 Print & PDF Export", "Premium" },
                new[] { "Numerology", "core_numbers", "Mulank, Bhagyank & Name Number", "Free" },
                new[] { "Numerology", "pyramid_remedies", "Name Pyramid, Compatibility & Lucky Remedies", "Premium" },
                new[] { "MatchMaking", "guna_score", "36-Guna Ashtakoot Score Summary", "Free" },
                new[] { "MatchMaking", "manglik_remedies", "Detailed Koot Analysis, Manglik & Remedies", "Premium" },
                new[] { "Palmistry", "line_overview", "Primary Palm Line Overview", "Free" },
                new[] { "Palmistry", "deep_interpretation", "Mounts, Special Signs & Remedies", "Premium" },
                new[] { "Vastu", "direction_score", "Overall Plot Score & Room Status", "Free" },
                new[] { "Vastu", "remedies", "Detailed Room-by-Room Vastu Remedies", "Premium" },
                new[] { "Zodiac", "brief_reading", "Daily & Brief Rashi Overview", "Free" },
                new[] { "Zodiac", "full_reading", "Career, Finance, Love, Health & Remedies", "Premium" }
            };

            const string sql = @"INSERT IGNORE INTO tbl_field_tier_config (module_code, field_key, field_label, tier_level)
VALUES (@Mod, @Key, @Lbl, @Tier)";
            foreach (var r in rules)
            {
                db.ExecuteNonQuery(sql,
                    new MySqlParameter("@Mod", r[0]),
                    new MySqlParameter("@Key", r[1]),
                    new MySqlParameter("@Lbl", r[2]),
                    new MySqlParameter("@Tier", r[3]));
            }
        }

        private static void SeedSettings(DatabaseHelper db)
        {
            var settings = new[]
            {
                new[] { "GuestDailyLimit", "3", "Limits", "Maximum calculations per day for Guest Trial sessions" },
                new[] { "FreeDailyLimit", "15", "Limits", "Maximum calculations per day for Registered Free users" },
                new[] { "FreeMaxProfiles", "3", "Limits", "Maximum saved birth profiles for Free users" },
                new[] { "DefaultPlaceName", "New Delhi", "Astrology", "Default Panchang city when user has not picked a location" },
                new[] { "DefaultAyanamsa", "Lahiri (Chitra Paksha)", "Astrology", "Ayanamsa display label" },
                new[] { "PaymentGatewayMode", "ManualUpi", "Payments", "Active gateway: ManualUpi, Razorpay, Stripe" },
                new[] { "RazorpayKeyId", "", "Payments", "Razorpay Key ID (live/test)" },
                new[] { "StripePublishableKey", "", "Payments", "Stripe Publishable Key" },
                new[] { "SeoSiteTitle", "Nirmala Astrology — Vedic Kundali, Panchang, Vastu & Jyotish Suite", "SEO", "Default page title suffix" },
                new[] { "SeoMetaDescription", "Authentic Lahiri Vedic Astrology portal: Daily Panchang, North & South Indian Kundali, Match Making, Numerology, Palmistry, Vastu & Mantras.", "SEO", "Default meta description" }
            };

            const string sql = @"INSERT IGNORE INTO tbl_portal_setting (setting_key, setting_value, setting_group, description)
VALUES (@K, @V, @G, @D)";
            foreach (var s in settings)
            {
                db.ExecuteNonQuery(sql,
                    new MySqlParameter("@K", s[0]),
                    new MySqlParameter("@V", s[1]),
                    new MySqlParameter("@G", s[2]),
                    new MySqlParameter("@D", s[3]));
            }
        }
    }
}
