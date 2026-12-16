# Use Cases

Four actors, each with their own screens. All actors sign in through the login screen (`Form1`);
the role on the account decides which dashboard opens.

## Use-case diagram

```mermaid
flowchart LR
    Patient(["👤 Patient"])
    Receptionist(["👤 Receptionist"])
    Provider(["👤 Provider"])
    Admin(["👤 Administrator"])

    subgraph System["Clinic Appointment and Patient Record System"]
        UC1([Sign in / Sign out])
        UC2([Sign up / Create first password])
        UC3([Request appointment])
        UC4([View, cancel, reschedule own appointments])
        UC5([View own records and bills])
        UC6([Update own profile / password])

        UC7([Register and search patients])
        UC8([Book, confirm, reschedule appointments])
        UC9([Check in / walk-in queue])
        UC10([Cancel / mark no-show])
        UC11([Create invoice, take payment, void invoice])

        UC12([View patient queue and schedule])
        UC13([Start and complete visit])
        UC14([Write visit note, diagnoses, prescriptions])
        UC15([Print prescription / certificate])

        UC16([Manage user accounts])
        UC17([Manage providers, hours, time blocks])
        UC18([Manage appointment types and settings])
        UC19([View reports])
        UC20([View access log])
    end

    Patient --- UC1 & UC2 & UC3 & UC4 & UC5 & UC6
    Receptionist --- UC1 & UC7 & UC8 & UC9 & UC10 & UC11
    Provider --- UC1 & UC12 & UC13 & UC14 & UC15
    Admin --- UC1 & UC16 & UC17 & UC18 & UC19 & UC20
```

## Use-case table

| # | Use case | Actor | Screen | Main result |
|---|---|---|---|---|
| UC1 | Sign in / sign out | All | `Form1` | Opens the dashboard for the account's role; sign-in is logged |
| UC2 | Sign up / create first password | Patient | `Signup`, `CreatePasswordDialog` | Patient record with permanent number `P-YYYY-NNNN`; hashed password |
| UC3 | Request appointment | Patient | `patientBookAppointment` | Appointment in a free slot, status **Requested** |
| UC4 | Manage own appointments | Patient | `patientMyAppointments` | Cancel (with reason) or move to another free slot (back to Requested) |
| UC5 | View own records and bills | Patient | `patientMyRecords` | Completed visits, diagnoses, prescriptions, invoices |
| UC6 | Update profile / password | Patient | `patientProfile` | Contact details and password changed |
| UC7 | Register and search patients | Receptionist | `receptionistPatients` | New patient (duplicate check); optional portal access by email |
| UC8 | Book / confirm / reschedule | Receptionist | `receptionistAppointments`, `RescheduleProposalDialog` | Appointment **Confirmed**; history row written |
| UC9 | Check in / walk-in | Receptionist | `receptionistAppointments`, `receptionistDashboard` | Status **Checked In**, arrival time stamped, patient in provider queue |
| UC10 | Cancel / no-show | Receptionist | `receptionistAppointments` | Status **Cancelled** (with reason) or **No Show** |
| UC11 | Billing | Receptionist | `receptionistBilling` | Invoice paid in full (change shown) or voided with reason; receipt |
| UC12 | Queue and schedule | Provider | `providerDashboard`, `providerSchedule` | Today's checked-in patients; working hours |
| UC13 | Start / complete visit | Provider | `providerDashboard` | **In Progress** → **Completed**; invoice created automatically |
| UC14 | Visit note | Provider | `providerVisitnote` | Visit record, diagnoses, prescriptions saved in one transaction |
| UC15 | Print documents | Provider | `providerVisitnote` | Prescription / medical certificate printed |
| UC16 | Manage users | Admin | `adminUsers` | Accounts created, edited, deactivated, deleted; password reset |
| UC17 | Manage providers | Admin | `adminProviders` | Provider profile, weekly hours, time blocks |
| UC18 | Settings | Admin | `adminSettings` | Appointment types (duration, fee), clinic settings |
| UC19 | Reports | Admin | `adminReports` | Cancellations / no-shows, revenue billed vs. collected, visits per patient |
| UC20 | Access log | Admin | `adminAccessLog` | Who signed in, viewed or changed records, and when |

## Example: UC3 Request appointment

| | |
|---|---|
| **Actor** | Patient |
| **Precondition** | Patient is signed in |
| **Main flow** | 1. Patient opens *Book Appointment*. 2. Chooses provider, appointment type and date (tomorrow or later). 3. System lists free times from the provider's hours, minus breaks, time blocks and existing appointments. 4. Patient picks a time and enters the reason. 5. System re-checks the slot inside a transaction and saves the appointment as **Requested**. |
| **Alternative** | 5a. The time was taken meanwhile → message "slot taken", list refreshes, nothing saved. |
| **Postcondition** | Appointment visible to the receptionist for confirmation; history row written. |
