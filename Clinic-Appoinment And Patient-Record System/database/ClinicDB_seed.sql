-- Starter data for ClinicDB (MySQL). Run AFTER ClinicDB.sql.
-- Creates only the default administrator account:
--   admin / password  -> Admin   (stored as a PBKDF2-SHA256 hash; change it after first login)
-- Everything else (services, staff, provider hours, patients) is entered through the application.

USE ClinicDB;

INSERT INTO UserAccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'admin', 'PBKDF2-SHA256$100000$brcCrVEEtEVAtsihVc9B/A==$Z+SLps1oxlHuJJJyoUYrPcPn2sefBsMiSMf4B4RfvyU=',
       'System', 'Administrator', NULL, NULL, 1, NOW()
FROM Role WHERE RoleName = 'Admin';
