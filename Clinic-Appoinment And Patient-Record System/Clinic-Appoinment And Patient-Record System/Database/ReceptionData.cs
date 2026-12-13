using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// All database reads/writes used by the Receptionist screens (ClinicDB, MySQL).
/// </summary>
public static class ReceptionData
{
    // ------------------------------------------------------------------ records

    public sealed record PatientItem(int Id, string Number, string FirstName, string LastName, string Phone, bool IsActive)
    {
        public string FullName => $"{LastName}, {FirstName}";
        public override string ToString() => $"{Number} - {LastName}, {FirstName}";
    }

    public sealed class PatientDetails
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public bool HasLogin { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public bool ConsentGiven { get; set; }
        public DateTime? ConsentDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string Allergies { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public sealed record ProviderItem(int Id, string Name, string Specialty)
    {
        public override string ToString() => string.IsNullOrWhiteSpace(Specialty) ? Name : $"{Name} ({Specialty})";
    }

    public sealed record TypeItem(int Id, string Name, int DurationMinutes, decimal Fee)
    {
        public override string ToString() => $"{Name} ({DurationMinutes} min)";
    }

    public sealed record AppointmentItem(
        int Id,
        int PatientId,
        string PatientNumber,
        string PatientName,
        int ProviderId,
        string ProviderName,
        int TypeId,
        string TypeName,
        int DurationMinutes,
        DateTime Start,
        DateTime End,
        string Reason,
        string Status,
        DateTime? ArrivalTime,
        string CancellationReason);

    public sealed record InvoiceSummary(
        int Id,
        string Number,
        DateTime Date,
        int PatientId,
        string PatientNumber,
        string PatientName,
        int ItemCount,
        string FirstDescription,
        decimal Amount,
        decimal Paid)
    {
        public string Description => ItemCount switch
        {
            0 => "(no items)",
            1 => FirstDescription,
            _ => $"{ItemCount} items"
        };

        public decimal Balance => Math.Max(0m, Amount - Paid);

        public string Status => Balance <= 0m ? "Paid" : Paid > 0m ? "Partially Paid" : "Unpaid";
    }

    public sealed record InvoiceLine(string Description, int Quantity, decimal UnitPrice);

    public sealed record PaymentRow(DateTime? Date, decimal Amount, string Method, string ReceivedBy);

    // ------------------------------------------------------------------ lookups

    public static Task<List<ProviderItem>> GetActiveProvidersAsync() =>
        Db.QueryAsync("""
            SELECT p.ProviderId, COALESCE(ua.FullName, ua.Username) AS FullName, p.Specialty
            FROM provider AS p
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            WHERE p.IsActive = 1 AND ua.IsActive = 1
            ORDER BY FullName;
            """,
            r => new ProviderItem(r.Int("ProviderId"), r.Str("FullName"), r.Str("Specialty")));

    public static Task<List<TypeItem>> GetActiveTypesAsync() =>
        Db.QueryAsync("""
            SELECT AppointmentTypeId, TypeName,
                   COALESCE(DurationMinutes, 30) AS DurationMinutes,
                   COALESCE(Fee, 0) AS Fee
            FROM appointmenttype
            WHERE IsActive = 1
            ORDER BY TypeName;
            """,
            r => new TypeItem(r.Int("AppointmentTypeId"), r.Str("TypeName"), r.Int("DurationMinutes"), r.Dec("Fee")));

    public static async Task<string> GetClinicNameAsync()
    {
        var value = await Db.ScalarAsync("SELECT SettingValue FROM clinicsetting WHERE SettingKey = 'ClinicName';");
        return Convert.ToString(value) is { Length: > 0 } name ? name : "Clinic";
    }

    // ------------------------------------------------------------------ patients

    public static Task<List<PatientItem>> SearchPatientsAsync(string search, bool includeInactive)
    {
        search = search.Trim();
        var like = "%" + search.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
        return Db.QueryAsync("""
            SELECT PatientId, PatientNumber, FirstName, LastName, Phone, IsActive
            FROM patient
            WHERE (@include_inactive = 1 OR COALESCE(IsActive, 1) = 1)
              AND (@search = ''
                   OR PatientNumber LIKE @like
                   OR FirstName LIKE @like
                   OR LastName LIKE @like
                   OR CONCAT(COALESCE(FirstName, ''), ' ', COALESCE(LastName, '')) LIKE @like
                   OR CONCAT(COALESCE(LastName, ''), ', ', COALESCE(FirstName, '')) LIKE @like
                   OR Phone LIKE @like)
            ORDER BY LastName, FirstName, PatientNumber;
            """,
            r => new PatientItem(
                r.Int("PatientId"),
                r.Str("PatientNumber"),
                r.Str("FirstName"),
                r.Str("LastName"),
                r.Str("Phone"),
                (r.NullableInt("IsActive") ?? 1) != 0),
            ("@include_inactive", includeInactive ? 1 : 0),
            ("@search", search),
            ("@like", like));
    }

    public static Task<PatientDetails?> GetPatientAsync(int patientId) =>
        Db.QuerySingleAsync("""
            SELECT p.PatientId, p.PatientNumber, p.UserId, p.FirstName, p.LastName, p.DateOfBirth,
                   p.Phone, p.Email, p.EmergencyContactName, p.EmergencyContactPhone,
                   p.ConsentGiven, p.ConsentDate, p.IsActive,
                   m.Allergies, m.MedicalHistory, m.Notes
            FROM patient AS p
            LEFT JOIN patientmedicalprofile AS m ON m.PatientId = p.PatientId
            WHERE p.PatientId = @patient_id;
            """,
            r => new PatientDetails
            {
                Id = r.Int("PatientId"),
                Number = r.Str("PatientNumber"),
                HasLogin = r.NullableInt("UserId") != null,
                FirstName = r.Str("FirstName"),
                LastName = r.Str("LastName"),
                DateOfBirth = r.Date("DateOfBirth"),
                Phone = r.Str("Phone"),
                Email = r.Str("Email"),
                EmergencyContactName = r.Str("EmergencyContactName"),
                EmergencyContactPhone = r.Str("EmergencyContactPhone"),
                ConsentGiven = r.Bool("ConsentGiven"),
                ConsentDate = r.Date("ConsentDate"),
                IsActive = (r.NullableInt("IsActive") ?? 1) != 0,
                Allergies = r.Str("Allergies"),
                MedicalHistory = r.Str("MedicalHistory"),
                Notes = r.Str("Notes")
            },
            ("@patient_id", patientId));

    /// <summary>Inserts (Id == 0) or updates the patient and its medical profile. Returns the PatientId.</summary>
    /// <summary>
    /// Finds an existing active patient that looks like the same person: same first name, last name and
    /// date of birth, or the same phone number. Returns a short description, or null when none is found.
    /// </summary>
    public static async Task<string?> FindPossibleDuplicatePatientAsync(PatientDetails patient)
    {
        var phone = NullIfEmpty(patient.Phone);
        var match = await Db.QuerySingleAsync("""
            SELECT PatientNumber, FirstName, LastName, DateOfBirth, Phone
            FROM patient
            WHERE IsActive = 1 AND PatientId <> @patient_id
              AND ((FirstName = @first_name AND LastName = @last_name AND DateOfBirth <=> @date_of_birth)
                   OR (@phone IS NOT NULL AND Phone = @phone))
            ORDER BY PatientId
            LIMIT 1;
            """,
            r => $"{r.Str("PatientNumber")} - {r.Str("FirstName")} {r.Str("LastName")}" +
                 (r.Date("DateOfBirth") is DateTime dob ? $", born {dob:MMM d, yyyy}" : string.Empty) +
                 (r.Str("Phone").Length > 0 ? $", phone {r.Str("Phone")}" : string.Empty),
            ("@patient_id", patient.Id),
            ("@first_name", patient.FirstName.Trim()),
            ("@last_name", patient.LastName.Trim()),
            ("@date_of_birth", patient.DateOfBirth?.Date),
            ("@phone", phone));
        return match;
    }

    public static Task<int> SavePatientAsync(PatientDetails patient) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            (string, object?)[] fields =
            {
                ("@first_name", patient.FirstName),
                ("@last_name", patient.LastName),
                ("@date_of_birth", patient.DateOfBirth?.Date),
                ("@phone", patient.Phone),
                ("@email", NullIfEmpty(patient.Email)),
                ("@emergency_contact_name", NullIfEmpty(patient.EmergencyContactName)),
                ("@emergency_contact_phone", NullIfEmpty(patient.EmergencyContactPhone)),
                ("@consent_given", patient.ConsentGiven ? 1 : 0),
                ("@is_active", patient.IsActive ? 1 : 0)
            };

            int patientId;
            if (patient.Id == 0)
            {
                var prefix = $"P-{DateTime.Today.Year}-";
                int next;
                await using (var numberCommand = Db.Command(connection, """
                    SELECT COALESCE(MAX(CAST(SUBSTRING(PatientNumber, @start_pos) AS UNSIGNED)), 0)
                    FROM patient
                    WHERE PatientNumber LIKE @prefix_like
                    FOR UPDATE;
                    """, transaction, ("@start_pos", prefix.Length + 1), ("@prefix_like", prefix + "%")))
                {
                    next = Convert.ToInt32(await numberCommand.ExecuteScalarAsync() ?? 0) + 1;
                }
                patient.Number = $"{prefix}{next:0000}";

                await using (var insert = Db.Command(connection, """
                    INSERT INTO patient
                        (PatientNumber, UserId, FirstName, LastName, DateOfBirth, Phone, Email,
                         EmergencyContactName, EmergencyContactPhone, ConsentGiven, ConsentDate, IsActive)
                    VALUES
                        (@patient_number, NULL, @first_name, @last_name, @date_of_birth, @phone, @email,
                         @emergency_contact_name, @emergency_contact_phone, @consent_given,
                         CASE WHEN @consent_given = 1 THEN CURDATE() ELSE NULL END, @is_active);
                    """, transaction, fields.Append(("@patient_number", patient.Number)).ToArray()))
                {
                    await insert.ExecuteNonQueryAsync();
                    patientId = checked((int)insert.LastInsertedId);
                }
            }
            else
            {
                patientId = patient.Id;
                await using var update = Db.Command(connection, """
                    UPDATE patient
                    SET FirstName = @first_name,
                        LastName = @last_name,
                        DateOfBirth = @date_of_birth,
                        Phone = @phone,
                        Email = @email,
                        EmergencyContactName = @emergency_contact_name,
                        EmergencyContactPhone = @emergency_contact_phone,
                        ConsentDate = CASE WHEN @consent_given = 1 THEN COALESCE(ConsentDate, CURDATE()) ELSE NULL END,
                        ConsentGiven = @consent_given,
                        IsActive = @is_active
                    WHERE PatientId = @patient_id;
                    """, transaction, fields.Append(("@patient_id", patientId)).ToArray());
                if (await update.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException("The patient record no longer exists.");

                // Keep the linked portal login's name and contact email in step with the patient record.
                await using var syncLogin = Db.Command(connection, """
                    UPDATE useraccount AS ua
                    INNER JOIN patient AS p ON p.UserId = ua.UserId
                    SET ua.FirstName = @first_name,
                        ua.LastName = @last_name,
                        ua.Email = COALESCE(@email, ua.Email)
                    WHERE p.PatientId = @patient_id;
                    """, transaction,
                    ("@first_name", patient.FirstName),
                    ("@last_name", patient.LastName),
                    ("@email", NullIfEmpty(patient.Email)),
                    ("@patient_id", patientId));
                await syncLogin.ExecuteNonQueryAsync();
            }

            await using (var profile = Db.Command(connection, """
                INSERT INTO patientmedicalprofile (PatientId, Allergies, MedicalHistory, Notes)
                VALUES (@patient_id, @allergies, @medical_history, @notes)
                ON DUPLICATE KEY UPDATE
                    Allergies = @allergies,
                    MedicalHistory = @medical_history,
                    Notes = @notes;
                """, transaction,
                ("@patient_id", patientId),
                ("@allergies", NullIfEmpty(patient.Allergies)),
                ("@medical_history", NullIfEmpty(patient.MedicalHistory)),
                ("@notes", NullIfEmpty(patient.Notes))))
            {
                await profile.ExecuteNonQueryAsync();
            }

            return patientId;
        });

    public static Task<int> DeactivatePatientAsync(int patientId) =>
        Db.ExecuteAsync("UPDATE patient SET IsActive = 0 WHERE PatientId = @patient_id;", ("@patient_id", patientId));

    // ------------------------------------------------------------------ appointments

    public static Task<List<AppointmentItem>> GetAppointmentsAsync(DateTime? from = null, DateTime? to = null, int? providerId = null, int? patientId = null) =>
        Db.QueryAsync("""
            SELECT a.AppointmentId, a.PatientId, p.PatientNumber,
                   CONCAT(COALESCE(p.LastName, ''), ', ', COALESCE(p.FirstName, '')) AS PatientName,
                   a.ProviderId, COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   a.AppointmentTypeId, t.TypeName, COALESCE(t.DurationMinutes, 30) AS DurationMinutes,
                   a.StartDateTime, a.EndDateTime, a.ReasonForVisit, a.CancellationReason,
                   s.StatusName, a.ArrivalTime
            FROM appointment AS a
            INNER JOIN patient AS p ON p.PatientId = a.PatientId
            INNER JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            INNER JOIN useraccount AS ua ON ua.UserId = pr.UserId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            WHERE (@from_date IS NULL OR a.StartDateTime >= @from_date)
              AND (@to_date IS NULL OR a.StartDateTime < @to_date)
              AND (@provider_id IS NULL OR a.ProviderId = @provider_id)
              AND (@patient_id IS NULL OR a.PatientId = @patient_id)
            ORDER BY a.StartDateTime, a.AppointmentId;
            """,
            r =>
            {
                var start = r.Date("StartDateTime") ?? DateTime.MinValue;
                var duration = r.Int("DurationMinutes");
                return new AppointmentItem(
                    r.Int("AppointmentId"),
                    r.Int("PatientId"),
                    r.Str("PatientNumber"),
                    r.Str("PatientName"),
                    r.Int("ProviderId"),
                    r.Str("ProviderName"),
                    r.Int("AppointmentTypeId"),
                    r.Str("TypeName"),
                    duration,
                    start,
                    r.Date("EndDateTime") ?? start.AddMinutes(duration),
                    r.Str("ReasonForVisit"),
                    r.Str("StatusName"),
                    r.Date("ArrivalTime"),
                    r.Str("CancellationReason"));
            },
            ("@from_date", from),
            ("@to_date", to),
            ("@provider_id", providerId),
            ("@patient_id", patientId));

    public static async Task<int> CountRequestedFromAsync(DateTime from) =>
        Convert.ToInt32(await Db.ScalarAsync("""
            SELECT COUNT(*)
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            WHERE s.StatusName = 'Requested' AND a.StartDateTime >= @from_date;
            """, ("@from_date", from)) ?? 0);

    /// <summary>Statuses that end an appointment; nothing can change them afterwards.</summary>
    private static readonly HashSet<string> FinalStatuses = new(StringComparer.OrdinalIgnoreCase) { "Completed", "Cancelled", "No Show" };

    /// <summary>
    /// Changes the appointment status (Check In also stamps ArrivalTime = NOW(); Cancelled stores the reason)
    /// and writes an appointmenthistory row when a database user is signed in.
    /// </summary>
    public static Task ChangeStatusAsync(int appointmentId, string newStatus, string? cancellationReason = null) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await ChangeStatusAsync(connection, transaction, appointmentId, newStatus, cancellationReason);
            return true;
        });

    /// <summary>
    /// Same as <see cref="ChangeStatusAsync(int, string, string?)"/> but inside the caller's transaction.
    /// The current status is read with a row lock, so a repeated click (or another user acting at the same time)
    /// cannot apply the same change twice or reopen a completed, cancelled or no-show appointment.
    /// </summary>
    public static async Task ChangeStatusAsync(MySqlConnection connection, MySqlTransaction transaction, int appointmentId, string newStatus, string? cancellationReason = null)
    {
        string oldStatus;
        await using (var read = Db.Command(connection, """
            SELECT s.StatusName
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            WHERE a.AppointmentId = @appointment_id
            FOR UPDATE;
            """, transaction, ("@appointment_id", appointmentId)))
        {
            oldStatus = Convert.ToString(await read.ExecuteScalarAsync()) is { Length: > 0 } value
                ? value
                : throw new InvalidOperationException("The appointment no longer exists.");
        }

        if (string.Equals(oldStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"This appointment is already {oldStatus.ToLowerInvariant()}. The list has been refreshed.");
        if (FinalStatuses.Contains(oldStatus))
            throw new InvalidOperationException($"This appointment is already {oldStatus.ToLowerInvariant()} and can no longer be changed.");

        await using (var update = Db.Command(connection, """
            UPDATE appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusName = @status
            SET a.StatusId = s.StatusId,
                a.ArrivalTime = CASE WHEN @set_arrival = 1 THEN NOW() ELSE a.ArrivalTime END,
                a.CancellationReason = CASE WHEN @set_reason = 1 THEN @cancellation_reason ELSE a.CancellationReason END
            WHERE a.AppointmentId = @appointment_id;
            """, transaction,
            ("@status", newStatus),
            ("@set_arrival", newStatus == "Checked In" ? 1 : 0),
            ("@set_reason", newStatus == "Cancelled" ? 1 : 0),
            ("@cancellation_reason", Truncate(NullIfEmpty(cancellationReason?.Trim() ?? string.Empty), 300)),
            ("@appointment_id", appointmentId)))
        {
            if (await update.ExecuteNonQueryAsync() == 0)
                throw new InvalidOperationException($"The status '{newStatus}' is missing from ClinicDB.");
        }

        var newValue = newStatus == "Cancelled" && !string.IsNullOrWhiteSpace(cancellationReason)
            ? $"Cancelled: {cancellationReason.Trim()}"
            : newStatus;
        await InsertHistoryAsync(connection, transaction, appointmentId, "Status Change", oldStatus, newValue);
    }

    /// <summary>
    /// Moves an appointment to a new start time (EndDateTime recomputed from the type duration).
    /// A rescheduled appointment always goes back to "Requested" so it must be confirmed again.
    /// </summary>
    public static Task RescheduleAsync(int appointmentId, DateTime newStart) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            DateTime? oldStart;
            string oldStatus;
            await using (var read = Db.Command(connection, """
                SELECT a.StartDateTime, s.StatusName
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                WHERE a.AppointmentId = @appointment_id
                FOR UPDATE;
                """, transaction, ("@appointment_id", appointmentId)))
            await using (var reader = await read.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("The appointment no longer exists.");
                oldStart = reader.Date("StartDateTime");
                oldStatus = reader.Str("StatusName");
            }

            await using (var update = Db.Command(connection, """
                UPDATE appointment AS a
                INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
                INNER JOIN appointmentstatus AS s ON s.StatusName = 'Requested'
                SET a.StartDateTime = @start_date_time,
                    a.EndDateTime = DATE_ADD(@start_date_time, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE),
                    a.StatusId = s.StatusId,
                    a.ArrivalTime = NULL
                WHERE a.AppointmentId = @appointment_id;
                """, transaction, ("@start_date_time", newStart), ("@appointment_id", appointmentId)))
            {
                if (await update.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException("The appointment could not be moved.");
            }

            await InsertHistoryAsync(connection, transaction, appointmentId, "Rescheduled",
                $"{oldStart:yyyy-MM-dd HH:mm} ({oldStatus})",
                $"{newStart:yyyy-MM-dd HH:mm} (Requested)");
            return true;
        });

    /// <summary>
    /// Books a "Requested" appointment and its history row in one transaction.
    /// The provider row is locked first, so two people booking the same provider are handled one at a time;
    /// the time is then re-checked against working hours, time blocks and the provider's and patient's
    /// other active appointments. Throws <see cref="SlotTakenException"/> when the time is no longer free.
    /// </summary>
    public static Task<int> BookAppointmentAsync(NewAppointment appointment, int durationMinutes) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var lockProvider = Db.Command(connection,
                "SELECT ProviderId FROM provider WHERE ProviderId = @provider_id AND IsActive = 1 FOR UPDATE;", transaction,
                ("@provider_id", appointment.ProviderId)))
            {
                if (await lockProvider.ExecuteScalarAsync() is null)
                    throw new InvalidOperationException("The selected provider is no longer available.");
            }

            if (!await IsSlotFreeAsync(appointment.ProviderId, appointment.StartDateTime, durationMinutes))
                throw new SlotTakenException("Sorry, that time was just taken. Please pick another time.");

            var end = appointment.StartDateTime.AddMinutes(durationMinutes > 0 ? durationMinutes : 15);
            await using (var patientBusy = Db.Command(connection, """
                SELECT COUNT(*)
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                WHERE a.PatientId = @patient_id
                  AND s.StatusName NOT IN ('Cancelled', 'No Show')
                  AND a.StartDateTime < @end_date_time AND a.EndDateTime > @start_date_time;
                """, transaction,
                ("@patient_id", appointment.PatientId),
                ("@start_date_time", appointment.StartDateTime),
                ("@end_date_time", end)))
            {
                if (Convert.ToInt32(await patientBusy.ExecuteScalarAsync()) > 0)
                    throw new SlotTakenException("This patient already has an appointment that overlaps that time.");
            }

            long id;
            await using (var insert = Db.Command(connection, """
                INSERT INTO appointment
                    (PatientId, ProviderId, AppointmentTypeId, StatusId, BookedByUserId,
                     StartDateTime, EndDateTime, ReasonForVisit, CreatedAt)
                SELECT @patient_id, @provider_id, t.AppointmentTypeId, s.StatusId, @booked_by_user_id,
                       @start_date_time, DATE_ADD(@start_date_time, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE),
                       @reason, NOW()
                FROM appointmenttype AS t
                CROSS JOIN appointmentstatus AS s
                WHERE t.AppointmentTypeId = @appointment_type_id
                  AND t.IsActive = 1
                  AND s.StatusName = 'Requested';
                """, transaction,
                ("@patient_id", appointment.PatientId),
                ("@provider_id", appointment.ProviderId),
                ("@appointment_type_id", appointment.AppointmentTypeId),
                ("@booked_by_user_id", appointment.BookedByUserId),
                ("@start_date_time", appointment.StartDateTime),
                ("@reason", Truncate(NullIfEmpty(appointment.Reason?.Trim() ?? string.Empty), 300))))
            {
                await insert.ExecuteNonQueryAsync();
                id = insert.LastInsertedId;
            }

            if (id <= 0)
                throw new InvalidOperationException("The appointment type or Requested status is missing or inactive.");

            var appointmentId = checked((int)id);
            await InsertHistoryAsync(connection, transaction, appointmentId, "Booked", null, $"Requested for {appointment.StartDateTime:yyyy-MM-dd HH:mm}");
            return appointmentId;
        });

    /// <summary>The requested appointment time is no longer free.</summary>
    public sealed class SlotTakenException(string message) : Exception(message);

    private static async Task InsertHistoryAsync(MySqlConnection connection, MySqlTransaction transaction, int appointmentId, string changeType, string? oldValue, string? newValue)
    {
        if (UserSession.CurrentUserId is not int userId)
            return;

        await using var insert = Db.Command(connection, """
            INSERT INTO appointmenthistory (AppointmentId, ChangedByUserId, ChangeType, OldValue, NewValue, ChangedAt)
            VALUES (@appointment_id, @changed_by_user_id, @change_type, @old_value, @new_value, NOW());
            """, transaction,
            ("@appointment_id", appointmentId),
            ("@changed_by_user_id", userId),
            ("@change_type", Truncate(changeType, 30)),
            ("@old_value", Truncate(oldValue, 200)),
            ("@new_value", Truncate(newValue, 200)));
        await insert.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Free start times for a provider on a date: weekly hours from provideravailability
    /// (DayOfWeek = .NET DayOfWeek, 0 = Sunday), stepping by the appointment duration,
    /// skipping the break, provider time blocks, active appointments and past times.
    /// </summary>
    public static async Task<List<DateTime>> GetFreeSlotsAsync(int providerId, DateTime date, int durationMinutes, int excludeAppointmentId = 0)
    {
        var day = date.Date;
        var duration = durationMinutes > 0 ? durationMinutes : 15;
        var (windows, busy) = await LoadProviderDayAsync(providerId, day, excludeAppointmentId);

        var now = DateTime.Now;
        var slots = new SortedSet<DateTime>();
        foreach (var window in windows)
        {
            var slotStart = window.Start;
            while (slotStart.AddMinutes(duration) <= window.End)
            {
                var slotEnd = slotStart.AddMinutes(duration);
                if (window.HasBreak && slotStart < window.BreakEnd && slotEnd > window.BreakStart)
                {
                    slotStart = window.BreakEnd > slotStart ? window.BreakEnd : slotEnd;
                    continue;
                }

                if (slotStart > now && !busy.Any(b => slotStart < b.End && slotEnd > b.Start))
                    slots.Add(slotStart);

                slotStart = slotEnd;
            }
        }

        return slots.ToList();
    }

    /// <summary>
    /// True when [start, start + duration) is in the future, inside the provider's working hours for that weekday,
    /// outside the break, and does not overlap a time block or another active appointment.
    /// </summary>
    public static async Task<bool> IsSlotFreeAsync(int providerId, DateTime start, int durationMinutes, int excludeAppointmentId = 0)
    {
        if (start <= DateTime.Now)
            return false;

        var end = start.AddMinutes(durationMinutes > 0 ? durationMinutes : 15);
        var (windows, busy) = await LoadProviderDayAsync(providerId, start.Date, excludeAppointmentId);
        var insideHours = windows.Any(w =>
            start >= w.Start && end <= w.End &&
            !(w.HasBreak && start < w.BreakEnd && end > w.BreakStart));
        return insideHours && !busy.Any(b => start < b.End && end > b.Start);
    }

    private sealed record WorkWindow(DateTime Start, DateTime End, bool HasBreak, DateTime BreakStart, DateTime BreakEnd);

    private static async Task<(List<WorkWindow> Windows, List<(DateTime Start, DateTime End)> Busy)> LoadProviderDayAsync(int providerId, DateTime day, int excludeAppointmentId)
    {
        var dayEnd = day.AddDays(1);

        var availability = await Db.QueryAsync("""
            SELECT StartTime, EndTime, BreakStart, BreakEnd
            FROM provideravailability
            WHERE ProviderId = @provider_id AND DayOfWeek = @day_of_week
            ORDER BY StartTime;
            """,
            r => (Start: r.Time("StartTime"), End: r.Time("EndTime"), BreakStart: r.Time("BreakStart"), BreakEnd: r.Time("BreakEnd")),
            ("@provider_id", providerId),
            ("@day_of_week", (int)day.DayOfWeek));

        var windows = new List<WorkWindow>();
        foreach (var row in availability)
        {
            if (row.Start is not TimeSpan startTime || row.End is not TimeSpan endTime || endTime <= startTime)
                continue;

            var hasBreak = row.BreakStart.HasValue && row.BreakEnd.HasValue && row.BreakEnd.Value > row.BreakStart.Value;
            windows.Add(new WorkWindow(
                day + startTime,
                day + endTime,
                hasBreak,
                hasBreak ? day + row.BreakStart!.Value : DateTime.MinValue,
                hasBreak ? day + row.BreakEnd!.Value : DateTime.MinValue));
        }

        if (windows.Count == 0)
            return (windows, new List<(DateTime Start, DateTime End)>());

        var busy = await Db.QueryAsync("""
            SELECT StartDateTime, EndDateTime
            FROM providertimeblock
            WHERE ProviderId = @provider_id
              AND StartDateTime < @day_end
              AND EndDateTime > @day_start;
            """,
            r => (Start: r.Date("StartDateTime") ?? DateTime.MinValue, End: r.Date("EndDateTime") ?? DateTime.MinValue),
            ("@provider_id", providerId),
            ("@day_start", day),
            ("@day_end", dayEnd));

        busy.AddRange(await Db.QueryAsync("""
            SELECT a.StartDateTime,
                   COALESCE(a.EndDateTime, DATE_ADD(a.StartDateTime, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE)) AS EndDateTime
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            WHERE a.ProviderId = @provider_id
              AND a.AppointmentId <> @exclude_id
              AND s.StatusName NOT IN ('Cancelled', 'No Show')
              AND a.StartDateTime < @day_end
              AND COALESCE(a.EndDateTime, DATE_ADD(a.StartDateTime, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE)) > @day_start;
            """,
            r => (Start: r.Date("StartDateTime") ?? DateTime.MinValue, End: r.Date("EndDateTime") ?? DateTime.MinValue),
            ("@provider_id", providerId),
            ("@exclude_id", excludeAppointmentId),
            ("@day_start", day),
            ("@day_end", dayEnd)));

        return (windows, busy);
    }

    // ------------------------------------------------------------------ billing

    public static Task<List<InvoiceSummary>> GetInvoicesAsync() =>
        Db.QueryAsync("""
            SELECT i.InvoiceId, i.InvoiceNumber, i.InvoiceDate, i.PatientId, p.PatientNumber,
                   CONCAT(COALESCE(p.LastName, ''), ', ', COALESCE(p.FirstName, '')) AS PatientName,
                   (SELECT COUNT(*) FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS ItemCount,
                   (SELECT ii.Description FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId
                    ORDER BY ii.InvoiceItemId LIMIT 1) AS FirstDescription,
                   (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                    FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Amount,
                   (SELECT COALESCE(SUM(py.Amount), 0) FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Paid
            FROM invoice AS i
            INNER JOIN patient AS p ON p.PatientId = i.PatientId
            ORDER BY i.InvoiceDate DESC, i.InvoiceId DESC;
            """,
            r => new InvoiceSummary(
                r.Int("InvoiceId"),
                r.Str("InvoiceNumber"),
                r.Date("InvoiceDate") ?? DateTime.MinValue,
                r.Int("PatientId"),
                r.Str("PatientNumber"),
                r.Str("PatientName"),
                r.Int("ItemCount"),
                r.Str("FirstDescription"),
                r.Dec("Amount"),
                r.Dec("Paid")));

    /// <summary>
    /// Creates an invoice with one item (Quantity 1). Links the patient's most recent completed appointment
    /// that has no invoice yet (preferring one of the charged appointment type). Returns the new InvoiceId.
    /// </summary>
    public static Task<int> CreateInvoiceAsync(int patientId, int? appointmentTypeId, string description, decimal amount, int createdByUserId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            int next;
            await using (var numberCommand = Db.Command(connection, """
                SELECT COALESCE(MAX(CAST(SUBSTRING(InvoiceNumber, 5) AS UNSIGNED)), 0)
                FROM invoice
                WHERE InvoiceNumber LIKE 'INV-%'
                FOR UPDATE;
                """, transaction))
            {
                next = Convert.ToInt32(await numberCommand.ExecuteScalarAsync() ?? 0) + 1;
            }

            object? appointmentId;
            await using (var appointmentCommand = Db.Command(connection, """
                SELECT a.AppointmentId
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                WHERE a.PatientId = @patient_id
                  AND s.StatusName = 'Completed'
                  AND NOT EXISTS (SELECT 1 FROM invoice AS i WHERE i.AppointmentId = a.AppointmentId)
                ORDER BY (a.AppointmentTypeId = @appointment_type_id) DESC, a.StartDateTime DESC
                LIMIT 1;
                """, transaction, ("@patient_id", patientId), ("@appointment_type_id", appointmentTypeId ?? 0)))
            {
                appointmentId = await appointmentCommand.ExecuteScalarAsync();
                if (appointmentId is DBNull) appointmentId = null;
            }

            int invoiceId;
            await using (var insert = Db.Command(connection, """
                INSERT INTO invoice (InvoiceNumber, PatientId, AppointmentId, CreatedByUserId, InvoiceDate)
                VALUES (@invoice_number, @patient_id, @appointment_id, @created_by_user_id, NOW());
                """, transaction,
                ("@invoice_number", $"INV-{next:0000}"),
                ("@patient_id", patientId),
                ("@appointment_id", appointmentId),
                ("@created_by_user_id", createdByUserId)))
            {
                await insert.ExecuteNonQueryAsync();
                invoiceId = checked((int)insert.LastInsertedId);
            }

            await using (var item = Db.Command(connection, """
                INSERT INTO invoiceitem (InvoiceId, Description, Quantity, UnitPrice)
                VALUES (@invoice_id, @description, 1, @unit_price);
                """, transaction,
                ("@invoice_id", invoiceId),
                ("@description", Truncate(description, 200)),
                ("@unit_price", amount)))
            {
                await item.ExecuteNonQueryAsync();
            }

            return invoiceId;
        });

    /// <summary>Records a payment after re-checking the balance inside the transaction.</summary>
    public static Task RecordPaymentAsync(int invoiceId, decimal amount, string method, int receivedByUserId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            decimal balance;
            await using (var check = Db.Command(connection, """
                SELECT (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                        FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId)
                     - (SELECT COALESCE(SUM(py.Amount), 0)
                        FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Balance
                FROM invoice AS i
                WHERE i.InvoiceId = @invoice_id
                FOR UPDATE;
                """, transaction, ("@invoice_id", invoiceId)))
            {
                var value = await check.ExecuteScalarAsync();
                if (value is null or DBNull)
                    throw new InvalidOperationException("The invoice no longer exists.");
                balance = Convert.ToDecimal(value);
            }

            if (amount > balance)
                throw new InvalidOperationException($"The payment is more than the remaining balance (₱{Math.Max(0m, balance):N2}).");

            await using var insert = Db.Command(connection, """
                INSERT INTO payment (InvoiceId, ReceivedByUserId, PaymentDate, Amount, Method)
                VALUES (@invoice_id, @received_by_user_id, NOW(), @amount, @method);
                """, transaction,
                ("@invoice_id", invoiceId),
                ("@received_by_user_id", receivedByUserId),
                ("@amount", amount),
                ("@method", Truncate(method, 20)));
            await insert.ExecuteNonQueryAsync();
            return true;
        });

    public static Task<List<InvoiceLine>> GetInvoiceLinesAsync(int invoiceId) =>
        Db.QueryAsync("""
            SELECT Description, COALESCE(Quantity, 1) AS Quantity, COALESCE(UnitPrice, 0) AS UnitPrice
            FROM invoiceitem
            WHERE InvoiceId = @invoice_id
            ORDER BY InvoiceItemId;
            """,
            r => new InvoiceLine(r.Str("Description"), r.Int("Quantity"), r.Dec("UnitPrice")),
            ("@invoice_id", invoiceId));

    public static Task<List<PaymentRow>> GetPaymentsAsync(int invoiceId) =>
        Db.QueryAsync("""
            SELECT py.PaymentDate, py.Amount, py.Method,
                   COALESCE(ua.FullName, ua.Username, '') AS ReceivedBy
            FROM payment AS py
            LEFT JOIN useraccount AS ua ON ua.UserId = py.ReceivedByUserId
            WHERE py.InvoiceId = @invoice_id
            ORDER BY py.PaymentDate, py.PaymentId;
            """,
            r => new PaymentRow(r.Date("PaymentDate"), r.Dec("Amount"), r.Str("Method"), r.Str("ReceivedBy")),
            ("@invoice_id", invoiceId));

    // ------------------------------------------------------------------ helpers

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Truncate(string? value, int length) =>
        value == null || value.Length <= length ? value : value[..length];
}

