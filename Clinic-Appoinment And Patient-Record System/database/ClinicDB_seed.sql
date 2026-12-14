-- Starter data for ClinicDB (MySQL). Run AFTER ClinicDB.sql on a fresh install.
-- Creates:
--   * the default administrator account:
--       admin / password  -> Admin   (stored as a PBKDF2-SHA256 hash; change it after first login)
--   * the clinic services shown in the appointment "Type" box.
-- Staff, provider hours and patients are entered through the application.

SET NAMES utf8mb4;
USE ClinicDB;

INSERT INTO UserAccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'admin', 'PBKDF2-SHA256$100000$brcCrVEEtEVAtsihVc9B/A==$Z+SLps1oxlHuJJJyoUYrPcPn2sefBsMiSMf4B4RfvyU=',
       'System', 'Administrator', NULL, NULL, 1, NOW()
FROM Role WHERE RoleName = 'Admin';

-- Appointment types. DurationMinutes spaces the free time slots; Fee is what the visit is billed
-- when the provider marks it Completed. Fees are placeholders: change them in Admin > Settings.
-- INSERT IGNORE leaves an existing type with the same name unchanged.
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
