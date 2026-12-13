-- Migration: store user names as FirstName + LastName instead of a single FullName.
-- Run once on an existing ClinicDB (already applied to the Laragon clinicdb on 2026-12-13).
-- FullName is kept as a read-only column that MySQL computes from FirstName and LastName,
-- so every existing screen and report that displays a user's name keeps working.

USE ClinicDB;

ALTER TABLE UserAccount
    ADD COLUMN FirstName VARCHAR(60) NULL AFTER PasswordHash,
    ADD COLUMN LastName VARCHAR(60) NULL AFTER FirstName;

-- Patient logins: copy the names from the patient record.
UPDATE UserAccount AS ua
INNER JOIN Patient AS p ON p.UserId = ua.UserId
SET ua.FirstName = p.FirstName,
    ua.LastName = p.LastName;

-- Everyone else: split the old full name at the last space ("System Administrator" -> "System" / "Administrator").
UPDATE UserAccount
SET FirstName = IF(LOCATE(' ', TRIM(FullName)) > 0,
                   TRIM(LEFT(TRIM(FullName), CHAR_LENGTH(TRIM(FullName)) - LOCATE(' ', REVERSE(TRIM(FullName))))),
                   TRIM(FullName)),
    LastName  = IF(LOCATE(' ', TRIM(FullName)) > 0, SUBSTRING_INDEX(TRIM(FullName), ' ', -1), NULL)
WHERE FirstName IS NULL AND LastName IS NULL AND FullName IS NOT NULL;

ALTER TABLE UserAccount DROP COLUMN FullName;

ALTER TABLE UserAccount
    ADD COLUMN FullName VARCHAR(121)
        GENERATED ALWAYS AS (NULLIF(TRIM(CONCAT_WS(' ', FirstName, LastName)), '')) STORED
        AFTER LastName;
