# Clinic Appointment and Patient Record System

A Windows desktop application for a small clinic: patients request appointments, the front desk
confirms and checks them in, providers (doctors) record the visit, and the system bills the visit
automatically. Every role has its own set of screens.

| | |
|---|---|
| **Language / UI** | C#, Windows Forms, .NET 10 (`net10.0-windows`) |
| **Database** | MySQL 8 (database `ClinicDB`), accessed with the MySqlConnector library |
| **Security** | PBKDF2-SHA256 password hashing, parameterized SQL, role-based screens, audit log |

## Documentation

| Document | Contents |
|---|---|
| [Architecture](docs/Architecture.md) | Layers, OOP design, security, design decisions |
| [ERD](docs/ERD.md) | Entity-relationship diagram of all 19 tables |
| [Use cases](docs/UseCases.md) | Use-case diagram and table per role |
| [Class diagram](docs/ClassDiagram.md) | Interfaces, services, repositories, forms, models |
| [Appointment lifecycle](docs/AppointmentLifecycle.md) | Status diagram, booking and billing flow |

Image versions of the main diagrams:
[ERD](Clinic-Appoinment%20And%20Patient-Record%20System/Documentation/ClinicDB_ERD.png) ·
[Class diagram](Clinic-Appoinment%20And%20Patient-Record%20System/Documentation/ClinicSystem_ClassDiagram.png) ·
[Use-case diagram](Clinic-Appoinment%20And%20Patient-Record%20System/Documentation/ClinicUseCaseDiagram.png)

The diagrams in `docs/` are written in Mermaid. They render on GitHub and in the VS Code Markdown preview; to
export a picture, paste the code block into <https://mermaid.live> and download PNG/SVG.

## Features by role

**Administrator**
- Dashboard: today's appointments per provider and recent activity
- Users: create, edit, deactivate, delete accounts; reset passwords
- Providers: profiles, specialty, weekly working hours with breaks, time blocks (leave)
- Settings: clinic settings (e.g. minimum password length, booking window) and appointment types with duration and fee
- Reports: cancellations / no-shows per weekday, billed vs. collected revenue, visits per patient
- Access log: sign-ins, record views and changes

**Receptionist**
- Register and search patients (duplicate-patient check), give patients online portal access
- Book, confirm, check in, cancel, mark no-show and reschedule appointments
- Walk-in queue and early check-in
- Billing: visits ready for checkout, invoices, full payment with change, void invoices, receipts

**Provider (doctor)**
- Today's patient queue: start and complete visits
- Schedule and working hours
- Visit notes: chief complaint, observations, treatment plan, diagnoses, prescriptions; printing

**Patient**
- Self sign-up and first-password setup
- Request an appointment in a free time slot (from tomorrow on)
- View, cancel or reschedule own online bookings; read messages from the clinic
- View own visit records, prescriptions and bills; update contact details and password

## Setup

1. Install **MySQL 8** and the **.NET 10 SDK** (or a Visual Studio version that supports .NET 10, with the .NET desktop workload).
2. Create the database (MySQL Workbench or command line), in this order:
   ```
   mysql -uroot < "Clinic-Appoinment And Patient-Record System/database/ClinicDB.sql"
   mysql -uroot < "Clinic-Appoinment And Patient-Record System/database/ClinicDB_seed.sql"
   ```
3. Check the connection string named `ClinicDB` in
   `Clinic-Appoinment And Patient-Record System/App.config`
   (default: `Server=127.0.0.1;Port=3306;Database=ClinicDB;User ID=root;Password=;`).
4. Open `Clinic-Appoinment And Patient-Record System.slnx` in Visual Studio and run (F5).
5. Sign in with **admin / password**, change the password, then create staff accounts and provider hours.

### Database scripts (`database/`)

| Script | When to use |
|---|---|
| `ClinicDB.sql` | Fresh install. **Drops** and recreates the database. |
| `ClinicDB_seed.sql` | After `ClinicDB.sql`: admin account and 10 appointment types. |
| `ClinicDB_upgrade.sql` | Existing database: brings it to the current schema without losing data; safe to run repeatedly. |
| `ClinicDB_cleanup.sql` | Removes all test data, keeps tables and settings. Back up first. |

## Project structure

```
Clinic-Appoinment And Patient-Record System/      WinForms application
├── Program.cs, Form1.cs (login), Signup.cs, CreatePasswordDialog.cs
├── Admin/            administrator screens
├── Receptionist/     front-desk screens
├── Provider/         doctor screens
├── Patients/         patient portal screens
├── database/         SQL scripts (create, seed, upgrade, cleanup)
└── Clinic-Appoinment And Patient-Record System/
    ├── Database/     all SQL and data access (Db helper, *Data classes, services, repositories)
    └── *.cs          shared models, navigation, UI helpers, printing, password hashing
docs/                 architecture and diagrams
```
