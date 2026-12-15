-- ClinicDB schema (MySQL) - FRESH INSTALL ONLY.
-- WARNING: this script DROPS the ClinicDB database and recreates it empty.
--          All patients, appointments, invoices and accounts in it are lost.
--          To update an existing database without losing data, run ClinicDB_upgrade.sql instead.
--
-- New PC:     ClinicDB.sql  ->  ClinicDB_seed.sql
-- Existing:   ClinicDB_upgrade.sql   (safe to run any number of times)
-- Reset data: ClinicDB_cleanup.sql   (back up first)

DROP DATABASE IF EXISTS ClinicDB;

SET NAMES utf8mb4;

CREATE DATABASE ClinicDB;

USE ClinicDB;

CREATE TABLE Role (
    RoleId INT AUTO_INCREMENT PRIMARY KEY,
    RoleName VARCHAR(30) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE UserAccount (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    RoleId INT NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FirstName VARCHAR(60),
    LastName VARCHAR(60),
    -- Computed from FirstName + LastName; read-only (write FirstName/LastName instead).
    FullName VARCHAR(121) GENERATED ALWAYS AS (NULLIF(TRIM(CONCAT_WS(' ', FirstName, LastName)), '')) STORED,
    Email VARCHAR(100),
    Phone VARCHAR(20),
    IsActive TINYINT(1),
    CreatedAt DATETIME,

    FOREIGN KEY (RoleId) REFERENCES Role(RoleId)
) ENGINE=InnoDB;

CREATE TABLE Patient (
    PatientId INT AUTO_INCREMENT PRIMARY KEY,
    PatientNumber VARCHAR(20) NOT NULL UNIQUE,
    UserId INT UNIQUE,
    FirstName VARCHAR(60),
    LastName VARCHAR(60),
    DateOfBirth DATE,
    Phone VARCHAR(20),
    Email VARCHAR(100),
    EmergencyContactName VARCHAR(100),
    EmergencyContactPhone VARCHAR(20),
    ConsentGiven TINYINT(1),
    ConsentDate DATE,
    IsActive TINYINT(1),

    FOREIGN KEY (UserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE PatientMedicalProfile (
    PatientId INT PRIMARY KEY,
    Allergies VARCHAR(500),
    MedicalHistory VARCHAR(1000),
    Notes VARCHAR(1000),

    FOREIGN KEY (PatientId) REFERENCES Patient(PatientId)
) ENGINE=InnoDB;

CREATE TABLE Provider (
    ProviderId INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL UNIQUE,
    Specialty VARCHAR(80),
    Phone VARCHAR(20),
    IsActive TINYINT(1),

    FOREIGN KEY (UserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE ProviderAvailability (
    AvailabilityId INT AUTO_INCREMENT PRIMARY KEY,
    ProviderId INT NOT NULL,
    DayOfWeek TINYINT,
    StartTime TIME,
    EndTime TIME,
    BreakStart TIME,
    BreakEnd TIME,

    FOREIGN KEY (ProviderId) REFERENCES Provider(ProviderId)
) ENGINE=InnoDB;

CREATE TABLE ProviderTimeBlock (
    BlockId INT AUTO_INCREMENT PRIMARY KEY,
    ProviderId INT NOT NULL,
    StartDateTime DATETIME,
    EndDateTime DATETIME,
    Reason VARCHAR(200),

    FOREIGN KEY (ProviderId) REFERENCES Provider(ProviderId)
) ENGINE=InnoDB;

CREATE TABLE AppointmentType (
    AppointmentTypeId INT AUTO_INCREMENT PRIMARY KEY,
    TypeName VARCHAR(60) NOT NULL UNIQUE,
    DurationMinutes INT,
    Fee DECIMAL(10,2),
    IsActive TINYINT(1)
) ENGINE=InnoDB;

CREATE TABLE AppointmentStatus (
    StatusId INT AUTO_INCREMENT PRIMARY KEY,
    StatusName VARCHAR(20) NOT NULL UNIQUE
) ENGINE=InnoDB;

CREATE TABLE Appointment (
    AppointmentId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    ProviderId INT NOT NULL,
    AppointmentTypeId INT NOT NULL,
    StatusId INT NOT NULL,
    BookedByUserId INT NOT NULL,
    StartDateTime DATETIME,
    EndDateTime DATETIME,
    ReasonForVisit VARCHAR(300),
    CancellationReason VARCHAR(300),
    ArrivalTime DATETIME,
    CreatedAt DATETIME,
    -- Note from the front desk to the patient when it proposes a new time (status 'Awaiting Patient').
    ClinicMessage VARCHAR(300) NULL,

    FOREIGN KEY (PatientId) REFERENCES Patient(PatientId),
    FOREIGN KEY (ProviderId) REFERENCES Provider(ProviderId),
    FOREIGN KEY (AppointmentTypeId) REFERENCES AppointmentType(AppointmentTypeId),
    FOREIGN KEY (StatusId) REFERENCES AppointmentStatus(StatusId),
    FOREIGN KEY (BookedByUserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE AppointmentHistory (
    HistoryId INT AUTO_INCREMENT PRIMARY KEY,
    AppointmentId INT NOT NULL,
    ChangedByUserId INT NOT NULL,
    ChangeType VARCHAR(30),
    OldValue VARCHAR(200),
    NewValue VARCHAR(200),
    ChangedAt DATETIME,

    FOREIGN KEY (AppointmentId) REFERENCES Appointment(AppointmentId),
    FOREIGN KEY (ChangedByUserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE VisitRecord (
    VisitId INT AUTO_INCREMENT PRIMARY KEY,
    AppointmentId INT NOT NULL UNIQUE,
    ChiefComplaint VARCHAR(300),
    Observations VARCHAR(2000),
    TreatmentPlan VARCHAR(2000),
    IsComplete TINYINT(1),
    CompletedAt DATETIME,

    FOREIGN KEY (AppointmentId) REFERENCES Appointment(AppointmentId)
) ENGINE=InnoDB;

CREATE TABLE Diagnosis (
    DiagnosisId INT AUTO_INCREMENT PRIMARY KEY,
    VisitId INT NOT NULL,
    Description VARCHAR(300),
    DiagnosisCode VARCHAR(20),

    FOREIGN KEY (VisitId) REFERENCES VisitRecord(VisitId)
) ENGINE=InnoDB;

CREATE TABLE Prescription (
    PrescriptionId INT AUTO_INCREMENT PRIMARY KEY,
    VisitId INT NOT NULL,
    MedicationName VARCHAR(100),
    Dosage VARCHAR(50),
    Frequency VARCHAR(50),
    Duration VARCHAR(50),
    Instructions VARCHAR(300),

    FOREIGN KEY (VisitId) REFERENCES VisitRecord(VisitId)
) ENGINE=InnoDB;

CREATE TABLE Invoice (
    InvoiceId INT AUTO_INCREMENT PRIMARY KEY,
    InvoiceNumber VARCHAR(20) NOT NULL UNIQUE,
    PatientId INT NOT NULL,
    AppointmentId INT,
    CreatedByUserId INT NOT NULL,
    InvoiceDate DATETIME,
    -- Voided invoices are kept for the audit trail but excluded from balances and revenue.
    VoidedAt DATETIME NULL,
    VoidedByUserId INT NULL,
    VoidReason VARCHAR(200) NULL,

    FOREIGN KEY (PatientId) REFERENCES Patient(PatientId),
    FOREIGN KEY (AppointmentId) REFERENCES Appointment(AppointmentId),
    FOREIGN KEY (CreatedByUserId) REFERENCES UserAccount(UserId),
    CONSTRAINT invoice_voided_by_fk FOREIGN KEY (VoidedByUserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE InvoiceItem (
    InvoiceItemId INT AUTO_INCREMENT PRIMARY KEY,
    InvoiceId INT NOT NULL,
    Description VARCHAR(200),
    Quantity INT,
    UnitPrice DECIMAL(10,2),

    FOREIGN KEY (InvoiceId) REFERENCES Invoice(InvoiceId)
) ENGINE=InnoDB;

CREATE TABLE Payment (
    PaymentId INT AUTO_INCREMENT PRIMARY KEY,
    InvoiceId INT NOT NULL,
    ReceivedByUserId INT NOT NULL,
    PaymentDate DATETIME,
    Amount DECIMAL(10,2),
    Method VARCHAR(20),

    FOREIGN KEY (InvoiceId) REFERENCES Invoice(InvoiceId),
    FOREIGN KEY (ReceivedByUserId) REFERENCES UserAccount(UserId)
) ENGINE=InnoDB;

CREATE TABLE AccessLog (
    LogId BIGINT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    PatientId INT,
    VisitId INT,
    Action VARCHAR(30),
    LoggedAt DATETIME,

    FOREIGN KEY (UserId) REFERENCES UserAccount(UserId),
    FOREIGN KEY (PatientId) REFERENCES Patient(PatientId),
    FOREIGN KEY (VisitId) REFERENCES VisitRecord(VisitId)
) ENGINE=InnoDB;

CREATE TABLE ClinicSetting (
    SettingKey VARCHAR(50) PRIMARY KEY,
    SettingValue VARCHAR(200)
) ENGINE=InnoDB;

-- Patient numbers (P-YYYY-NNNN) are assigned by the application when a patient is created and are
-- permanent: they are printed on prescriptions, certificates and receipts.
DELIMITER $$
CREATE TRIGGER patient_number_locked BEFORE UPDATE ON Patient
FOR EACH ROW
BEGIN
    -- Binary comparison: even a change of letter case counts as editing the number.
    IF NOT (CAST(NEW.PatientNumber AS BINARY) <=> CAST(OLD.PatientNumber AS BINARY)) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Patient numbers cannot be changed.';
    END IF;
END$$
DELIMITER ;

INSERT INTO Role (RoleName) VALUES
('Admin'),
('Patient'),
('Provider'),
('Receptionist');

INSERT INTO AppointmentStatus (StatusName) VALUES
('Requested'),
('Confirmed'),
('Checked In'),
('In Progress'),
('Completed'),
('Cancelled'),
('No Show'),
('Awaiting Patient');
