-- =============================================================================
-- Admin Panel extensions (MySQL) — ADDITIVE ONLY
-- Safe to re-run. Does not drop legacy columns or hard-delete data.
-- Apply via phpMyAdmin / mysql client, or rely on AdminPanelSchemaService at app start.
-- =============================================================================

-- Places: state + soft-active + audit
ALTER TABLE tbl_place ADD COLUMN state_name VARCHAR(100) NULL;
ALTER TABLE tbl_place ADD COLUMN is_active TINYINT(1) NOT NULL DEFAULT 1;
ALTER TABLE tbl_place ADD COLUMN created_by INT NULL;
ALTER TABLE tbl_place ADD COLUMN created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP;
ALTER TABLE tbl_place ADD COLUMN updated_by INT NULL;
ALTER TABLE tbl_place ADD COLUMN updated_at DATETIME NULL ON UPDATE CURRENT_TIMESTAMP;

-- Users: desktop licence fields
ALTER TABLE tbl_app_user ADD COLUMN licence_key VARCHAR(100) NULL;
ALTER TABLE tbl_app_user ADD COLUMN licence_expires_at DATETIME NULL;
ALTER TABLE tbl_app_user ADD COLUMN device_id_last VARCHAR(200) NULL;
ALTER TABLE tbl_app_user ADD COLUMN updated_at DATETIME NULL ON UPDATE CURRENT_TIMESTAMP;
ALTER TABLE tbl_app_user ADD COLUMN updated_by INT NULL;

-- Articles: soft-active mirror of is_published for admin list filters (optional)
ALTER TABLE tbl_article ADD COLUMN updated_by INT NULL;
ALTER TABLE tbl_article ADD COLUMN category_name VARCHAR(100) NULL;

-- Mantras: soft-active for admin
ALTER TABLE tbl_mantra ADD COLUMN is_active TINYINT(1) NOT NULL DEFAULT 1;
ALTER TABLE tbl_mantra ADD COLUMN created_by INT NULL;
ALTER TABLE tbl_mantra ADD COLUMN created_at DATETIME NULL DEFAULT CURRENT_TIMESTAMP;

-- Remedies master
CREATE TABLE IF NOT EXISTS tbl_remedy (
  remedy_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  title VARCHAR(200) NOT NULL,
  planet_or_problem VARCHAR(150) NOT NULL DEFAULT '',
  description MEDIUMTEXT NOT NULL,
  procedure_text MEDIUMTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_by INT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_by INT NULL,
  updated_at DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
  UNIQUE KEY uq_remedy_title_planet (title, planet_or_problem),
  KEY ix_remedy_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Bulk upload history
CREATE TABLE IF NOT EXISTS tbl_admin_upload_batch (
  batch_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  master_type VARCHAR(40) NOT NULL,
  file_name VARCHAR(260) NOT NULL,
  uploaded_by INT NULL,
  uploaded_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  rows_total INT NOT NULL DEFAULT 0,
  rows_inserted INT NOT NULL DEFAULT 0,
  rows_updated INT NOT NULL DEFAULT 0,
  rows_skipped INT NOT NULL DEFAULT 0,
  rows_failed INT NOT NULL DEFAULT 0,
  status VARCHAR(30) NOT NULL DEFAULT 'Completed',
  KEY ix_upload_batch_at (uploaded_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS tbl_admin_upload_error (
  error_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  batch_id INT NOT NULL,
  row_number INT NOT NULL,
  error_reason VARCHAR(500) NOT NULL,
  raw_row_json TEXT NULL,
  KEY ix_upload_err_batch (batch_id),
  CONSTRAINT fk_upload_err_batch FOREIGN KEY (batch_id)
    REFERENCES tbl_admin_upload_batch(batch_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Desktop VB auth log
CREATE TABLE IF NOT EXISTS tbl_desktop_auth_log (
  log_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  username_or_key VARCHAR(200) NULL,
  device_id VARCHAR(200) NULL,
  ip_address VARCHAR(64) NULL,
  success TINYINT(1) NOT NULL DEFAULT 0,
  fail_reason VARCHAR(200) NULL,
  user_id INT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  KEY ix_desktop_auth_at (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Email log for admin report sends
CREATE TABLE IF NOT EXISTS tbl_admin_email_log (
  email_log_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  to_address VARCHAR(300) NOT NULL,
  cc_address VARCHAR(500) NULL,
  subject VARCHAR(300) NOT NULL,
  report_type VARCHAR(80) NULL,
  status VARCHAR(30) NOT NULL DEFAULT 'Queued',
  attempt_count INT NOT NULL DEFAULT 0,
  error_message VARCHAR(1000) NULL,
  sent_by INT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  sent_at DATETIME NULL,
  KEY ix_email_log_at (created_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Single-page chart summary (NOT full horoscope)
CREATE TABLE IF NOT EXISTS tbl_client_chart_summary (
  summary_id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  client_user_id INT NULL,
  client_name VARCHAR(150) NOT NULL,
  birth_date DATE NOT NULL,
  birth_time TIME NULL,
  place_text VARCHAR(200) NULL,
  lagna_text VARCHAR(100) NULL,
  moon_text VARCHAR(100) NULL,
  sun_text VARCHAR(100) NULL,
  highlights_json MEDIUMTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_by INT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_by INT NULL,
  updated_at DATETIME NULL ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
