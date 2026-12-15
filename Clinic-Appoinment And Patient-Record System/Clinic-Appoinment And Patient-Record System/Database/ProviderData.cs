using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record ProviderDiagnosis(string Description, string Code);

public sealed record ProviderPrescription(string Medication, string Dosage, string Frequency, string Duration, string Instructions);

public sealed record ProviderVisitNote(
    int? VisitId,
    int AppointmentId,
    string ChiefComplaint,
    string Observations,
    string TreatmentPlan,
    bool IsComplete,
    DateTime? CompletedAt,
    IReadOnlyList<ProviderDiagnosis> Diagnoses,
    IReadOnlyList<ProviderPrescription> Prescriptions);

/// <summary>Database access for the provider screens (queue, schedule, visit notes).</summary>
public static class ProviderData
{
    public const int ChiefComplaintMax = 300;
    public const int NotesMax = 2000;

    /// <summary>ProviderId of the signed-in provider, or null.</summary>
    public static int? CurrentProviderId => UserSession.Current is { Role: "Provider", ProviderId: int id } ? id : null;

    public static Task<List<ReceptionData.AppointmentItem>> GetAppointmentsAsync(int providerId, DateTime from, DateTime to) =>
        ReceptionData.GetAppointmentsAsync(from, to, providerId);

    /// <summary>
    /// Whether the provider should see an appointment yet. Online requests appear once the front desk confirms them;
    /// appointments the front desk booked (walk-in patients) appear once the patient is checked in.
    /// </summary>
    public static bool IsVisibleToProvider(ReceptionData.AppointmentItem appointment) => appointment.Status switch
    {
        "Requested" or "Awaiting Patient" => false,
        "Confirmed" => !appointment.BookedByStaff,
        _ => true
    };

    /// <summary>The provider's appointments in [from, to) that have been released to them (see <see cref="IsVisibleToProvider"/>).</summary>
    public static async Task<List<ReceptionData.AppointmentItem>> GetVisibleAppointmentsAsync(int providerId, DateTime from, DateTime to) =>
        (await ReceptionData.GetAppointmentsAsync(from, to, providerId)).Where(IsVisibleToProvider).ToList();

    /// <summary>Appointments that can have a visit note: checked in, in progress or completed, within the last N days.</summary>
    public static async Task<List<ReceptionData.AppointmentItem>> GetNoteableAppointmentsAsync(int providerId, int days = 30)
    {
        var rows = await ReceptionData.GetAppointmentsAsync(DateTime.Today.AddDays(-days), DateTime.Today.AddDays(1), providerId);
        return rows.Where(a => a.Status is "Checked In" or "In Progress" or "Completed")
                   .OrderByDescending(a => a.Start)
                   .ToList();
    }

    /// <summary>Weekly working hours text for one weekday, e.g. "09:00 - 17:00 (break 12:00 - 13:00)".</summary>
    public static async Task<string> GetWorkingHoursTextAsync(int providerId, DateTime day)
    {
        var rows = (await AdminData.GetAvailabilityAsync(providerId)).Where(a => a.Day == day.DayOfWeek).ToList();
        if (rows.Count == 0)
        {
            return "Not working";
        }

        return string.Join("; ", rows.Select(r =>
        {
            string hours = $"{Format(r.Start)} - {Format(r.End)}";
            return r.BreakStart is not null && r.BreakEnd is not null
                ? $"{hours} (break {Format(r.BreakStart)} - {Format(r.BreakEnd)})"
                : hours;
        }));

        static string Format(TimeSpan? time) => time is TimeSpan t ? DateTime.Today.Add(t).ToString("h:mm tt") : "?";
    }

    public static Task<List<AdminTimeBlockRow>> GetTimeBlocksForDayAsync(int providerId, DateTime day) =>
        Db.QueryAsync("""
            SELECT BlockId, StartDateTime, EndDateTime, Reason
            FROM providertimeblock
            WHERE ProviderId = @provider_id AND StartDateTime < @day_end AND EndDateTime > @day_start
            ORDER BY StartDateTime;
            """,
            r => new AdminTimeBlockRow(r.Int("BlockId"), r.Date("StartDateTime"), r.Date("EndDateTime"), r.Str("Reason")),
            ("@provider_id", providerId),
            ("@day_start", day.Date),
            ("@day_end", day.Date.AddDays(1)));