/// <summary>Small UI helpers shared by the Receptionist screens.</summary>
public static class ReceptionUi
{
    public static void ShowDbError(string message, Exception ex) =>
        MessageBox.Show($"{message}\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Shows the signed-in user's name/role on the sidebar labels (keeps designer text when nobody is signed in).</summary>
    public static void ApplyUser(params Label?[] labels)
    {
        if (UserSession.Current is not { } user)
            return;

        foreach (var label in labels)
        {
            if (label != null)
                label.Text = $"{user.DisplayName}\n{user.Role}";
        }
    }

    /// <summary>Confirms, signs out and closes this page and the receptionist dashboard (back to the login screen).</summary>
    public static void LogOut(Form current) =>
        LogoutHelper.ConfirmLogOut<Clinic_Appoinment_And_Patient_Record_System.Receptionist.receptionistDashboard>(current);

    /// <summary>Tiny text-input dialog. Returns null when the user cancels.</summary>
    public static string? Prompt(IWin32Window owner, string title, string prompt)
    {
        using var form = new Form
        {
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false,
            ShowInTaskbar = false,
            ClientSize = new System.Drawing.Size(420, 150),
            Font = new System.Drawing.Font("Segoe UI", 9.5F)
        };
        var label = new Label { Text = prompt, Left = 12, Top = 12, Width = 396, Height = 40 };
        var textBox = new TextBox { Left = 12, Top = 56, Width = 396, MaxLength = 300 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 232, Top = 104, Width = 84, Height = 32 };
        var cancel = new Button { Text = "Back", DialogResult = DialogResult.Cancel, Left = 324, Top = 104, Width = 84, Height = 32 };
        form.Controls.AddRange(new Control[] { label, textBox, ok, cancel });
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return form.ShowDialog(owner) == DialogResult.OK ? textBox.Text.Trim() : null;
    }
}
