-- Clinic services shown in the appointment "Type" box.
-- DurationMinutes spaces the free time slots; Fee is pre-filled when the visit is billed.
-- Fees are placeholders: change them in Admin > Settings to the clinic's real prices.
-- Safe to re-run: existing types (same name) are left unchanged.

USE ClinicDB;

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
