# Class Diagram

The application has ~70 classes; the diagrams below show the ones that carry the design.
Form pages show only their base class (UI fields and event handlers are omitted).

## 1. Services and repositories (abstraction, polymorphism, dependency injection)

```mermaid
classDiagram
    direction LR

    class IAppointmentRepository {
        <<interface>>
        +CreateAsync(NewAppointment) Task~int~
        +GetActiveProvidersAsync() Task~IReadOnlyList~ProviderOption~~
        +GetActiveAppointmentTypesAsync() Task~IReadOnlyList~AppointmentTypeOption~~
        +GetAllAsync() Task~IReadOnlyList~AppointmentRecord~~
        +UpdateStatusAsync(int, string) Task
    }
    class IPatientRepository {
        <<interface>>
        +CreateAsync(NewPatient) Task~int~
        +FindByEmailAsync(string) Task~PatientAccount~
    }

    class MySqlAppointmentRepository
    class SqlServerAppointmentRepository
    class MySqlPatientRepository {
        -string connectionString
    }
    class SqlServerPatientRepository {
        -string connectionString
    }

    class AppointmentService {
        -IAppointmentRepository repository
        +AppointmentService(IAppointmentRepository)
        +BookAsync(NewAppointment, int) Task~int~
        +BookWalkInAsync(NewAppointment, int)
        +RequestAsync(NewAppointment) Task~int~
        +CancelAsync(int) Task
        -Validate(NewAppointment)
    }
    class PatientService {
        -IPatientRepository repository
        +PatientService(IPatientRepository)
        +RegisterAsync(...) Task~int~
        +AuthenticateAsync(string, string) Task~PatientAccount~
        +SetFirstPasswordAsync(PatientAccount, string)
        +NeedsPassword(PatientAccount)$ bool
    }
    class ClinicServices {
        <<static>>
        +Appointments$ AppointmentService
        +Patients$ PatientService
    }

    IAppointmentRepository <|.. MySqlAppointmentRepository
    IAppointmentRepository <|.. SqlServerAppointmentRepository
    IPatientRepository <|.. MySqlPatientRepository
    IPatientRepository <|.. SqlServerPatientRepository
    AppointmentService o--> IAppointmentRepository : injected
    PatientService o--> IPatientRepository : injected
    ClinicServices ..> AppointmentService : creates with MySql repo
    ClinicServices ..> PatientService : creates with MySql repo
```

`ClinicServices` is the single place that decides which implementation is used (MySQL). Switching
to SQL Server means changing only that file; the services and forms stay the same.

## 2. Forms and navigation (inheritance, interface)

```mermaid
classDiagram
    direction TB

    class Form {
        <<WinForms>>
    }
    class IFormNavigation {
        <<interface>>
        +ShowPage~TForm~()
        +ReturnToRoot()
    }
    class FormNavigationService {
        -Form owner
        -Form root
        +ShowPage~TForm~()
        +ReturnToRoot()
    }
    class NavigableForm {
        #IFormNavigation Navigation
        #Form NavigationRoot
    }

    IFormNavigation <|.. FormNavigationService
    Form <|-- NavigableForm
    NavigableForm o--> IFormNavigation

    NavigableForm <|-- Form1 : login
    NavigableForm <|-- Signup

    Form <|-- adminDashboard
    Form <|-- receptionistDashboard
    Form <|-- providerDashboard
    Form <|-- patientDashboard
    Form <|-- CreatePasswordDialog
    Form <|-- RescheduleProposalDialog

    class PrintDocument {
        <<.NET>>
    }
    PrintDocument <|-- MedicalPrintDocument : prescriptions, certificates
    PrintDocument <|-- TablePrintDocument : reports, receipts

    class Exception
    Exception <|-- SlotTakenException
```

Every page uses an `IFormNavigation` to move between pages of its area (Admin, Receptionist,
Provider, Patients) while keeping one window position. Other pages and dialogs in each folder
(`adminUsers`, `receptionistBilling`, `providerVisitnote`, `patientMyRecords`, ...) follow the same
pattern as the dashboards shown.

## 3. Models (encapsulation with immutable records)

```mermaid
classDiagram
    class AuthenticatedUser {
        <<record>>
        +string Id
        +string DisplayName
        +string Role
        +int UserId
        +int? ProviderId
    }
    class UserSession {
        <<static>>
        +Current$ AuthenticatedUser
        +CurrentUserId$ int?
        +SignOut()$
    }
    class NewPatient {
        <<record>>
    }
    class PatientAccount {
        <<record>>
    }
    class NewAppointment {
        <<record>>
    }
    class AppointmentRecord {
        <<record>>
    }
    class ProviderOption {
        <<record>>
        +int ProviderId
        +string FullName
    }
    class AppointmentTypeOption {
        <<record>>
        +int AppointmentTypeId
        +string TypeName
        +int DurationMinutes
    }
    UserSession --> AuthenticatedUser : signed-in user
```

## 4. Data-access layer

```mermaid
classDiagram
    direction LR
    class Db {
        <<static>>
        +QueryAsync()
        +ExecuteAsync()
        +InsertAsync() long
        +InTransactionAsync()
        +InTransactionWithRetryAsync()
    }
    class AdminData
    <<static>> AdminData
    class ReceptionData
    <<static>> ReceptionData
    class ProviderData
    <<static>> ProviderData
    class PatientPortalData
    <<static>> PatientPortalData
    class PatientRecordData
    <<static>> PatientRecordData
    class AuditLog
    <<static>> AuditLog
    class ClinicSettings
    <<static>> ClinicSettings
    class PatientNumbers
    <<static>> PatientNumbers
    class PasswordService {
        <<static>>
        +Hash(string) string
        +Verify(string, string) bool
    }

    AdminData ..> Db
    ReceptionData ..> Db
    ProviderData ..> Db
    PatientPortalData ..> Db
    PatientRecordData ..> Db
    AuditLog ..> Db
    ClinicSettings ..> Db
    ReceptionData ..> PatientNumbers
    ProviderData ..> ReceptionData : status change, auto-invoice
    AdminData ..> PasswordService
```

One data class per role keeps all SQL out of the forms. They are `static` because they hold no
state: each call opens its own pooled connection through `Db`.
