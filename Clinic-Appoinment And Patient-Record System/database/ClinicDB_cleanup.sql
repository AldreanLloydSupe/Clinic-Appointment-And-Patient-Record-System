-- Removes all test/sample data from ClinicDB while keeping every table, the lookup rows
-- (Role, AppointmentStatus) and the clinic configuration (AppointmentType, ClinicSetting).
-- Afterwards the only account is the administrator:  admin / password  (change it after login).
--
-- Back up first:  mysqldump -uroot clinicdb > clinicdb_backup.sql

USE ClinicDB;

START TRANSACTION;

-- Children before parents so no foreign key is violated.
DELETE FROM Payment;
DELETE FROM InvoiceItem;
DELETE FROM Invoice;
DELETE FROM AccessLog;
DELETE FROM Prescription;
DELETE FROM Diagnosis;
DELETE FROM VisitRecord;
DELETE FROM AppointmentHistory;
DELETE FROM Appointment;
DELETE FROM ProviderTimeBlock;
DELETE FROM ProviderAvailability;
DELETE FROM Provider;
DELETE FROM PatientMedicalProfile;
DELETE FROM Patient;
DELETE FROM UserAccount;

COMMIT;

-- Restart the ID counters (ALTER TABLE commits implicitly, so it runs after the transaction).
ALTER TABLE Payment AUTO_INCREMENT = 1;
ALTER TABLE InvoiceItem AUTO_INCREMENT = 1;
ALTER TABLE Invoice AUTO_INCREMENT = 1;
ALTER TABLE AccessLog AUTO_INCREMENT = 1;
ALTER TABLE Prescription AUTO_INCREMENT = 1;
ALTER TABLE Diagnosis AUTO_INCREMENT = 1;
ALTER TABLE VisitRecord AUTO_INCREMENT = 1;
ALTER TABLE AppointmentHistory AUTO_INCREMENT = 1;
ALTER TABLE Appointment AUTO_INCREMENT = 1;
ALTER TABLE ProviderTimeBlock AUTO_INCREMENT = 1;
ALTER TABLE ProviderAvailability AUTO_INCREMENT = 1;
ALTER TABLE Provider AUTO_INCREMENT = 1;
ALTER TABLE Patient AUTO_INCREMENT = 1;
ALTER TABLE UserAccount AUTO_INCREMENT = 1;

-- Default administrator. Password "password", stored as a PBKDF2-SHA256 hash (see PasswordService.cs).
INSERT INTO UserAccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'admin', 'PBKDF2-SHA256$100000$brcCrVEEtEVAtsihVc9B/A==$Z+SLps1oxlHuJJJyoUYrPcPn2sefBsMiSMf4B4RfvyU=',
       'System', 'Administrator', NULL, NULL, 1, NOW()
FROM Role WHERE RoleName = 'Admin';
