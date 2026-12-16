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

        /// <summary>Set by <see cref="SavePatientAsync"/>: what happened to the patient's portal login.</summary>
        public PortalAccessResult PortalAccess { get; set; }
    }

    /// <summary>Outcome of giving a patient access to the patient portal when the receptionist saves them.</summary>
    public enum PortalAccessResult
    {
        /// <summary>No email on the record, so no login (one is created once an email is added).</summary>
        NoEmail,
        /// <summary>A login was created: the patient signs in with their email and must create a password.</summary>
        Created,
        /// <summary>The patient already had a login (its email follows the record).</summary>
        AlreadyLinked,
        /// <summary>The email belongs to another account, so no login was created or changed.</summary>
        EmailInUse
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
        string CancellationReason,
        bool BookedByStaff = false, // booked by a receptionist/admin (walk-in), not by the patient online
        string ClinicMessage = "",  // front desk's note to the patient with a proposed new time
        bool PatientHasPortal = false); // the patient can sign in and reply online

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
        decimal Paid,
        DateTime? VoidedAt = null,
        string VoidReason = "",
        string VoidedBy = "")
    {
        public bool IsVoided => VoidedAt is not null;

        public string Description => ItemCount switch
        {
            0 => "(no items)",
            1 => FirstDescription,
            _ => $"{FirstDescription} +{ItemCount - 1} more"
        };

        /// <summary>Amount still owed. A voided invoice owes nothing.</summary>
        public decimal Balance => IsVoided ? 0m : Math.Max(0m, Amount - Paid);

        /// <summary>Bills are paid in full in one payment, so an invoice is only ever Unpaid, Paid or Voided.</summary>
        public string Status => IsVoided ? "Voided" : Balance <= 0m ? "Paid" : "Unpaid";
    }

    public sealed record InvoiceLine(string Description, int Quantity, decimal UnitPrice)
    {
        public decimal Total => Quantity * UnitPrice;
    }

    public const int MaxInvoiceLines = 20;
    public const int InvoiceDescriptionMax = 200;
    public const int VoidReasonMax = 200;

    public sealed record PaymentRow(DateTime? Date, decimal Amount, string Method, string ReceivedBy, int PaymentId = 0)
    {
        public string Reference => PaymentReference(PaymentId);
    }

    /// <summary>Official receipt / reference number of a payment, e.g. "OR-000042" (derived from PaymentId).</summary>
    public static string PaymentReference(int paymentId) => paymentId > 0 ? $"OR-{paymentId:D6}" : "-";

    /// <summary>
    /// Outcome of a payment: the bill before and after it, and the change to hand back when the patient gave
    /// more than the balance (<see cref="AmountTendered"/> - <see cref="AmountPaid"/>; never stored as credit).
    /// </summary>
    public sealed record PaymentResult(
        int PaymentId,
        string InvoiceNumber,
        DateTime PaymentDate,
        string Method,
        decimal OriginalTotal,
        decimal PreviousBalance,
        decimal AmountPaid,
        decimal AmountTendered,
        decimal NewBalance)
    {
        public decimal Change => Math.Max(0m, AmountTendered - AmountPaid);
        public string Reference => PaymentReference(PaymentId);
    }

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

    /// <param name="newestFirst">
    /// True for the Patients list (latest added on top); false (default) for patient pickers, which stay alphabetical.
    /// </param>
    public static Task<List<PatientItem>> SearchPatientsAsync(string search, bool includeInactive, bool newestFirst = false)
    {
        search = search.Trim();
        var like = "%" + search.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
        string orderBy = newestFirst ? "PatientId DESC" : "LastName, FirstName, PatientNumber";
        return Db.QueryAsync($"""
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
            ORDER BY {orderBy};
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
        Db.InTransactionWithRetryAsync(async (connection, transaction) =>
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
                patient.Number = await PatientNumbers.NextAsync(connection, transaction);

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

                // Keep the linked portal login's name and phone in step with the patient record
                // (its email is handled by EnsurePortalLoginAsync below).
                await using var syncLogin = Db.Command(connection, """
                    UPDATE useraccount AS ua
                    INNER JOIN patient AS p ON p.UserId = ua.UserId
                    SET ua.FirstName = @first_name,
                        ua.LastName = @last_name,
                        ua.Phone = @phone
                    WHERE p.PatientId = @patient_id;
                    """, transaction,
                    ("@first_name", patient.FirstName),
                    ("@last_name", patient.LastName),
                    ("@phone", patient.Phone),
                    ("@patient_id", patientId));
                await syncLogin.ExecuteNonQueryAsync();
            }

            patient.PortalAccess = await EnsurePortalLoginAsync(connection, transaction, patientId, patient);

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

    /// <summary>
    /// Gives the patient access to the patient portal through their email. A patient without a login gets one
    /// with no password (Username = email): on the login screen they enter the email and are made to create a
    /// password (Form1 / PatientService.NeedsPassword). A patient who already has a login keeps it, and its email
    /// follows the record. An email that belongs to another account is never taken over.
    /// </summary>
    private static async Task<PortalAccessResult> EnsurePortalLoginAsync(
        MySqlConnection connection, MySqlTransaction transaction, int patientId, PatientDetails patient)
    {
        var email = patient.Email.Trim();

        int? userId = null;
        string currentEmail = string.Empty;
        await using (var link = Db.Command(connection, """
            SELECT p.UserId, ua.Email
            FROM patient AS p
            LEFT JOIN useraccount AS ua ON ua.UserId = p.UserId
            WHERE p.PatientId = @patient_id
            FOR UPDATE;
            """, transaction, ("@patient_id", patientId)))
        await using (var reader = await link.ExecuteReaderAsync())
        {
            if (await reader.ReadAsync())
            {
                userId = reader.NullableInt("UserId");
                currentEmail = reader.Str("Email");
            }
        }

        if (email.Length == 0)
        {
            return userId is null ? PortalAccessResult.NoEmail : PortalAccessResult.AlreadyLinked;
        }

        if (userId is not null && string.Equals(email, currentEmail, StringComparison.OrdinalIgnoreCase))
        {
            return PortalAccessResult.AlreadyLinked;
        }

        await using (var inUse = Db.Command(connection,
            "SELECT COUNT(*) FROM useraccount WHERE (Email = @email OR Username = @email) AND UserId <> @except_user_id;",
            transaction, ("@email", email), ("@except_user_id", userId ?? 0)))
        {
            if (Convert.ToInt32(await inUse.ExecuteScalarAsync()) > 0)
            {
                return PortalAccessResult.EmailInUse;
            }
        }

        // The username column holds at most 50 characters; a longer email still signs in through the Email column.
        var username = email.Length <= 50 ? email : patient.Number;

        if (userId is int existingUserId)
        {
            // The email changed: the login follows it, and a username that was the old email becomes the new one.
            await using var update = Db.Command(connection, """
                UPDATE useraccount
                SET Email = @email,
                    Username = CASE WHEN Username = @old_email THEN @username ELSE Username END
                WHERE UserId = @user_id;
                """, transaction, ("@email", email), ("@old_email", currentEmail), ("@username", username), ("@user_id", existingUserId));
            try
            {
                await update.ExecuteNonQueryAsync();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return PortalAccessResult.EmailInUse; // taken by another login saved at the same moment
            }

            return PortalAccessResult.AlreadyLinked;
        }

        int newUserId;
        await using (var insert = Db.Command(connection, """
            INSERT INTO useraccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
            SELECT RoleId, @username, '', @first_name, @last_name, @email, @phone, 1, NOW()
            FROM role
            WHERE RoleName = 'Patient';
            """, transaction,
            ("@username", username),
            ("@first_name", patient.FirstName),
            ("@last_name", patient.LastName),
            ("@email", email),
            ("@phone", NullIfEmpty(patient.Phone))))
        {
            try
            {
                if (await insert.ExecuteNonQueryAsync() != 1)
                {
                    throw new InvalidOperationException("The Patient role is missing from ClinicDB.");
                }
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                return PortalAccessResult.EmailInUse; // taken by another login saved at the same moment
            }

            newUserId = checked((int)insert.LastInsertedId);
        }

        await using (var linkLogin = Db.Command(connection,
            "UPDATE patient SET UserId = @user_id WHERE PatientId = @patient_id;",
            transaction, ("@user_id", newUserId), ("@patient_id", patientId)))
        {
            await linkLogin.ExecuteNonQueryAsync();
        }

        return PortalAccessResult.Created;
    }

    public static Task<int> SetPatientActiveAsync(int patientId, bool isActive) =>
        Db.ExecuteAsync("UPDATE patient SET IsActive = @is_active WHERE PatientId = @patient_id;",
            ("@is_active", isActive ? 1 : 0), ("@patient_id", patientId));

    // ------------------------------------------------------------------ appointments

    public static Task<List<AppointmentItem>> GetAppointmentsAsync(DateTime? from = null, DateTime? to = null, int? providerId = null, int? patientId = null) =>
        Db.QueryAsync("""
            SELECT a.AppointmentId, a.PatientId, p.PatientNumber,
                   CONCAT(COALESCE(p.LastName, ''), ', ', COALESCE(p.FirstName, '')) AS PatientName,
                   a.ProviderId, COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   a.AppointmentTypeId, t.TypeName, COALESCE(t.DurationMinutes, 30) AS DurationMinutes,
                   a.StartDateTime, a.EndDateTime, a.ReasonForVisit, a.CancellationReason,
                   s.StatusName, a.ArrivalTime,
                   (br.RoleName IS NOT NULL AND br.RoleName <> 'Patient') AS BookedByStaff,
                   a.ClinicMessage, (p.UserId IS NOT NULL) AS PatientHasPortal
            FROM appointment AS a
            INNER JOIN patient AS p ON p.PatientId = a.PatientId
            INNER JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            INNER JOIN useraccount AS ua ON ua.UserId = pr.UserId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            LEFT JOIN useraccount AS bu ON bu.UserId = a.BookedByUserId
            LEFT JOIN role AS br ON br.RoleId = bu.RoleId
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
                    r.Str("CancellationReason"),
                    r.Bool("BookedByStaff"),
                    r.Str("ClinicMessage"),
                    r.Bool("PatientHasPortal"));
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
            WHERE s.StatusName IN ('Requested', 'Awaiting Patient') AND a.StartDateTime >= @from_date;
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

        // A completed visit is billed at once at its service fee (same transaction).
        if (newStatus == "Completed")
        {
            await CreateVisitInvoiceAsync(connection, transaction, appointmentId);
        }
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
                    a.ArrivalTime = NULL,
                    a.ClinicMessage = NULL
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

    /// <summary>Statuses the front desk may move to a new time with the reschedule pop-up.</summary>
    public static bool CanProposeReschedule(string status) => status is "Requested" or "Confirmed" or "Awaiting Patient";

    /// <summary>
    /// The front desk moves an appointment to a new time. The new time is confirmed at once: the patient does not
    /// have to accept it. For patients with an online account, <paramref name="message"/> is kept as an
    /// information-only note from the clinic that they see in My Appointments.
    /// Returns the status the appointment now has ("Confirmed").
    /// (Older appointments may still be "Awaiting Patient"; the front desk can simply confirm them.)
    /// </summary>
    public static Task<string> ProposeRescheduleAsync(int appointmentId, DateTime newStart, string message) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            DateTime? oldStart;
            string oldStatus;
            int providerId, duration;
            bool hasPortal;
            await using (var read = Db.Command(connection, """
                SELECT a.StartDateTime, a.ProviderId, s.StatusName, COALESCE(t.DurationMinutes, 30) AS DurationMinutes,
                       (p.UserId IS NOT NULL) AS HasPortal
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
                INNER JOIN patient AS p ON p.PatientId = a.PatientId
                WHERE a.AppointmentId = @appointment_id
                FOR UPDATE;
                """, transaction, ("@appointment_id", appointmentId)))
            await using (var reader = await read.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("The appointment no longer exists.");
                oldStart = reader.Date("StartDateTime");
                oldStatus = reader.Str("StatusName");
                providerId = reader.Int("ProviderId");
                duration = reader.Int("DurationMinutes");
                hasPortal = reader.Bool("HasPortal");
            }

            if (!CanProposeReschedule(oldStatus))
                throw new InvalidOperationException($"This appointment is {oldStatus.ToLowerInvariant()} and can no longer be rescheduled. The list has been refreshed.");

            if (!await IsSlotFreeAsync(providerId, newStart, duration, appointmentId))
                throw new SlotTakenException($"{newStart:MMM d, h:mm tt} is no longer free. Please pick another time.");

            const string newStatus = "Confirmed";
            string? note = hasPortal ? Truncate(NullIfEmpty(message), 300) : null;
            await using (var update = Db.Command(connection, """
                UPDATE appointment AS a
                INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
                INNER JOIN appointmentstatus AS s ON s.StatusName = @status
                SET a.StartDateTime = @start_date_time,
                    a.EndDateTime = DATE_ADD(@start_date_time, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE),
                    a.StatusId = s.StatusId,
                    a.ArrivalTime = NULL,
                    a.ClinicMessage = @message
                WHERE a.AppointmentId = @appointment_id;
                """, transaction,
                ("@status", newStatus),
                ("@start_date_time", newStart),
                ("@message", note),
                ("@appointment_id", appointmentId)))
            {
                if (await update.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException($"The appointment could not be moved (is the '{newStatus}' status missing? Run ClinicDB_upgrade.sql).");
            }

            await InsertHistoryAsync(connection, transaction, appointmentId,
                "Rescheduled",
                $"{oldStart:yyyy-MM-dd HH:mm} ({oldStatus})",
                $"{newStart:yyyy-MM-dd HH:mm} ({newStatus})");
            return newStatus;
        });

    /// <summary>
    /// Books an appointment and its history row in one transaction: "Requested" when a patient books
    /// online, "Confirmed" when staff book it.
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

            // A patient booking online makes a request the front desk must confirm; staff (e.g. a receptionist
            // booking a walk-in patient) are the ones who confirm, so their bookings are confirmed at once.
            string status;
            await using (var role = Db.Command(connection, """
                SELECT r.RoleName
                FROM useraccount AS u
                INNER JOIN role AS r ON r.RoleId = u.RoleId
                WHERE u.UserId = @booked_by_user_id;
                """, transaction, ("@booked_by_user_id", appointment.BookedByUserId)))
            {
                var roleName = Convert.ToString(await role.ExecuteScalarAsync());
                status = string.IsNullOrEmpty(roleName) || roleName.Equals("Patient", StringComparison.OrdinalIgnoreCase)
                    ? "Requested"
                    : "Confirmed";
            }

            // Patients may not book today or in the past (enforced here too, not only in the date picker).
            if (status == "Requested")
                EnsurePatientBookingDate(appointment.StartDateTime);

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
                  AND s.StatusName = @status;
                """, transaction,
                ("@status", status),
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
                throw new InvalidOperationException($"The appointment type or {status} status is missing or inactive.");

            var appointmentId = checked((int)id);
            await InsertHistoryAsync(connection, transaction, appointmentId, "Booked", null, $"{status} for {appointment.StartDateTime:yyyy-MM-dd HH:mm}");
            return appointmentId;
        });

    /// <summary>
    /// Patients book online from tomorrow onwards: today and past dates are never offered to them and are
    /// refused when saving. (Staff can still book same-day walk-ins.)
    /// </summary>
    public static DateTime EarliestPatientBookingDate => DateTime.Today.AddDays(1);

    /// <summary>Throws when a patient picks a time before <see cref="EarliestPatientBookingDate"/>.</summary>
    public static void EnsurePatientBookingDate(DateTime start)
    {
        if (start.Date < EarliestPatientBookingDate)
            throw new ArgumentException(
                $"Appointments can only be booked from tomorrow ({EarliestPatientBookingDate:dddd, MMMM d, yyyy}) onwards. Please choose a later date.");
    }

    /// <summary>The requested appointment time is no longer free.</summary>
    public sealed class SlotTakenException(string message) : Exception(message);

    // ------------------------------------------------------------------ walk-ins

    /// <summary>
    /// Booking for a patient who is already at the front desk (today only). <see cref="IsNow"/>: the provider is free
    /// right now and nobody is queued. Otherwise the patient waits behind <see cref="QueueCount"/> patients
    /// (Checked In / In Progress) and is expected to start around <see cref="EstimatedStart"/>.
    /// </summary>
    public sealed record WalkInOption(bool IsNow, int QueueCount, DateTime EstimatedStart)
    {
        public string ButtonText => IsNow ? "Now" : $"Wait ({QueueCount} in queue)";
    }

    /// <summary>
    /// The walk-in option for a provider right now, or null when walk-ins are not possible: outside working hours,
    /// during the break or a time block, or when the queue already reaches the end of the current working period.
    /// Walk-ins simply join the queue: the appointment type's length is not a limit, the patient only needs a start
    /// time inside the working period.
    /// </summary>
    /// <param name="excludeAppointmentId">An appointment being moved into the queue (early check-in) that must not block itself.</param>
    public static async Task<WalkInOption?> GetWalkInOptionAsync(int providerId, int excludeAppointmentId = 0)
    {
        var exact = DateTime.Now;
        var now = new DateTime(exact.Year, exact.Month, exact.Day, exact.Hour, exact.Minute, 0);
        if (now < exact)
            now = now.AddMinutes(1); // rounded up to the minute

        var (windows, busy) = await LoadProviderDayAsync(providerId, exact.Date, excludeAppointmentId);
        var window = windows.FirstOrDefault(w => now >= w.Start && now < w.End);
        if (window is null)
            return null; // not working right now
        if (window.HasBreak && now >= window.BreakStart && now < window.BreakEnd)
            return null; // on break

        var blocked = await Db.ScalarAsync("""
            SELECT COUNT(*)
            FROM providertimeblock
            WHERE ProviderId = @provider_id AND StartDateTime <= @now AND EndDateTime > @now;
            """, ("@provider_id", providerId), ("@now", now));
        if (Convert.ToInt32(blocked) > 0)
            return null; // blocked time (meeting, leave...)

        var queue = (await Db.QueryAsync("""
            SELECT COUNT(*) AS QueueCount,
                   MAX(COALESCE(a.EndDateTime, DATE_ADD(a.StartDateTime, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE))) AS QueueEnd
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            WHERE a.ProviderId = @provider_id
              AND s.StatusName IN ('Checked In', 'In Progress')
              AND a.StartDateTime >= @day_start AND a.StartDateTime < @day_end;
            """,
            r => (Count: r.Int("QueueCount"), End: r.Date("QueueEnd")),
            ("@provider_id", providerId), ("@day_start", exact.Date), ("@day_end", exact.Date.AddDays(1)))).First();

        int queueCount = queue.Count;
        var start = queue.End is DateTime queueEnd && queueEnd > now ? queueEnd : now;

        // Only the start time matters: if it falls in the break, a time block or another appointment, the
        // patient goes right after it. The visit length does not have to fit before the next booking.
        while (true)
        {
            if (start >= window.End)
                return null; // the queue already fills this working period

            if (window.HasBreak && start >= window.BreakStart && start < window.BreakEnd)
            {
                start = window.BreakEnd;
                continue;
            }

            var covering = busy.Where(b => start >= b.Start && start < b.End).ToList();
            if (covering.Count == 0)
                break;
            start = covering.Max(b => b.End);
        }

        return new WalkInOption(queueCount == 0 && start == now, queueCount, start);
    }

    /// <summary>A patient who is already waiting or being seen today cannot be queued a second time.</summary>
    private static async Task EnsureNotQueuedTodayAsync(MySqlConnection connection, MySqlTransaction transaction, int patientId)
    {
        await using var alreadyQueued = Db.Command(connection, """
            SELECT COALESCE(ua.FullName, ua.Username, 'a provider')
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            LEFT JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            LEFT JOIN useraccount AS ua ON ua.UserId = pr.UserId
            WHERE a.PatientId = @patient_id
              AND s.StatusName IN ('Checked In', 'In Progress')
              AND a.StartDateTime >= CURDATE() AND a.StartDateTime < CURDATE() + INTERVAL 1 DAY
            LIMIT 1;
            """, transaction, ("@patient_id", patientId));
        if (await alreadyQueued.ExecuteScalarAsync() is string withProvider)
            throw new SlotTakenException($"This patient is already checked in today (with {withProvider}), so they cannot be added to a queue again.");
    }

    /// <summary>
    /// Early check-in of an appointment the front desk booked for a LATER day, when the patient is already here:
    /// the appointment is moved to today at the provider's next free place in the queue (same rule as a walk-in)
    /// and saved as Checked In, so it shows in the provider's queue at once. Patients' own online bookings keep the
    /// same-day rule. Refused (nothing changes) when the provider is not taking patients right now or the patient is
    /// already checked in today. Returns the place in the queue that was used.
    /// </summary>
    public static Task<WalkInOption> CheckInNowAsync(int appointmentId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            int providerId, patientId;
            string status, providerName;
            DateTime start;
            bool bookedByStaff;
            await using (var read = Db.Command(connection, """
                SELECT a.ProviderId, a.PatientId, a.StartDateTime, s.StatusName,
                       COALESCE(pu.FullName, pu.Username, 'The provider') AS ProviderName,
                       (br.RoleName IS NOT NULL AND br.RoleName <> 'Patient') AS BookedByStaff
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
                LEFT JOIN provider AS pr ON pr.ProviderId = a.ProviderId
                LEFT JOIN useraccount AS pu ON pu.UserId = pr.UserId
                LEFT JOIN useraccount AS bu ON bu.UserId = a.BookedByUserId
                LEFT JOIN role AS br ON br.RoleId = bu.RoleId
                WHERE a.AppointmentId = @appointment_id
                FOR UPDATE;
                """, transaction, ("@appointment_id", appointmentId)))
            await using (var reader = await read.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("The appointment no longer exists.");
                providerId = reader.Int("ProviderId");
                patientId = reader.Int("PatientId");
                start = reader.Date("StartDateTime") ?? DateTime.MinValue;
                status = reader.Str("StatusName");
                providerName = reader.Str("ProviderName");
                bookedByStaff = reader.Bool("BookedByStaff");
            }

            if (status != "Confirmed")
                throw new InvalidOperationException($"Only Confirmed appointments can be checked in. This appointment is {status.ToLowerInvariant()}.");
            if (!bookedByStaff)
                throw new InvalidOperationException("Appointments the patient booked online can only be checked in on the day of the appointment.");
            if (start.Date <= DateTime.Today)
                throw new InvalidOperationException("This appointment is today; check the patient in as usual.");

            await using (var lockProvider = Db.Command(connection,
                "SELECT ProviderId FROM provider WHERE ProviderId = @provider_id FOR UPDATE;", transaction,
                ("@provider_id", providerId)))
            {
                await lockProvider.ExecuteScalarAsync();
            }

            await EnsureNotQueuedTodayAsync(connection, transaction, patientId);

            var option = await GetWalkInOptionAsync(providerId, appointmentId)
                ?? throw new InvalidOperationException(
                    $"{providerName} is not taking patients right now (outside working hours, on a break or a blocked time). " +
                    $"Check the patient in on {start:dddd, MMMM d} instead.");

            await using (var update = Db.Command(connection, """
                UPDATE appointment AS a
                INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
                INNER JOIN appointmentstatus AS s ON s.StatusName = 'Checked In'
                SET a.StartDateTime = @start_date_time,
                    a.EndDateTime = DATE_ADD(@start_date_time, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE),
                    a.StatusId = s.StatusId,
                    a.ArrivalTime = NOW(),
                    a.ClinicMessage = NULL
                WHERE a.AppointmentId = @appointment_id;
                """, transaction,
                ("@start_date_time", option.EstimatedStart),
                ("@appointment_id", appointmentId)))
            {
                if (await update.ExecuteNonQueryAsync() == 0)
                    throw new InvalidOperationException("The appointment could not be checked in.");
            }

            await InsertHistoryAsync(connection, transaction, appointmentId, "Checked in early",
                $"{start:yyyy-MM-dd HH:mm} (Confirmed)",
                $"{option.EstimatedStart:yyyy-MM-dd HH:mm} (Checked In)");
            return option;
        });

    /// <summary>
    /// Books a walk-in: the appointment is saved directly as "Checked In" (ArrivalTime = now) so the patient joins the
    /// provider's waiting queue at once and nothing needs confirming by the patient. The provider row is locked and the
    /// walk-in time is recomputed inside the lock (the time shown on screen is ignored), so two receptionists can never
    /// give out the same place in the queue. Throws <see cref="SlotTakenException"/> when walk-ins are no longer possible
    /// or the patient already has an overlapping appointment.
    /// </summary>
    public static Task<(int AppointmentId, WalkInOption Option)> BookWalkInAsync(NewAppointment appointment, int durationMinutes) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var lockProvider = Db.Command(connection,
                "SELECT ProviderId FROM provider WHERE ProviderId = @provider_id AND IsActive = 1 FOR UPDATE;", transaction,
                ("@provider_id", appointment.ProviderId)))
            {
                if (await lockProvider.ExecuteScalarAsync() is null)
                    throw new InvalidOperationException("The selected provider is no longer available.");
            }

            await EnsureNotQueuedTodayAsync(connection, transaction, appointment.PatientId);

            var option = await GetWalkInOptionAsync(appointment.ProviderId)
                ?? throw new SlotTakenException("The provider can no longer take walk-ins right now. Pick a time slot instead.");

            var start = option.EstimatedStart;
            var end = start.AddMinutes(durationMinutes > 0 ? durationMinutes : 15);
            await using (var patientBusy = Db.Command(connection, """
                SELECT COUNT(*)
                FROM appointment AS a
                INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                WHERE a.PatientId = @patient_id
                  AND s.StatusName NOT IN ('Cancelled', 'No Show')
                  AND a.StartDateTime < @end_date_time AND a.EndDateTime > @start_date_time;
                """, transaction,
                ("@patient_id", appointment.PatientId),
                ("@start_date_time", start),
                ("@end_date_time", end)))
            {
                if (Convert.ToInt32(await patientBusy.ExecuteScalarAsync()) > 0)
                    throw new SlotTakenException("This patient already has an appointment that overlaps that time.");
            }

            long id;
            await using (var insert = Db.Command(connection, """
                INSERT INTO appointment
                    (PatientId, ProviderId, AppointmentTypeId, StatusId, BookedByUserId,
                     StartDateTime, EndDateTime, ReasonForVisit, ArrivalTime, CreatedAt)
                SELECT @patient_id, @provider_id, t.AppointmentTypeId, s.StatusId, @booked_by_user_id,
                       @start_date_time, DATE_ADD(@start_date_time, INTERVAL COALESCE(t.DurationMinutes, 30) MINUTE),
                       @reason, NOW(), NOW()
                FROM appointmenttype AS t
                CROSS JOIN appointmentstatus AS s
                WHERE t.AppointmentTypeId = @appointment_type_id
                  AND t.IsActive = 1
                  AND s.StatusName = 'Checked In';
                """, transaction,
                ("@patient_id", appointment.PatientId),
                ("@provider_id", appointment.ProviderId),
                ("@appointment_type_id", appointment.AppointmentTypeId),
                ("@booked_by_user_id", appointment.BookedByUserId),
                ("@start_date_time", start),
                ("@reason", Truncate(NullIfEmpty(appointment.Reason?.Trim() ?? string.Empty), 300))))
            {
                await insert.ExecuteNonQueryAsync();
                id = insert.LastInsertedId;
            }

            if (id <= 0)
                throw new InvalidOperationException("The appointment type or the Checked In status is missing or inactive.");

            var appointmentId = checked((int)id);
            await InsertHistoryAsync(connection, transaction, appointmentId, "Booked walk-in", null,
                $"Checked In (walk-in) for {start:yyyy-MM-dd HH:mm}");
            return (appointmentId, option);
        });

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

    /// <summary>All invoices, newest first; with <paramref name="patientId"/> only that patient's invoices.</summary>
    public static Task<List<InvoiceSummary>> GetInvoicesAsync(int? patientId = null) =>
        Db.QueryAsync("""
            SELECT i.InvoiceId, i.InvoiceNumber, i.InvoiceDate, i.PatientId, p.PatientNumber,
                   i.VoidedAt, i.VoidReason, COALESCE(vu.FullName, vu.Username, '') AS VoidedBy,
                   CONCAT(COALESCE(p.LastName, ''), ', ', COALESCE(p.FirstName, '')) AS PatientName,
                   (SELECT COUNT(*) FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS ItemCount,
                   (SELECT ii.Description FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId
                    ORDER BY ii.InvoiceItemId LIMIT 1) AS FirstDescription,
                   (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                    FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Amount,
                   (SELECT COALESCE(SUM(py.Amount), 0) FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Paid
            FROM invoice AS i
            INNER JOIN patient AS p ON p.PatientId = i.PatientId
            LEFT JOIN useraccount AS vu ON vu.UserId = i.VoidedByUserId
            WHERE @patient_id IS NULL OR i.PatientId = @patient_id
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
                r.Dec("Paid"),
                r.Date("VoidedAt"),
                r.Str("VoidReason"),
                r.Str("VoidedBy")),
            ("@patient_id", patientId));

    /// <summary>A completed visit that still needs checkout (not invoiced yet, or invoiced with a balance left).</summary>
    public sealed record CheckoutItem(
        int AppointmentId,
        int PatientId,
        string PatientName,
        string ProviderName,
        int TypeId,
        string TypeName,
        decimal Fee,
        DateTime? CompletedAt,
        int? InvoiceId,
        decimal Balance)
    {
        public string BillingStatus => InvoiceId is null ? "Not billed" : $"Unpaid ₱{Balance:N2}";
    }

    /// <summary>
    /// Completed visits from the last <paramref name="days"/> days that are not fully paid yet:
    /// either no invoice exists for the appointment, or its invoice still has a balance.
    /// A visit leaves this list once its invoice is paid in full.
    /// </summary>
    public static Task<List<CheckoutItem>> GetReadyForCheckoutAsync(int days = 7) =>
        Db.QueryAsync("""
            SELECT a.AppointmentId, a.PatientId,
                   TRIM(CONCAT_WS(' ', p.FirstName, p.LastName)) AS PatientName,
                   COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   t.AppointmentTypeId, t.TypeName, COALESCE(t.Fee, 0) AS Fee,
                   COALESCE(v.CompletedAt, a.EndDateTime) AS CompletedAt,
                   inv.InvoiceId, COALESCE(inv.Total - inv.Paid, 0) AS Balance
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            INNER JOIN patient AS p ON p.PatientId = a.PatientId
            INNER JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            INNER JOIN useraccount AS ua ON ua.UserId = pr.UserId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            LEFT JOIN visitrecord AS v ON v.AppointmentId = a.AppointmentId
            LEFT JOIN (
                SELECT i.InvoiceId, i.AppointmentId,
                       (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0) FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Total,
                       (SELECT COALESCE(SUM(pm.Amount), 0) FROM payment AS pm WHERE pm.InvoiceId = i.InvoiceId) AS Paid
                FROM invoice AS i
                WHERE i.AppointmentId IS NOT NULL AND i.VoidedAt IS NULL
            ) AS inv ON inv.AppointmentId = a.AppointmentId
            WHERE s.StatusName = 'Completed'
              AND a.StartDateTime >= @since
              AND (inv.InvoiceId IS NULL OR inv.Total - inv.Paid > 0)
            ORDER BY CompletedAt DESC, a.AppointmentId DESC;
            """,
            r => new CheckoutItem(
                r.Int("AppointmentId"),
                r.Int("PatientId"),
                r.Str("PatientName"),
                r.Str("ProviderName"),
                r.Int("AppointmentTypeId"),
                r.Str("TypeName"),
                r.Dec("Fee"),
                r.Date("CompletedAt"),
                r.NullableInt("InvoiceId"),
                r.Dec("Balance")),
            ("@since", DateTime.Today.AddDays(-Math.Max(0, days))));

    /// <summary>
    /// Creates an invoice with one or more items in one transaction and returns the new InvoiceId.
    /// </summary>
    /// <param name="appointmentTypeId">Service of the first line; used to pick the visit to link when none is given.</param>
    /// <param name="appointmentId">
    /// The visit being billed (from "Ready for checkout"). When null, the patient's most recent completed,
    /// not-yet-invoiced appointment is linked automatically. Voided invoices do not count as "invoiced".
    /// </param>
    public static Task<int> CreateInvoiceAsync(int patientId, int? appointmentTypeId, IReadOnlyList<InvoiceLine> lines, int createdByUserId, int? appointmentId = null)
    {
        if (lines.Count == 0)
            throw new ArgumentException("An invoice needs at least one item.", nameof(lines));
        if (lines.Count > MaxInvoiceLines)
            throw new ArgumentException($"An invoice can have at most {MaxInvoiceLines} items.", nameof(lines));
        if (lines.Any(l => string.IsNullOrWhiteSpace(l.Description) || l.Quantity <= 0 || l.UnitPrice <= 0m))
            throw new ArgumentException("Every item needs a description, a quantity and a price greater than zero.", nameof(lines));

        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            object? linkedAppointmentId;
            if (appointmentId is int requestedId)
            {
                // Billing a specific visit: it must belong to this patient and must not be invoiced already
                // (the row lock stops two receptionists from billing the same visit twice).
                await using var check = Db.Command(connection, """
                    SELECT a.AppointmentId
                    FROM appointment AS a
                    WHERE a.AppointmentId = @appointment_id AND a.PatientId = @patient_id
                      AND NOT EXISTS (SELECT 1 FROM invoice AS i WHERE i.AppointmentId = a.AppointmentId AND i.VoidedAt IS NULL)
                    FOR UPDATE;
                    """, transaction, ("@appointment_id", requestedId), ("@patient_id", patientId));
                linkedAppointmentId = await check.ExecuteScalarAsync()
                    ?? throw new InvalidOperationException("This visit has already been invoiced. The list has been refreshed.");
            }
            else
            {
                await using var appointmentCommand = Db.Command(connection, """
                    SELECT a.AppointmentId
                    FROM appointment AS a
                    INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                    WHERE a.PatientId = @patient_id
                      AND s.StatusName = 'Completed'
                      AND NOT EXISTS (SELECT 1 FROM invoice AS i WHERE i.AppointmentId = a.AppointmentId AND i.VoidedAt IS NULL)
                    ORDER BY (a.AppointmentTypeId = @appointment_type_id) DESC, a.StartDateTime DESC
                    LIMIT 1;
                    """, transaction, ("@patient_id", patientId), ("@appointment_type_id", appointmentTypeId ?? 0));
                linkedAppointmentId = await appointmentCommand.ExecuteScalarAsync();
                if (linkedAppointmentId is DBNull) linkedAppointmentId = null;
            }

            var (invoiceId, _) = await InsertInvoiceAsync(connection, transaction, patientId, linkedAppointmentId, createdByUserId, lines);
            return invoiceId;
        });
    }

    /// <summary>
    /// Inserts an invoice (next INV-0000 number) and its items inside the caller's transaction.
    /// The number query locks the invoice rows, so two invoices never get the same number.
    /// </summary>
    private static async Task<(int Id, string Number)> InsertInvoiceAsync(MySqlConnection connection, MySqlTransaction transaction,
        int patientId, object? appointmentId, int createdByUserId, IReadOnlyList<InvoiceLine> lines)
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

        string number = $"INV-{next:0000}";
        int invoiceId;
        await using (var insert = Db.Command(connection, """
            INSERT INTO invoice (InvoiceNumber, PatientId, AppointmentId, CreatedByUserId, InvoiceDate)
            VALUES (@invoice_number, @patient_id, @appointment_id, @created_by_user_id, NOW());
            """, transaction,
            ("@invoice_number", number),
            ("@patient_id", patientId),
            ("@appointment_id", appointmentId),
            ("@created_by_user_id", createdByUserId)))
        {
            await insert.ExecuteNonQueryAsync();
            invoiceId = checked((int)insert.LastInsertedId);
        }

        foreach (var line in lines)
        {
            await using var item = Db.Command(connection, """
                INSERT INTO invoiceitem (InvoiceId, Description, Quantity, UnitPrice)
                VALUES (@invoice_id, @description, @quantity, @unit_price);
                """, transaction,
                ("@invoice_id", invoiceId),
                ("@description", Truncate(line.Description.Trim(), InvoiceDescriptionMax)),
                ("@quantity", line.Quantity),
                ("@unit_price", Math.Round(line.UnitPrice, 2)));
            await item.ExecuteNonQueryAsync();
        }

        return (invoiceId, number);
    }

    /// <summary>
    /// Bills a just-completed visit at its appointment type's fee, inside the completion transaction, so the
    /// visit appears on the Billing page as Unpaid right away. Skipped when the type has no fee, the visit
    /// already has an active invoice, or nobody is signed in. Returns the new invoice number, or null.
    /// </summary>
    public static async Task<string?> CreateVisitInvoiceAsync(MySqlConnection connection, MySqlTransaction transaction, int appointmentId)
    {
        if (UserSession.CurrentUserId is not int userId)
            return null;

        int patientId;
        string typeName, providerName;
        decimal fee;
        await using (var read = Db.Command(connection, """
            SELECT a.PatientId, COALESCE(t.TypeName, 'Consultation') AS TypeName, COALESCE(t.Fee, 0) AS Fee,
                   COALESCE(ua.FullName, ua.Username, '') AS ProviderName,
                   EXISTS (SELECT 1 FROM invoice AS i WHERE i.AppointmentId = a.AppointmentId AND i.VoidedAt IS NULL) AS Invoiced
            FROM appointment AS a
            LEFT JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            LEFT JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            LEFT JOIN useraccount AS ua ON ua.UserId = pr.UserId
            WHERE a.AppointmentId = @appointment_id;
            """, transaction, ("@appointment_id", appointmentId)))
        await using (var reader = await read.ExecuteReaderAsync())
        {
            if (!await reader.ReadAsync() || reader.Bool("Invoiced"))
                return null;
            patientId = reader.Int("PatientId");
            typeName = reader.Str("TypeName");
            providerName = reader.Str("ProviderName");
            fee = reader.Dec("Fee");
        }

        if (fee <= 0m)
            return null;

        string description = providerName.Length > 0 ? $"{typeName} - visit with {providerName}" : typeName;
        var (_, number) = await InsertInvoiceAsync(connection, transaction, patientId, appointmentId, userId,
            new[] { new InvoiceLine(description, 1, fee) });
        await InsertHistoryAsync(connection, transaction, appointmentId, "Billing", null, $"Invoice {number} - ₱{fee:N2} due");
        return number;
    }

    /// <summary>
    /// Voids an invoice (the row is kept, never deleted). Refused when the invoice is already voided
    /// or has payments recorded. The row lock stops a payment and a void from happening at the same time.
    /// </summary>
    public static Task VoidInvoiceAsync(int invoiceId, string reason, int voidedByUserId)
    {
        reason = reason.Trim();
        if (reason.Length == 0)
            throw new ArgumentException("A reason is required to void an invoice.", nameof(reason));

        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var check = Db.Command(connection, """
                SELECT i.VoidedAt,
                       (SELECT COUNT(*) FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Payments
                FROM invoice AS i
                WHERE i.InvoiceId = @invoice_id
                FOR UPDATE;
                """, transaction, ("@invoice_id", invoiceId)))
            await using (var reader = await check.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("The invoice no longer exists.");
                if (reader.Date("VoidedAt") is not null)
                    throw new InvalidOperationException("This invoice has already been voided.");
                if (reader.Int("Payments") > 0)
                    throw new InvalidOperationException("Payments have been recorded on this invoice, so it cannot be voided.");
            }

            await using var update = Db.Command(connection, """
                UPDATE invoice
                SET VoidedAt = NOW(), VoidedByUserId = @user_id, VoidReason = @reason
                WHERE InvoiceId = @invoice_id AND VoidedAt IS NULL;
                """, transaction,
                ("@invoice_id", invoiceId),
                ("@user_id", voidedByUserId),
                ("@reason", Truncate(reason, VoidReasonMax)));
            await update.ExecuteNonQueryAsync();
            return true;
        });
    }

    /// <summary>Message shown when the amount received is less than the bill (only full payment is accepted).</summary>
    public static string InsufficientPaymentMessage(decimal balance, decimal tendered) =>
        $"The amount received (₱{tendered:N2}) is less than the bill. Please pay the full amount of ₱{balance:N2}.";

    /// <summary>
    /// Records the FULL payment of an invoice; a bill is always settled in one payment.
    /// Inside one transaction (the invoice row is locked, so two payments can never be recorded at the same time)
    /// the amount due is re-read from the database and:
    /// <list type="bullet">
    /// <item>a voided or already paid invoice is refused;</item>
    /// <item><paramref name="amountTendered"/> below the amount due is refused with <see cref="InsufficientPaymentMessage"/>;</item>
    /// <item>otherwise exactly the amount due is recorded (never more: the excess is change to hand back,
    /// not a credit or an extra charge), so the invoice becomes Paid.</item>
    /// </list>
    /// </summary>
    public static Task<PaymentResult> RecordPaymentAsync(int invoiceId, decimal amountTendered, string method, int receivedByUserId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            decimal total, alreadyPaid;
            int? appointmentId;
            string number;
            await using (var check = Db.Command(connection, """
                SELECT (SELECT COALESCE(SUM(COALESCE(ii.Quantity, 1) * COALESCE(ii.UnitPrice, 0)), 0)
                        FROM invoiceitem AS ii WHERE ii.InvoiceId = i.InvoiceId) AS Total,
                       (SELECT COALESCE(SUM(py.Amount), 0)
                        FROM payment AS py WHERE py.InvoiceId = i.InvoiceId) AS Paid,
                       i.VoidedAt, i.AppointmentId, i.InvoiceNumber
                FROM invoice AS i
                WHERE i.InvoiceId = @invoice_id
                FOR UPDATE;
                """, transaction, ("@invoice_id", invoiceId)))
            await using (var reader = await check.ExecuteReaderAsync())
            {
                if (!await reader.ReadAsync())
                    throw new InvalidOperationException("The invoice no longer exists.");
                if (reader.Date("VoidedAt") is not null)
                    throw new InvalidOperationException("This invoice has been voided, so no payment can be recorded on it.");
                total = reader.Dec("Total");
                alreadyPaid = reader.Dec("Paid");
                appointmentId = reader.NullableInt("AppointmentId");
                number = reader.Str("InvoiceNumber");
            }

            decimal balance = Math.Max(0m, total - alreadyPaid);
            if (balance <= 0m)
                throw new InvalidOperationException($"{number} is already Paid. No further payment can be recorded on it.");

            decimal tendered = Math.Round(amountTendered, 2, MidpointRounding.AwayFromZero);
            if (tendered < balance)
                throw new InvalidOperationException(InsufficientPaymentMessage(balance, tendered));

            // Only the balance due is recorded; anything above it is change, never stored.
            var paidAt = DateTime.Now;
            paidAt = paidAt.AddTicks(-(paidAt.Ticks % TimeSpan.TicksPerSecond));
            long paymentId;
            await using (var insert = Db.Command(connection, """
                INSERT INTO payment (InvoiceId, ReceivedByUserId, PaymentDate, Amount, Method)
                VALUES (@invoice_id, @received_by_user_id, @paid_at, @amount, @method);
                """, transaction,
                ("@invoice_id", invoiceId),
                ("@received_by_user_id", receivedByUserId),
                ("@paid_at", paidAt),
                ("@amount", balance),
                ("@method", Truncate(method, 20))))
            {
                await insert.ExecuteNonQueryAsync();
                paymentId = insert.LastInsertedId;
            }

            var result = new PaymentResult(checked((int)paymentId), number, paidAt, method,
                total, balance, balance, tendered, 0m);

            if (appointmentId is int visitId)
            {
                await InsertHistoryAsync(connection, transaction, visitId, "Payment", null,
                    $"Paid ₱{balance:N2} by {method} - {number} ({result.Reference}), paid in full");
            }

            return result;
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
            SELECT py.PaymentId, py.PaymentDate, py.Amount, py.Method,
                   COALESCE(ua.FullName, ua.Username, '') AS ReceivedBy
            FROM payment AS py
            LEFT JOIN useraccount AS ua ON ua.UserId = py.ReceivedByUserId
            WHERE py.InvoiceId = @invoice_id
            ORDER BY py.PaymentDate DESC, py.PaymentId DESC;
            """,
            r => new PaymentRow(r.Date("PaymentDate"), r.Dec("Amount"), r.Str("Method"), r.Str("ReceivedBy"), r.Int("PaymentId")),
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
