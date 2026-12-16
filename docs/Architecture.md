# Architecture

## Layers

```mermaid
flowchart TB
    subgraph UI["Presentation layer (Windows Forms)"]
        L[Form1 login / Signup]
        A[Admin/*]
        R[Receptionist/*]
        P[Provider/*]
        PT[Patients/*]
        H[Shared UI helpers<br/>NavigableForm, FormNavigationService,<br/>ButtonStyles, UiFonts, UiLayout,<br/>RequiredFields, PhoneInput, printing]
    end
    subgraph BL["Service / business-rule layer"]
        S[AppointmentService, PatientService,<br/>StaffAuthService, PasswordService,<br/>ClinicSettings, PatientNumbers, AuditLog]
    end
    subgraph DAL["Data-access layer"]
        D[AdminData, ReceptionData, ProviderData,<br/>PatientPortalData, PatientRecordData]
        RP[IAppointmentRepository / IPatientRepository<br/>MySql* and SqlServer* implementations]
        DB[Db helper<br/>connections, parameters, transactions, retry]
    end
    M[(MySQL 8<br/>ClinicDB)]

    UI --> BL
    UI --> D
    BL --> RP
    BL --> D
    D --> DB
    RP --> M
    DB --> M
```

| Layer | Responsibility | Rule |
|---|---|---|
| Presentation | Screens, input validation, messages | No SQL in any form |
| Services | Business rules (booking window, password length, patient numbers, hashing, audit) | Independent of screen layout |
| Data access | All SQL, transactions, locking | Only place that talks to MySQL |
| Database | Tables, keys, trigger, lookup data | Enforces integrity even if code has a bug |

## Object-oriented design

| Principle | Where it is used |
|---|---|
| **Abstraction** | `IAppointmentRepository`, `IPatientRepository`, `IFormNavigation` describe *what* is done, not *how* |
| **Encapsulation** | Services keep their repository in a `private readonly` field; data is passed as immutable `record` types (`NewAppointment`, `NewPatient`, `AuthenticatedUser`, ...); internal helpers are `private` |
| **Inheritance** | `NavigableForm : Form`; every screen and dialog derives from `Form`; `MedicalPrintDocument` and `TablePrintDocument` derive from `PrintDocument`; `SlotTakenException : Exception` |
| **Polymorphism** | Two implementations per repository interface (MySQL and SQL Server); services call the interface and don't know which one runs. Overridden `OnPrintPage` in the print documents |
| **Dependency injection** | `AppointmentService(IAppointmentRepository)` and `PatientService(IPatientRepository)` receive their repository through the constructor; `ClinicServices` wires them up in one place |
| **Single responsibility** | One data class per role, one helper per concern (passwords, patient numbers, audit log, settings, printing) |

**Why many data classes are `static`:** they keep no state between calls; each method opens its
own pooled connection through `Db`. A static class avoids creating objects that would hold
nothing. Where swapping the implementation is useful (appointments, patients), an interface and
an instance class are used instead.

## Security

- **Passwords** are hashed with PBKDF2-SHA256, 100,000 iterations, random salt (`PasswordService`);
  plain-text passwords are never stored.
- **SQL injection** is prevented: every query uses parameters (`("@name", value)` in `Db`), never string concatenation of user input.
- **Role-based access:** the role on the account decides which screens open; patients only ever
  query their own `PatientId`; receptionists see appointments and bills but not clinical notes.
- **Audit trail:** sign-ins, failed sign-ins, record views and changes go to `AccessLog`;
  appointment changes go to `AppointmentHistory`.
- **First-password flow:** accounts created by staff have no password; the user must create one at first sign-in.

## Concurrency and data integrity

| Risk | Protection |
|---|---|
| Two people book the same time | Booking transaction locks the provider row, re-checks the slot, then inserts |
| Same patient number or invoice number given twice | Number read with `FOR UPDATE` inside the insert transaction + `UNIQUE` index; deadlocks are retried |
| Double click / two users change a status | Current status read with a row lock; final statuses can't be changed |
| Payment and void at the same moment | Invoice row is locked; an invoice with payments can't be voided |
| Patient number edited | Database trigger `patient_number_locked` rejects it |
| Visit completed but not billed | Completion and auto-invoice run in one transaction |

## Design decisions

- **Invoices are voided, never deleted**, and appointment types are deactivated, so reports and history stay correct.
- **Totals are computed, not stored** (items − payments), so a balance can never be out of date.
- **Full payment only**: simpler cash handling at the front desk; change is computed and shown.
- **Upgrade script instead of re-creating the database**: `ClinicDB_upgrade.sql` checks
  `information_schema` before each step, so existing clinic data is kept and the script can run any number of times.
