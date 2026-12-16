# Appointment Lifecycle

Statuses come from the `AppointmentStatus` table. Every status change is saved in
`AppointmentHistory` (who, when, old value, new value). `Completed`, `Cancelled` and `No Show` are
final: the database code (`ReceptionData.ChangeStatusAsync`) refuses to change them again.

## Status diagram

```mermaid
stateDiagram-v2
    [*] --> Requested : Patient books online
    [*] --> Confirmed : Receptionist books
    [*] --> CheckedIn : Receptionist books a walk-in

    Requested --> Confirmed : Receptionist confirms
    Requested --> Requested : Patient reschedules
    Confirmed --> Requested : Patient reschedules
    Requested --> Confirmed : Receptionist moves to a new time
    Confirmed --> Confirmed : Receptionist moves to a new time
    AwaitingPatient --> Confirmed : Receptionist confirms (older records)

    Confirmed --> CheckedIn : Receptionist checks in (or early check-in)
    CheckedIn --> InProgress : Provider starts visit
    Confirmed --> InProgress : Provider starts visit
    InProgress --> Completed : Provider completes visit note

    Requested --> Cancelled : Patient or receptionist cancels
    Confirmed --> Cancelled : Patient or receptionist cancels
    Confirmed --> NoShow : Receptionist marks no-show

    Completed --> [*]
    Cancelled --> [*]
    NoShow --> [*]

    CheckedIn : Checked In
    InProgress : In Progress
    NoShow : No Show
    AwaitingPatient : Awaiting Patient
```

| Status | Meaning | Who sees it |
|---|---|---|
| Requested | Patient asked for this time online; the clinic has not confirmed yet | Patient, receptionist |
| Confirmed | Clinic confirmed the time | Patient, receptionist; provider for online bookings |
| Checked In | Patient arrived (`ArrivalTime` stamped) and is in the provider's queue | All staff |
| In Progress | Provider started the consultation | All staff |
| Completed | Visit note finished; invoice created automatically | All |
| Cancelled | Cancelled with a reason (`CancellationReason`) | All |
| No Show | Patient did not come | Staff |
| Awaiting Patient | Older reschedule flow; now only waits for the clinic to confirm | Patient, receptionist |

## Booking rules

- **Free slots** are generated from the provider's weekly hours (`ProviderAvailability`), skipping
  the break, time blocks (`ProviderTimeBlock`), other active appointments and past times. Slot
  length = `AppointmentType.DurationMinutes`.
- **Patients** can book from tomorrow up to the configured maximum days ahead; staff can book the same day.
- **No double booking:** the booking transaction locks the provider row, re-checks the slot, then
  inserts the appointment and its history row. If someone else took the time, the user gets a
  "slot taken" message and nothing is saved.
- **Walk-ins** join the provider's queue now (saved directly as Checked In); refused outside working
  hours, during a break or time block, or when the queue is full for the current period.

## Visit and billing flow

```mermaid
flowchart LR
    A[Checked In] --> B[Provider: Start visit<br/>In Progress]
    B --> C[Provider: visit note<br/>complaint, observations,<br/>diagnoses, prescriptions]
    C --> D[Complete visit<br/>Completed]
    D --> E[Invoice created automatically<br/>at appointment type fee]
    E --> F{Receptionist: Billing}
    F -->|Full payment| G[Paid<br/>change computed]
    F -->|Void with reason| H[Voided<br/>kept for audit,<br/>excluded from totals]
```

- Completing the visit and creating the invoice happen in **one transaction**.
- Only **full payments** are accepted. If the patient hands over more, the change is shown but not stored as credit.
- An invoice with payments cannot be voided; a voided invoice is never deleted.