    /// <summary>Moves a checked-in (or confirmed) appointment to "In Progress".</summary>
    public static async Task StartVisitAsync(ReceptionData.AppointmentItem appointment)
    {
        if (appointment.Status is not ("Checked In" or "Confirmed"))
        {
            throw new InvalidOperationException($"Only checked-in patients can be started. This appointment is {appointment.Status.ToLowerInvariant()}.");
        }

        await ReceptionData.ChangeStatusAsync(appointment.Id, "In Progress");
    }

    /// <summary>
    /// Finishes an in-progress visit from the provider's queue: marks the saved visit note complete and the
    /// appointment Completed in one transaction. Throws InvalidOperationException when no visit note exists
    /// or the appointment is no longer in progress.
    /// </summary>
    public static Task FinishVisitAsync(int appointmentId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var complete = Db.Command(connection, """
                UPDATE visitrecord
                SET IsComplete = 1, CompletedAt = COALESCE(CompletedAt, NOW())
                WHERE AppointmentId = @appointment_id;
                """, transaction, ("@appointment_id", appointmentId)))
            {
                if (await complete.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException("Write and save a visit note before finishing the visit.");
            }

            await ReceptionData.ChangeStatusAsync(connection, transaction, appointmentId, "Completed");
            return true;
        });

    public static async Task<ProviderVisitNote?> GetVisitNoteAsync(int appointmentId)
    {
        var visit = await Db.QuerySingleAsync("""
            SELECT VisitId, ChiefComplaint, Observations, TreatmentPlan, IsComplete, CompletedAt
            FROM visitrecord
            WHERE AppointmentId = @appointment_id;
            """,
            r => new
            {
                VisitId = r.Int("VisitId"),
                Complaint = r.Str("ChiefComplaint"),
                Observations = r.Str("Observations"),
                Plan = r.Str("TreatmentPlan"),
                IsComplete = r.Bool("IsComplete"),
                CompletedAt = r.Date("CompletedAt")
            },
            ("@appointment_id", appointmentId));

        if (visit is null)
        {
            return null;
        }

        var diagnoses = await Db.QueryAsync(
            "SELECT Description, DiagnosisCode FROM diagnosis WHERE VisitId = @visit_id ORDER BY DiagnosisId;",
            r => new ProviderDiagnosis(r.Str("Description"), r.Str("DiagnosisCode")),
            ("@visit_id", visit.VisitId));

        var prescriptions = await Db.QueryAsync("""
            SELECT MedicationName, Dosage, Frequency, Duration, Instructions
            FROM prescription WHERE VisitId = @visit_id ORDER BY PrescriptionId;
            """,
            r => new ProviderPrescription(r.Str("MedicationName"), r.Str("Dosage"), r.Str("Frequency"), r.Str("Duration"), r.Str("Instructions")),
            ("@visit_id", visit.VisitId));

        return new ProviderVisitNote(visit.VisitId, appointmentId, visit.Complaint, visit.Observations, visit.Plan,
            visit.IsComplete, visit.CompletedAt, diagnoses, prescriptions);
    }

    /// <summary>
    /// Saves the visit record, its diagnoses and prescriptions in one transaction and returns the VisitId.
    /// With <paramref name="complete"/> the visit is marked complete and the appointment becomes "Completed".
    /// </summary>
    public static async Task<int> SaveVisitNoteAsync(ReceptionData.AppointmentItem appointment, ProviderVisitNote note, bool complete)
    {
        // One row per diagnosis: the same description + code entered twice is saved once.
        var diagnoses = DistinctDiagnoses(note.Diagnoses);

        int visitId = await Db.InTransactionAsync(async (connection, transaction) =>
        {
            // Lock the appointment and re-read it, so the note is only attached to the right patient's
            // appointment and the status change below uses the current status (not a stale copy from the screen).
            string currentStatus;
            await using (var check = Db.Command(connection, """
                SELECT a.PatientId, s.StatusName
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                WHERE a.AppointmentId = @appointment_id
                FOR UPDATE;
                """, transaction, ("@appointment_id", appointment.Id)))
            await using (var reader = await check.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("This appointment no longer exists, so the visit note was not saved.");
                if (reader.Int("PatientId") != appointment.PatientId)
                    throw new InvalidOperationException("This appointment belongs to a different patient. Reload the visit and try again.");
                currentStatus = reader.Str("StatusName");
            }

            if (currentStatus is not ("Confirmed" or "Checked In" or "In Progress" or "Completed"))
                throw new InvalidOperationException($"This appointment is {currentStatus.ToLowerInvariant()}, so a visit note cannot be saved for it.");

            await using (var upsert = Db.Command(connection, """
                INSERT INTO visitrecord (AppointmentId, ChiefComplaint, Observations, TreatmentPlan, IsComplete, CompletedAt)
                VALUES (@appointment_id, @complaint, @observations, @plan, @complete, CASE WHEN @complete = 1 THEN NOW() ELSE NULL END)
                ON DUPLICATE KEY UPDATE
                    ChiefComplaint = @complaint,
                    Observations = @observations,
                    TreatmentPlan = @plan,
                    CompletedAt = CASE WHEN @complete = 1 THEN COALESCE(CompletedAt, NOW()) ELSE CompletedAt END,
                    IsComplete = CASE WHEN @complete = 1 THEN 1 ELSE IsComplete END;
                """, transaction,
                ("@appointment_id", appointment.Id),
                ("@complaint", Limit(note.ChiefComplaint, ChiefComplaintMax)),
                ("@observations", Limit(note.Observations, NotesMax)),
                ("@plan", Limit(note.TreatmentPlan, NotesMax)),
                ("@complete", complete ? 1 : 0)))
            {
                await upsert.ExecuteNonQueryAsync();
            }

            int id;
            await using (var read = Db.Command(connection,
                "SELECT VisitId FROM visitrecord WHERE AppointmentId = @appointment_id;", transaction,
                ("@appointment_id", appointment.Id)))
            {
                id = Convert.ToInt32(await read.ExecuteScalarAsync());
            }

            foreach (var table in new[] { "diagnosis", "prescription" })
            {
                await using var delete = Db.Command(connection, $"DELETE FROM {table} WHERE VisitId = @visit_id;", transaction, ("@visit_id", id));
                await delete.ExecuteNonQueryAsync();
            }

            foreach (var diagnosis in diagnoses)
            {
                await using var insert = Db.Command(connection,
                    "INSERT INTO diagnosis (VisitId, Description, DiagnosisCode) VALUES (@visit_id, @description, @code);", transaction,
                    ("@visit_id", id),
                    ("@description", Limit(diagnosis.Description, 300)),
                    ("@code", Limit(diagnosis.Code, 20)));
                await insert.ExecuteNonQueryAsync();
            }

            foreach (var prescription in note.Prescriptions)
            {
                await using var insert = Db.Command(connection, """
                    INSERT INTO prescription (VisitId, MedicationName, Dosage, Frequency, Duration, Instructions)
                    VALUES (@visit_id, @medication, @dosage, @frequency, @duration, @instructions);
                    """, transaction,
                    ("@visit_id", id),
                    ("@medication", Limit(prescription.Medication, 100)),
                    ("@dosage", Limit(prescription.Dosage, 50)),
                    ("@frequency", Limit(prescription.Frequency, 50)),
                    ("@duration", Limit(prescription.Duration, 50)),
                    ("@instructions", Limit(prescription.Instructions, 300)));
                await insert.ExecuteNonQueryAsync();
            }

            // The appointment status changes in the same transaction, so the visit note and
            // the status are always saved together (or not at all).
            if (complete && currentStatus != "Completed")
            {
                await ReceptionData.ChangeStatusAsync(connection, transaction, appointment.Id, "Completed");
            }
            else if (!complete && currentStatus is "Checked In" or "Confirmed")
            {
                // Writing a note means the consultation has started.
                await ReceptionData.ChangeStatusAsync(connection, transaction, appointment.Id, "In Progress");
            }

            return id;
        });

        return visitId;
    }

    /// <summary>
    /// Drops empty rows and repeated diagnoses (same description and code, ignoring case and spaces),
    /// keeping the order in which they were entered.
    /// </summary>
    public static List<ProviderDiagnosis> DistinctDiagnoses(IEnumerable<ProviderDiagnosis> diagnoses)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<ProviderDiagnosis>();
        foreach (var d in diagnoses)
        {
            string description = (d.Description ?? string.Empty).Trim();
            string code = (d.Code ?? string.Empty).Trim();
            if (description.Length == 0)
                continue;
            if (seen.Add(DiagnosisKey(description, code)))
                result.Add(new ProviderDiagnosis(description, code));
        }
        return result;
    }

    /// <summary>Comparison key for duplicate detection: "description|code", whitespace collapsed.</summary>
    public static string DiagnosisKey(string description, string code) =>
        $"{string.Join(' ', description.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}|{code.Trim()}";

    private static object? Limit(string? value, int max)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }
        return trimmed.Length > max ? trimmed[..max] : trimmed;
    }
}
