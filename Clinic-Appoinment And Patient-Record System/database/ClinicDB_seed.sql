-- Starter data for ClinicDB (MySQL). Run AFTER ClinicDB.sql.
-- All seeded staff accounts use the password: password  (change them after first login)
--   clinicadmin  -> Admin
--   msantos      -> Receptionist
--   dreyes       -> Provider (Dr. Ana Reyes)
-- The built-in "admin" / "password" login in AdminAuthenticator.cs still works without the database.

USE ClinicDB;

INSERT INTO AppointmentType (TypeName, DurationMinutes, Fee, IsActive) VALUES
('General Consultation', 30, 500.00, 1),
('Follow-up', 15, 300.00, 1),
('Skin Consultation', 30, 700.00, 1),
('Pediatric Check-up', 30, 600.00, 1),
('Laboratory Test', 15, 750.00, 1);

INSERT INTO UserAccount (RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'clinicadmin', 'PBKDF2-SHA256$100000$EOpryY6Wz06LDVGyNTrqCg==$luM35gAFGw13cuBnBnhfITwmbb9UDkXi43tNNxH88W4=',
       'System Administrator', 'admin@clinic.example', NULL, 1, NOW()
FROM Role WHERE RoleName = 'Admin';

INSERT INTO UserAccount (RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'msantos', 'PBKDF2-SHA256$100000$VOBsU/OMJjoygdlNCA0ZWQ==$MruP7nCnUOrz63egcRXOKdq8rtJLyATEmI/xHcExHnA=',
       'Maria Santos', 'maria@clinic.example', '0917 555 0002', 1, NOW()
FROM Role WHERE RoleName = 'Receptionist';

INSERT INTO UserAccount (RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt)
SELECT RoleId, 'dreyes', 'PBKDF2-SHA256$100000$D0alBI00NO9ypaVMiDKZ/g==$+DMbPLNqyZmimPyYLdaYsecb3xqkWQZbVMsccbD2eJA=',
       'Dr. Ana Reyes', 'ana.reyes@clinic.example', '0917 555 0003', 1, NOW()
FROM Role WHERE RoleName = 'Provider';

INSERT INTO Provider (UserId, Specialty, Phone, IsActive)
SELECT UserId, 'General Medicine', '0917 555 0003', 1 FROM UserAccount WHERE Username = 'dreyes';

-- Weekly hours. DayOfWeek uses .NET System.DayOfWeek numbering: 0 = Sunday ... 6 = Saturday.
INSERT INTO ProviderAvailability (ProviderId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd)
SELECT p.ProviderId, d.DayNo, '09:00:00', '17:00:00', '12:00:00', '13:00:00'
FROM Provider AS p
INNER JOIN UserAccount AS ua ON ua.UserId = p.UserId
CROSS JOIN (SELECT 1 AS DayNo UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5) AS d
WHERE ua.Username = 'dreyes';

INSERT INTO ClinicSetting (SettingKey, SettingValue) VALUES
('ClinicName', 'Family Care Clinic'),
('SlotMinutes', '15');
