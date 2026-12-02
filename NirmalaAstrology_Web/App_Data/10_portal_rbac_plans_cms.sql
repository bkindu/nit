-- ============================================================================
-- 10_portal_rbac_plans_cms.sql
-- Additive MySQL migration for Nirmala Astrology Full Web Portal & Admin Suite
-- Preserves all existing tables and legacy tbl_native / tbl_match_det columns.
-- ============================================================================

-- 1. Seed 5-tier Roles into existing tbl_app_role
INSERT IGNORE INTO tbl_app_role (role_code, role_name) VALUES
  ('Public', 'Public Visitor'),
  ('Guest', 'Guest Trial User'),
  ('RegisteredFree', 'Registered Free User'),
  ('Paid', 'Paid / Premium Subscriber'),
  ('Admin', 'Super Administrator');

-- 2. Subscription Plans
CREATE TABLE IF NOT EXISTS tbl_plan (
  plan_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  plan_code VARCHAR(32) NOT NULL,
  plan_name VARCHAR(100) NOT NULL,
  plan_name_hi VARCHAR(100) NULL,
  tier_level VARCHAR(32) NOT NULL DEFAULT 'Paid', -- Guest, RegisteredFree, Paid
  price_inr DECIMAL(10,2) NOT NULL DEFAULT 0.00,
  duration_days INT NOT NULL DEFAULT 30, -- 0 = lifetime/unlimited
  daily_calc_limit INT NOT NULL DEFAULT 10, -- 0 = unlimited
  max_saved_profiles INT NOT NULL DEFAULT 3, -- 0 = unlimited
  allow_pdf_export TINYINT(1) NOT NULL DEFAULT 0,
  allow_save_reports TINYINT(1) NOT NULL DEFAULT 0,
  allow_premium_articles TINYINT(1) NOT NULL DEFAULT 0,
  features_json TEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  sort_order INT NOT NULL DEFAULT 10,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_plan_code (plan_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO tbl_plan
  (plan_code, plan_name, plan_name_hi, tier_level, price_inr, duration_days, daily_calc_limit, max_saved_profiles, allow_pdf_export, allow_save_reports, allow_premium_articles, features_json, is_active, sort_order)
VALUES
  ('GUEST', 'Guest Trial', 'अतिथि परीक्षण', 'Guest', 0.00, 1, 3, 0, 0, 0, 0, '["3 daily calculations","Basic Lagna & Panchang","Today\'s Mantra"]', 1, 1),
  ('FREE', 'Free Account', 'निःशुल्क खाता', 'RegisteredFree', 0.00, 0, 15, 3, 0, 1, 0, '["15 daily calculations","Save up to 3 birth profiles","Basic Kundali, Numerology & Match Score","Full Panchang & Mantras"]', 1, 2),
  ('MONTHLY', 'Jyotish Pro Monthly', 'ज्योतिष प्रो मासिक', 'Paid', 499.00, 30, 0, 0, 1, 1, 1, '["Unlimited calculations & saved profiles","Full Detailed Horoscope, Vargas, Dashas & Remedies","Vastu, Palmistry, Lal Kitab, Varsh Phal & Gochar","A4 Print & PDF export","Premium Articles & Insights"]', 1, 3),
  ('YEARLY', 'Jyotish Pro Yearly', 'ज्योतिष प्रो वार्षिक', 'Paid', 3999.00, 365, 0, 0, 1, 1, 1, '["Everything in Monthly (Save 33%)","Priority PDF report generation","Unlimited family birth profiles","All Desktop Astrology Modules"]', 1, 4),
  ('LIFETIME', 'Acharya Lifetime', 'आचार्य आजीवन', 'Paid', 11999.00, 0, 0, 0, 1, 1, 1, '["One-time payment, lifetime access","All current & future astrology tools","Unlimited profiles, reports & PDF exports"]', 1, 5);

-- 3. User Subscriptions
CREATE TABLE IF NOT EXISTS tbl_subscription (
  subscription_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  plan_id INT NOT NULL,
  status VARCHAR(32) NOT NULL DEFAULT 'Active', -- Pending, Active, Expired, Cancelled
  start_utc DATETIME NOT NULL,
  end_utc DATETIME NULL, -- NULL = lifetime
  payment_id INT NULL,
  gateway_ref VARCHAR(120) NULL,
  auto_renew TINYINT(1) NOT NULL DEFAULT 0,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_sub_user_status (user_id, status),
  KEY ix_sub_plan (plan_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 4. User Saved Birth Profiles (Free max 3, Paid/Admin unlimited)
CREATE TABLE IF NOT EXISTS tbl_user_profile (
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 5. User Saved Report History
CREATE TABLE IF NOT EXISTS tbl_saved_report (
  saved_report_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  user_id INT NOT NULL,
  module_code VARCHAR(40) NOT NULL,
  title VARCHAR(180) NOT NULL,
  input_json MEDIUMTEXT NULL,
  summary_json MEDIUMTEXT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_saved_rep_user (user_id, created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 6. Article Categories + Additive Columns on tbl_article
CREATE TABLE IF NOT EXISTS tbl_article_category (
  category_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  slug VARCHAR(64) NOT NULL,
  name_en VARCHAR(100) NOT NULL,
  name_hi VARCHAR(100) NULL,
  sort_order INT NOT NULL DEFAULT 10,
  UNIQUE KEY uq_art_cat_slug (slug)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO tbl_article_category (slug, name_en, name_hi, sort_order) VALUES
  ('vedic-astrology', 'Vedic Astrology', 'वैदिक ज्योतिष', 1),
  ('panchang-festivals', 'Panchang & Festivals', 'पंचांग और पर्व', 2),
  ('vastu-shastra', 'Vastu Shastra', 'वास्तु शास्त्र', 3),
  ('numerology', 'Numerology', 'अंक ज्योतिष', 4),
  ('palmistry', 'Palmistry', 'हस्तरेखा', 5),
  ('mantras-remedies', 'Mantras & Remedies', 'मंत्र और उपाय', 6);

-- 7. Mantra DB Mirror (kept in sync with /data/mantras.json)
CREATE TABLE IF NOT EXISTS tbl_mantra (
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 8. Guest & Free Daily Usage Rate Limiter
CREATE TABLE IF NOT EXISTS tbl_usage_counter (
  usage_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  actor_key VARCHAR(100) NOT NULL, -- 'user:42' or 'guest:<token>'
  module_code VARCHAR(40) NOT NULL,
  usage_date DATE NOT NULL,
  hit_count INT NOT NULL DEFAULT 0,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_usage_actor_mod_day (actor_key, module_code, usage_date)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 9. Audit Log
CREATE TABLE IF NOT EXISTS tbl_audit_log (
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
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 10. Dynamic Navigation Menu Hierarchy (mirrors exact VB.NET AppNavigation.vb + Portal + Admin)
CREATE TABLE IF NOT EXISTS tbl_menu (
  menu_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  menu_key VARCHAR(48) NOT NULL,
  parent_key VARCHAR(48) NULL,
  menu_group VARCHAR(32) NOT NULL DEFAULT 'Portal', -- Core, Desktop, Portal, Admin
  title_en VARCHAR(100) NOT NULL,
  title_hi VARCHAR(100) NULL,
  icon_class VARCHAR(64) NOT NULL DEFAULT 'bi-stars',
  route_url VARCHAR(180) NOT NULL,
  sort_order INT NOT NULL DEFAULT 10,
  min_tier VARCHAR(32) NOT NULL DEFAULT 'Public', -- Public, Guest, RegisteredFree, Paid, Admin
  is_desktop_module TINYINT(1) NOT NULL DEFAULT 0,
  is_enabled TINYINT(1) NOT NULL DEFAULT 1,
  UNIQUE KEY uq_menu_key (menu_key)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 11. Admin-configurable Free vs Paid Field Matrix
CREATE TABLE IF NOT EXISTS tbl_field_tier_config (
  config_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  module_code VARCHAR(40) NOT NULL,
  field_key VARCHAR(64) NOT NULL,
  field_label VARCHAR(120) NOT NULL,
  tier_level VARCHAR(20) NOT NULL DEFAULT 'Free', -- Free, Premium
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_field_mod_key (module_code, field_key)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 12. Portal Settings (Payment Gateways, Limits, SEO, Feature Flags)
CREATE TABLE IF NOT EXISTS tbl_portal_setting (
  setting_key VARCHAR(80) NOT NULL PRIMARY KEY,
  setting_value TEXT NULL,
  setting_group VARCHAR(40) NOT NULL DEFAULT 'General',
  description VARCHAR(255) NULL,
  updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
