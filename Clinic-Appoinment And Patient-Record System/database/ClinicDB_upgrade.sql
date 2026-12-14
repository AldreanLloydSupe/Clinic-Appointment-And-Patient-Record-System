-- ClinicDB upgrade: brings an existing ClinicDB up to the current schema WITHOUT losing data.
-- Safe to run any number of times, on an old or an already up-to-date database:
-- every step checks information_schema first and only runs when it is still needed.
--
--   mysql -uroot clinicdb < ClinicDB_upgrade.sql
--
-- Steps:
--   1. User names: FirstName + LastName columns; FullName becomes a column MySQL computes from them.
--   2. Invoices can be voided (VoidedAt, VoidedByUserId, VoidReason).
--   3. Default appointment types (existing types with the same name are left unchanged).
--   4. Patient numbers are locked: the database refuses any change to an existing PatientNumber.
--   5. Reschedule proposals: 'Awaiting Patient' status and appointment.ClinicMessage.

SET NAMES utf8mb4;
USE ClinicDB;

-- ---------------------------------------------------------------------------------------------
-- 1. User names
-- ---------------------------------------------------------------------------------------------
SET @has_first_name := (SELECT COUNT(*) FROM information_schema.COLUMNS
                        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'useraccount'
                          AND COLUMN_NAME = 'FirstName');

SET @sql := IF(@has_first_name = 0,
    'ALTER TABLE useraccount
        ADD COLUMN FirstName VARCHAR(60) NULL AFTER PasswordHash,
        ADD COLUMN LastName VARCHAR(60) NULL AFTER FirstName',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- FullName is still a plain column only on databases that have not been upgraded yet.
SET @fullname_is_plain := (SELECT COUNT(*) FROM information_schema.COLUMNS
                           WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'useraccount'
                             AND COLUMN_NAME = 'FullName'
                             AND (GENERATION_EXPRESSION IS NULL OR GENERATION_EXPRESSION = ''));

-- Patient logins: copy the names from the patient record.
SET @sql := IF(@fullname_is_plain = 1,
    'UPDATE useraccount AS ua
     INNER JOIN patient AS p ON p.UserId = ua.UserId
     SET ua.FirstName = p.FirstName, ua.LastName = p.LastName
     WHERE ua.FirstName IS NULL AND ua.LastName IS NULL',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- Everyone else: split the old full name at the last space ("System Administrator" -> "System" / "Administrator").
SET @sql := IF(@fullname_is_plain = 1,
    'UPDATE useraccount
     SET FirstName = IF(LOCATE('' '', TRIM(FullName)) > 0,
                        TRIM(LEFT(TRIM(FullName), CHAR_LENGTH(TRIM(FullName)) - LOCATE('' '', REVERSE(TRIM(FullName))))),
                        TRIM(FullName)),
         LastName  = IF(LOCATE('' '', TRIM(FullName)) > 0, SUBSTRING_INDEX(TRIM(FullName), '' '', -1), NULL)
     WHERE FirstName IS NULL AND LastName IS NULL AND FullName IS NOT NULL',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @sql := IF(@fullname_is_plain = 1, 'ALTER TABLE useraccount DROP COLUMN FullName', 'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SET @has_full_name := (SELECT COUNT(*) FROM information_schema.COLUMNS
                       WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'useraccount'
                         AND COLUMN_NAME = 'FullName');

SET @sql := IF(@has_full_name = 0,
    'ALTER TABLE useraccount
        ADD COLUMN FullName VARCHAR(121)
            GENERATED ALWAYS AS (NULLIF(TRIM(CONCAT_WS('' '', FirstName, LastName)), '''')) STORED
            AFTER LastName',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- ---------------------------------------------------------------------------------------------
-- 2. Invoice void columns (a voided invoice is kept for the audit trail but excluded from
--    balances, checkout and revenue)
-- ---------------------------------------------------------------------------------------------
SET @has_void := (SELECT COUNT(*) FROM information_schema.COLUMNS
                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'invoice'
                    AND COLUMN_NAME = 'VoidedAt');

SET @sql := IF(@has_void = 0,
    'ALTER TABLE invoice
        ADD COLUMN VoidedAt DATETIME NULL,
        ADD COLUMN VoidedByUserId INT NULL,
        ADD COLUMN VoidReason VARCHAR(200) NULL,
        ADD CONSTRAINT invoice_voided_by_fk FOREIGN KEY (VoidedByUserId) REFERENCES useraccount (UserId)',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

-- ---------------------------------------------------------------------------------------------
-- 3. Default appointment types (fees are placeholders; change them in Admin > Settings)
-- ---------------------------------------------------------------------------------------------
INSERT IGNORE INTO AppointmentType (TypeName, DurationMinutes, Fee, IsActive) VALUES
('General Consultation',                30,  500.00, 1),
('Follow-up Consultation',              15,  300.00, 1),
('Annual Physical Exam',                45, 1200.00, 1),
('Pediatric Check-up',                  30,  600.00, 1),
('Prenatal Check-up',                   30,  700.00, 1),
('Vaccination / Immunization',          15,  400.00, 1),
('Medical Certificate',                 15,  300.00, 1),
('Minor Procedure',                     45, 1500.00, 1),
('Laboratory Request / Result Reading', 15,  250.00, 1),
('Teleconsultation',                    20,  400.00, 1);

-- ---------------------------------------------------------------------------------------------
-- 4. Patient numbers cannot be edited (recreated every run so it always matches this script)
-- ---------------------------------------------------------------------------------------------
DROP TRIGGER IF EXISTS patient_number_locked;
DELIMITER $$
CREATE TRIGGER patient_number_locked BEFORE UPDATE ON patient
FOR EACH ROW
BEGIN
    -- Binary comparison: even a change of letter case counts as editing the number.
    IF NOT (CAST(NEW.PatientNumber AS BINARY) <=> CAST(OLD.PatientNumber AS BINARY)) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Patient numbers cannot be changed.';
    END IF;
END$$
DELIMITER ;

-- ---------------------------------------------------------------------------------------------
-- 5. Reschedule proposals: the front desk offers a new time with a message, and the appointment
--    waits for the patient to accept it before it can be confirmed
-- ---------------------------------------------------------------------------------------------
INSERT IGNORE INTO AppointmentStatus (StatusName) VALUES ('Awaiting Patient');

SET @has_clinic_message := (SELECT COUNT(*) FROM information_schema.COLUMNS
                            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'appointment'
                              AND COLUMN_NAME = 'ClinicMessage');

SET @sql := IF(@has_clinic_message = 0,
    'ALTER TABLE appointment ADD COLUMN ClinicMessage VARCHAR(300) NULL',
    'DO 0');
PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;

SELECT 'ClinicDB is up to date' AS result;
