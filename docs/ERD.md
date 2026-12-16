# Entity-Relationship Diagram (ClinicDB)

Source: `Clinic-Appoinment And Patient-Record System/database/ClinicDB.sql` (MySQL 8, InnoDB).
19 tables. PK = primary key, FK = foreign key, UK = unique.

```mermaid
erDiagram
    Role ||--o{ UserAccount : "has"
    UserAccount |o--o| Patient : "patient login"
    UserAccount ||--o| Provider : "provider login"
    Patient ||--o| PatientMedicalProfile : "has"
    Provider ||--o{ ProviderAvailability : "works"
    Provider ||--o{ ProviderTimeBlock : "is blocked"
    Patient ||--o{ Appointment : "books"
    Provider ||--o{ Appointment : "sees"
    AppointmentType ||--o{ Appointment : "classifies"
    AppointmentStatus ||--o{ Appointment : "describes"
    UserAccount ||--o{ Appointment : "booked by"
    Appointment ||--o{ AppointmentHistory : "changes"
    UserAccount ||--o{ AppointmentHistory : "changed by"
    Appointment ||--o| VisitRecord : "documented in"
    VisitRecord ||--o{ Diagnosis : "has"
    VisitRecord ||--o{ Prescription : "has"
    Patient ||--o{ Invoice : "billed"
    Appointment |o--o{ Invoice : "billed for"
    UserAccount ||--o{ Invoice : "created / voided by"
    Invoice ||--o{ InvoiceItem : "contains"
    Invoice ||--o{ Payment : "paid by"
    UserAccount ||--o{ Payment : "received by"
    UserAccount ||--o{ AccessLog : "performs"
    Patient |o--o{ AccessLog : "about"
    VisitRecord |o--o{ AccessLog : "about"

    Role {
        int RoleId PK
        varchar RoleName UK
    }
    UserAccount {
        int UserId PK
        int RoleId FK
        varchar Username UK
        varchar PasswordHash
        varchar FirstName
        varchar LastName
        varchar FullName "generated"
        varchar Email
        varchar Phone
        tinyint IsActive
        datetime CreatedAt
    }
    Patient {
        int PatientId PK
        varchar PatientNumber UK "P-YYYY-NNNN, locked by trigger"
        int UserId FK "UK, nullable"
        varchar FirstName
        varchar LastName
        date DateOfBirth
        varchar Phone
        varchar Email
        varchar EmergencyContactName
        varchar EmergencyContactPhone
        tinyint ConsentGiven
        date ConsentDate
        tinyint IsActive
    }
    PatientMedicalProfile {
        int PatientId PK, FK
        varchar Allergies
        varchar MedicalHistory
        varchar Notes
    }
    Provider {
        int ProviderId PK
        int UserId FK "UK"
        varchar Specialty
        varchar Phone
        tinyint IsActive
    }
    ProviderAvailability {
        int AvailabilityId PK
        int ProviderId FK
        tinyint DayOfWeek
        time StartTime
        time EndTime
        time BreakStart
        time BreakEnd
    }
    ProviderTimeBlock {
        int BlockId PK
        int ProviderId FK
        datetime StartDateTime
        datetime EndDateTime
        varchar Reason
    }
    AppointmentType {
        int AppointmentTypeId PK
        varchar TypeName UK
        int DurationMinutes
        decimal Fee
        tinyint IsActive
    }
    AppointmentStatus {
        int StatusId PK
        varchar StatusName UK
    }
    Appointment {
        int AppointmentId PK
        int PatientId FK
        int ProviderId FK
        int AppointmentTypeId FK
        int StatusId FK
        int BookedByUserId FK
        datetime StartDateTime
        datetime EndDateTime
        varchar ReasonForVisit
        varchar CancellationReason
        datetime ArrivalTime
        datetime CreatedAt
        varchar ClinicMessage
    }
    AppointmentHistory {
        int HistoryId PK
        int AppointmentId FK
        int ChangedByUserId FK
        varchar ChangeType
        varchar OldValue
        varchar NewValue
        datetime ChangedAt
    }
    VisitRecord {
        int VisitId PK
        int AppointmentId FK "UK"
        varchar ChiefComplaint
        varchar Observations
        varchar TreatmentPlan
        tinyint IsComplete
        datetime CompletedAt
    }
    Diagnosis {
        int DiagnosisId PK
        int VisitId FK
        varchar Description
        varchar DiagnosisCode
    }
    Prescription {
        int PrescriptionId PK
        int VisitId FK
        varchar MedicationName
        varchar Dosage
        varchar Frequency
        varchar Duration
        varchar Instructions
    }
    Invoice {
        int InvoiceId PK
        varchar InvoiceNumber UK "INV-NNNN"
        int PatientId FK
        int AppointmentId FK "nullable"
        int CreatedByUserId FK
        datetime InvoiceDate
        datetime VoidedAt
        int VoidedByUserId FK
        varchar VoidReason
    }
    InvoiceItem {
        int InvoiceItemId PK
        int InvoiceId FK
        varchar Description
        int Quantity
        decimal UnitPrice
    }
    Payment {
        int PaymentId PK
        int InvoiceId FK
        int ReceivedByUserId FK
        datetime PaymentDate
        decimal Amount
        varchar Method
    }
    AccessLog {
        bigint LogId PK
        int UserId FK
        int PatientId FK "nullable"
        int VisitId FK "nullable"
        varchar Action
        datetime LoggedAt
    }
    ClinicSetting {
        varchar SettingKey PK
        varchar SettingValue
    }
```

## Table groups

| Group | Tables | Purpose |
|---|---|---|
| Accounts | Role, UserAccount | Logins for all 4 roles; `FullName` is computed by MySQL from first + last name |
| Patients | Patient, PatientMedicalProfile | Demographics, emergency contact, consent; allergies and history (1:1) |
| Providers | Provider, ProviderAvailability, ProviderTimeBlock | Doctor profile, weekly hours with break, leave / blocked time |
| Scheduling | AppointmentType, AppointmentStatus, Appointment, AppointmentHistory | Bookings, lookups, and a full change history |
| Clinical | VisitRecord, Diagnosis, Prescription | One visit note per appointment (1:1), many diagnoses and prescriptions |
| Billing | Invoice, InvoiceItem, Payment | Invoices with line items; voided invoices are kept, not deleted |
| Audit / config | AccessLog, ClinicSetting | Who viewed or changed what; key-value clinic settings |

## Design notes

- **Normalization:** lookups (`Role`, `AppointmentStatus`, `AppointmentType`) are separate tables, so
  names and fees are stored once. Invoice totals are not stored; they are computed from
  `InvoiceItem` (`Quantity * UnitPrice`) minus `Payment`, so they can never disagree.
- **Integrity:** every relationship is a foreign key. `UNIQUE` keys enforce one patient record per
  login, one provider profile per login, one visit note per appointment, and unique patient and
  invoice numbers.
- **Trigger `patient_number_locked`:** refuses any update that changes `Patient.PatientNumber`,
  because the number is printed on prescriptions, certificates and receipts.
- **Soft delete:** invoices are voided (`VoidedAt`, `VoidedByUserId`, `VoidReason`) and appointment
  types are deactivated (`IsActive = 0`), so history and reports stay correct.
