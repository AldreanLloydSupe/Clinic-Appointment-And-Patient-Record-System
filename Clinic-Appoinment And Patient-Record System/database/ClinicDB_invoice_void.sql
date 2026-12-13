-- ClinicDB migration: allow invoices to be voided (never deleted).
-- A voided invoice keeps its items for the audit trail but is excluded from balances,
-- checkout and revenue. Safe to run more than once.
-- Run against the existing database:
--   mysql -uroot clinicdb < ClinicDB_invoice_void.sql

USE clinicdb;

SET @has_column := (SELECT COUNT(*) FROM information_schema.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'invoice' AND COLUMN_NAME = 'VoidedAt');

SET @sql := IF(@has_column = 0,
    'ALTER TABLE invoice
        ADD COLUMN VoidedAt DATETIME NULL,
        ADD COLUMN VoidedByUserId INT NULL,
        ADD COLUMN VoidReason VARCHAR(200) NULL,
        ADD CONSTRAINT invoice_voided_by_fk FOREIGN KEY (VoidedByUserId) REFERENCES useraccount (UserId)',
    'SELECT ''invoice void columns already exist'' AS info');

PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
