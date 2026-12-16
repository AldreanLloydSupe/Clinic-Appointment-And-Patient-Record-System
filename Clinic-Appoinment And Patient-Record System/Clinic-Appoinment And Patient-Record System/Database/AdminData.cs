using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record AdminDashboardSummary(int ActiveUsers, int ActiveProviders, int RegisteredPatients, int TodaysAppointments, int PendingRequests);

public sealed record AdminProviderStatusRow(string Provider, int Confirmed, int CheckedIn, int InProgress, int Completed, int Cancelled, int NoShow);

public sealed record AdminActivityRow(DateTime When, string User, string Action);

/// <param name="Role">UI role name ("Administrator", "Receptionist", "Provider", "Patient").</param>
public sealed record AdminUserRow(
    int UserId,
    string Username,
    string FullName,
    string FirstName,
    string LastName,
    string Role,
    string Email,
    string Phone,
    bool IsActive,
    DateTime? LastLogin,
    string Specialty,
    bool HasProviderProfile);

public sealed record AdminUserInput(string Username, string FirstName, string LastName, string Role, string Email, string Phone, string Specialty, bool IsActive, string? NewPassword)
{
    public string FullName => $"{FirstName} {LastName}".Trim();
}

public sealed record AdminLinkedAccount(int UserId, string Role, int? ProviderId);

public sealed record AdminProviderRow(int ProviderId, int UserId, string Name, string Username, string Specialty, string Phone, bool IsActive);

public sealed record AdminProviderInput(int UserId, string Name, string Specialty, string Phone, bool IsActive);

public sealed record AdminAvailabilityRow(DayOfWeek Day, TimeSpan? Start, TimeSpan? End, TimeSpan? BreakStart, TimeSpan? BreakEnd);

public sealed record AdminTimeBlockRow(int BlockId, DateTime? Start, DateTime? End, string Reason);

public sealed record AdminProviderOption(int ProviderId, string Name)
{
    public override string ToString() => Name;
}

public sealed record AdminReportAppointmentRow(string Provider, int Total, int Completed, int Cancelled, int NoShow);

public sealed record AdminReportBillingRow(DateTime Day, int Invoices, decimal Billed, decimal Collected)
{
    public decimal Balance => Billed - Collected;
}

public sealed record AdminReportVisitRow(string Patient, int Visits, DateTime? LastVisit);

public sealed record AdminAccessLogRow(DateTime When, string User, string Username, string Role, string Action, string Patient, int? VisitId);

public sealed record AdminUserOption(int UserId, string Name)
{
    public override string ToString() => Name;
}

public sealed record AdminAppointmentTypeRow(int AppointmentTypeId, string Name, int DurationMinutes, decimal Fee, bool IsActive);

/// <summary>All SQL used by the administrator screens (dashboard, users, providers, settings, reports, access log).</summary>
public static class AdminData
{
    /// <summary>Configured on the Settings page (ClinicSetting "MinPasswordLength"), default 8.</summary>
    public static int MinimumPasswordLength => ClinicSettings.MinimumPasswordLength;

    // ---------------------------------------------------------------- Dashboard

    public static async Task<AdminDashboardSummary> GetDashboardSummaryAsync(DateTime today)
    {
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM useraccount WHERE IsActive = 1) AS ActiveUsers,
                (SELECT COUNT(*) FROM provider WHERE IsActive = 1) AS ActiveProviders,
                (SELECT COUNT(*) FROM patient WHERE COALESCE(IsActive, 1) = 1) AS RegisteredPatients,
                (SELECT COUNT(*) FROM appointment
                 WHERE StartDateTime >= @today AND StartDateTime < @tomorrow) AS TodaysAppointments,
                (SELECT COUNT(*) FROM appointment AS a
                 INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
                 WHERE s.StatusName = 'Requested' AND a.StartDateTime >= @today) AS PendingRequests;
            """;

        var summary = await Db.QuerySingleAsync(sql, r => new AdminDashboardSummary(
            r.Int("ActiveUsers"),
            r.Int("ActiveProviders"),
            r.Int("RegisteredPatients"),
            r.Int("TodaysAppointments"),
            r.Int("PendingRequests")),
            ("@today", today.Date), ("@tomorrow", today.Date.AddDays(1)));

        return summary ?? new AdminDashboardSummary(0, 0, 0, 0, 0);
    }

    /// <summary>Today's appointment counts per provider (active providers, plus any inactive provider with appointments today).</summary>
    public static Task<List<AdminProviderStatusRow>> GetProviderStatusForDayAsync(DateTime day)
    {
        const string sql = """
            SELECT COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   SUM(CASE WHEN s.StatusName = 'Confirmed' THEN 1 ELSE 0 END) AS Confirmed,
                   SUM(CASE WHEN s.StatusName = 'Checked In' THEN 1 ELSE 0 END) AS CheckedIn,
                   SUM(CASE WHEN s.StatusName = 'In Progress' THEN 1 ELSE 0 END) AS InProgress,
                   SUM(CASE WHEN s.StatusName = 'Completed' THEN 1 ELSE 0 END) AS Completed,
                   SUM(CASE WHEN s.StatusName = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled,
                   SUM(CASE WHEN s.StatusName = 'No Show' THEN 1 ELSE 0 END) AS NoShow
            FROM provider AS p
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            LEFT JOIN appointment AS a
                   ON a.ProviderId = p.ProviderId
                  AND a.StartDateTime >= @day AND a.StartDateTime < @nextDay
            LEFT JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            WHERE p.IsActive = 1 OR a.AppointmentId IS NOT NULL
            GROUP BY p.ProviderId, ua.FullName, ua.Username
            ORDER BY ProviderName;
            """;

        return Db.QueryAsync(sql, r => new AdminProviderStatusRow(
            r.Str("ProviderName"),
            r.Int("Confirmed"),
            r.Int("CheckedIn"),
            r.Int("InProgress"),
            r.Int("Completed"),
            r.Int("Cancelled"),
            r.Int("NoShow")),
            ("@day", day.Date), ("@nextDay", day.Date.AddDays(1)));
    }

    /// <summary>Newest entries from AccessLog and AppointmentHistory combined.</summary>
    public static Task<List<AdminActivityRow>> GetRecentActivityAsync(int limit = 20)
    {
        const string sql = """
            SELECT x.ActivityAt, x.UserName, x.ActionText
            FROM (
                SELECT al.LoggedAt AS ActivityAt,
                       COALESCE(ua.FullName, ua.Username) AS UserName,
                       CONCAT(COALESCE(al.Action, 'Activity'),
                              CASE WHEN pt.PatientId IS NULL THEN ''
                                   ELSE CONCAT(' - ', CONCAT_WS(' ', pt.FirstName, pt.LastName)) END) AS ActionText
                FROM accesslog AS al
                INNER JOIN useraccount AS ua ON ua.UserId = al.UserId
                LEFT JOIN patient AS pt ON pt.PatientId = al.PatientId
                WHERE al.LoggedAt IS NOT NULL

                UNION ALL

                SELECT ah.ChangedAt AS ActivityAt,
                       COALESCE(ua.FullName, ua.Username) AS UserName,
                       CONCAT('Appointment ', LOWER(COALESCE(ah.ChangeType, 'change')),
                              ' - ', CONCAT_WS(' ', pt.FirstName, pt.LastName),
                              CASE WHEN ah.NewValue IS NULL OR ah.NewValue = '' THEN ''
                                   ELSE CONCAT(' (', ah.NewValue, ')') END) AS ActionText
                FROM appointmenthistory AS ah
                INNER JOIN useraccount AS ua ON ua.UserId = ah.ChangedByUserId
                INNER JOIN appointment AS a ON a.AppointmentId = ah.AppointmentId
                INNER JOIN patient AS pt ON pt.PatientId = a.PatientId
                WHERE ah.ChangedAt IS NOT NULL
            ) AS x
            ORDER BY x.ActivityAt DESC
            LIMIT @limit;
            """;

        return Db.QueryAsync(sql, r => new AdminActivityRow(
            r.Date("ActivityAt") ?? DateTime.MinValue,
            r.Str("UserName"),
            r.Str("ActionText")),
            ("@limit", limit));
    }

    // ---------------------------------------------------------------- Access log

    /// <summary>
    /// Best-effort audit entry for the signed-in user. Skipped for the built-in admin login (no UserAccount row).
    /// A failure here never breaks the action that was already saved.
    /// </summary>
    public static Task TryLogAsync(string action) => AuditLog.TryLogAsync(action);

    public const int AccessLogRowLimit = 500;

    /// <summary>Access log entries, newest first.</summary>
    /// <param name="to">Exclusive upper bound.</param>
    /// <param name="uiRole">UI role name ("Administrator", ...) or null for all roles.</param>
    public static Task<List<AdminAccessLogRow>> GetAccessLogAsync(DateTime from, DateTime to, int? userId, string? uiRole, string actionText, int limit = AccessLogRowLimit)
    {
        const string sql = """
            SELECT al.LogId, al.LoggedAt,
                   COALESCE(ua.FullName, ua.Username) AS UserName,
                   ua.Username, r.RoleName, al.Action, al.VisitId,
                   CASE WHEN pt.PatientId IS NULL THEN ''
                        ELSE CONCAT_WS(' - ', pt.PatientNumber, NULLIF(CONCAT_WS(' ', pt.FirstName, pt.LastName), ''))
                   END AS PatientText
            FROM accesslog AS al
            INNER JOIN useraccount AS ua ON ua.UserId = al.UserId
            INNER JOIN role AS r ON r.RoleId = ua.RoleId
            LEFT JOIN patient AS pt ON pt.PatientId = al.PatientId
            WHERE al.LoggedAt >= @from AND al.LoggedAt < @to
              AND (@userId IS NULL OR al.UserId = @userId)
              AND (@roleName IS NULL OR r.RoleName = @roleName)
              AND (@action = '' OR al.Action LIKE @actionLike)
            ORDER BY al.LoggedAt DESC, al.LogId DESC
            LIMIT @limit;
            """;

        string action = actionText.Trim();
        string like = "%" + action.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

        return Db.QueryAsync(sql, r => new AdminAccessLogRow(
            r.Date("LoggedAt") ?? DateTime.MinValue,
            r.Str("UserName"),
            r.Str("Username"),
            StaffAuthService.ToUiRole(r.Str("RoleName")),
            r.Str("Action"),
            r.Str("PatientText"),
            r.NullableInt("VisitId")),
            ("@from", from),
            ("@to", to),
            ("@userId", userId),
            ("@roleName", uiRole is null ? null : StaffAuthService.ToDbRole(uiRole)),
            ("@action", action),
            ("@actionLike", like),
            ("@limit", limit));
    }

    /// <summary>Every account, for filter drop-downs.</summary>
    public static Task<List<AdminUserOption>> GetUserOptionsAsync()
    {
        const string sql = """
            SELECT ua.UserId, COALESCE(ua.FullName, ua.Username) AS Name, ua.Username
            FROM useraccount AS ua
            ORDER BY Name, ua.Username;
            """;

        return Db.QueryAsync(sql, r => new AdminUserOption(r.Int("UserId"), $"{r.Str("Name")} ({r.Str("Username")})"));
    }

    // ---------------------------------------------------------------- Appointment types

    public static Task<List<AdminAppointmentTypeRow>> GetAppointmentTypesAsync()
    {
        const string sql = """
            SELECT AppointmentTypeId, TypeName,
                   COALESCE(DurationMinutes, 30) AS DurationMinutes,
                   COALESCE(Fee, 0) AS Fee,
                   COALESCE(IsActive, 1) AS IsActive
            FROM appointmenttype
            ORDER BY AppointmentTypeId DESC;
            """;

        return Db.QueryAsync(sql, r => new AdminAppointmentTypeRow(
            r.Int("AppointmentTypeId"),
            r.Str("TypeName"),
            r.Int("DurationMinutes"),
            r.Dec("Fee"),
            r.Bool("IsActive")));
    }

    /// <summary>Inserts (id null) or updates an appointment type. Returns its id.</summary>
    public static async Task<int> SaveAppointmentTypeAsync(int? appointmentTypeId, string name, int durationMinutes, decimal fee, bool isActive)
    {
        if (appointmentTypeId is int existingId)
        {
            await Db.ExecuteAsync("""
                UPDATE appointmenttype
                SET TypeName = @name, DurationMinutes = @duration, Fee = @fee, IsActive = @isActive
                WHERE AppointmentTypeId = @id;
                """,
                ("@name", name), ("@duration", durationMinutes), ("@fee", fee), ("@isActive", isActive ? 1 : 0), ("@id", existingId));
            return existingId;
        }

        var id = await Db.InsertAsync("""
            INSERT INTO appointmenttype (TypeName, DurationMinutes, Fee, IsActive)
            VALUES (@name, @duration, @fee, @isActive);
            """,
            ("@name", name), ("@duration", durationMinutes), ("@fee", fee), ("@isActive", isActive ? 1 : 0));
        return checked((int)id);
    }

    /// <summary>Types are only deactivated (never deleted) because appointments reference them.</summary>
    public static Task<int> DeactivateAppointmentTypeAsync(int appointmentTypeId)
    {
        return Db.ExecuteAsync(
            "UPDATE appointmenttype SET IsActive = 0 WHERE AppointmentTypeId = @id;",
            ("@id", appointmentTypeId));
    }

    // ---------------------------------------------------------------- Users

    /// <summary>Role names as shown in the UI, in RoleId order.</summary>
    public static async Task<List<string>> GetUiRolesAsync()
    {
        var roles = await Db.QueryAsync("SELECT RoleName FROM role ORDER BY RoleId;", r => r.Str("RoleName"));
        return roles.Select(StaffAuthService.ToUiRole).ToList();
    }

    public static Task<List<AdminUserRow>> GetUsersAsync()
    {
        const string sql = """
            SELECT ua.UserId, ua.Username, ua.FullName, ua.FirstName, ua.LastName, ua.Email, ua.Phone, ua.IsActive, r.RoleName,
                   (SELECT MAX(al.LoggedAt) FROM accesslog AS al
                    WHERE al.UserId = ua.UserId AND al.Action = 'Login') AS LastLogin,
                   p.ProviderId, p.Specialty
            FROM useraccount AS ua
            INNER JOIN role AS r ON r.RoleId = ua.RoleId
            LEFT JOIN provider AS p ON p.UserId = ua.UserId
            ORDER BY ua.UserId DESC;
            """;

        return Db.QueryAsync(sql, r => new AdminUserRow(
            r.Int("UserId"),
            r.Str("Username"),
            r.Str("FullName"),
            r.Str("FirstName"),
            r.Str("LastName"),
            StaffAuthService.ToUiRole(r.Str("RoleName")),
            r.Str("Email"),
            r.Str("Phone"),
            r.Bool("IsActive"),
            r.Date("LastLogin"),
            r.Str("Specialty"),
            r.NullableInt("ProviderId") is not null));
    }

    public static async Task<bool> UsernameExistsAsync(string username, int? exceptUserId)
    {
        var count = await Db.ScalarAsync(
            "SELECT COUNT(*) FROM useraccount WHERE Username = @username AND UserId <> @exceptUserId;",
            ("@username", username),
            ("@exceptUserId", exceptUserId ?? 0));
        return Convert.ToInt32(count) > 0;
    }

    /// <summary>True when another account already uses this email as its email or username.</summary>
    public static async Task<bool> EmailInUseAsync(string email, int? exceptUserId)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        var count = await Db.ScalarAsync(
            "SELECT COUNT(*) FROM useraccount WHERE (Email = @email OR Username = @email) AND UserId <> @exceptUserId;",
            ("@email", email.Trim()),
            ("@exceptUserId", exceptUserId ?? 0));
        return Convert.ToInt32(count) > 0;
    }

    /// <summary>
    /// Creates an account and returns its UserId. When NewPassword is null/empty an empty
    /// PasswordHash is stored; the user signs in with just their username/email and is forced
    /// to create a password. Provider accounts also get a provider profile.
    /// </summary>
    public static Task<int> CreateUserAsync(AdminUserInput input)
    {
        string passwordHash = string.IsNullOrEmpty(input.NewPassword) ? string.Empty : PasswordService.Hash(input.NewPassword);
        return InsertUserAsync(input, passwordHash);
    }

    private static Task<int> InsertUserAsync(AdminUserInput input, string passwordHash)
    {
        const string sql = """
            INSERT INTO useraccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
            SELECT RoleId, @username, @passwordHash, @firstName, @lastName, @email, @phone, @isActive, NOW()
            FROM role
            WHERE RoleName = @roleName;
            """;

        return Db.InTransactionWithRetryAsync(async (connection, transaction) =>
        {
            long id;
            await using (var command = Db.Command(connection, sql, transaction,
                ("@username", input.Username),
                ("@passwordHash", passwordHash),
                ("@firstName", Truncate(input.FirstName.Trim(), 60)),
                ("@lastName", Truncate(input.LastName.Trim(), 60)),
                ("@email", NullIfEmpty(input.Email)),
                ("@phone", NullIfEmpty(input.Phone)),
                ("@isActive", input.IsActive ? 1 : 0),
                ("@roleName", StaffAuthService.ToDbRole(input.Role))))
            {
                await command.ExecuteNonQueryAsync();
                id = command.LastInsertedId;
            }

            if (id <= 0)
            {
                throw new InvalidOperationException($"The {input.Role} role is missing from ClinicDB.");
            }

            if (StaffAuthService.ToDbRole(input.Role) == "Provider")
            {
                await using var providerCommand = Db.Command(connection,
                    "INSERT INTO provider (UserId, Specialty, Phone, IsActive) VALUES (@userId, @specialty, @phone, 1);",
                    transaction, ("@userId", id), ("@specialty", NullIfEmpty(input.Specialty)), ("@phone", NullIfEmpty(input.Phone)));
                await providerCommand.ExecuteNonQueryAsync();
            }
            else if (StaffAuthService.ToDbRole(input.Role) == "Patient")
            {
                // A patient login needs a patient record (and an empty medical profile) to use the patient portal.
                // Date of birth and emergency contact can be completed later by the patient or at reception.
                var firstName = input.FirstName.Trim();
                var lastName = input.LastName.Trim();

                var patientNumber = await PatientNumbers.NextAsync(connection, transaction);
                long patientId;
                await using (var patientCommand = Db.Command(connection, """
                    INSERT INTO patient (PatientNumber, UserId, FirstName, LastName, Phone, Email, IsActive)
                    VALUES (@patientNumber, @userId, @firstName, @lastName, @phone, @email, @isActive);
                    """, transaction,
                    ("@patientNumber", patientNumber),
                    ("@userId", id),
                    ("@firstName", Truncate(firstName, 60)),
                    ("@lastName", Truncate(lastName, 60)),
                    ("@phone", NullIfEmpty(input.Phone)),
                    ("@email", NullIfEmpty(input.Email)),
                    ("@isActive", input.IsActive ? 1 : 0)))
                {
                    await patientCommand.ExecuteNonQueryAsync();
                    patientId = patientCommand.LastInsertedId;
                }

                await using var profileCommand = Db.Command(connection,
                    "INSERT INTO patientmedicalprofile (PatientId) VALUES (@patientId);", transaction, ("@patientId", patientId));
                await profileCommand.ExecuteNonQueryAsync();
            }

            return checked((int)id);
        });
    }

    /// <summary>Updates an account. A null/empty NewPassword keeps the current password.</summary>
    public static Task<int> UpdateUserAsync(int userId, AdminUserInput input)
    {
        bool changePassword = !string.IsNullOrEmpty(input.NewPassword);
        string sql = $"""
            UPDATE useraccount
            SET Username = @username,
                FirstName = @firstName,
                LastName = @lastName,
                Email = @email,
                Phone = @phone,
                IsActive = @isActive,
                RoleId = (SELECT r.RoleId FROM role AS r WHERE r.RoleName = @roleName){(changePassword ? ",\n    PasswordHash = @passwordHash" : string.Empty)}
            WHERE UserId = @userId;
            """;

        // The account and (for providers) its provider profile are saved together.
        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            int updated;
            await using (var command = Db.Command(connection, sql, transaction,
                ("@username", input.Username),
                ("@firstName", Truncate(input.FirstName.Trim(), 60)),
                ("@lastName", Truncate(input.LastName.Trim(), 60)),
                ("@email", NullIfEmpty(input.Email)),
                ("@phone", NullIfEmpty(input.Phone)),
                ("@isActive", input.IsActive ? 1 : 0),
                ("@roleName", StaffAuthService.ToDbRole(input.Role)),
                ("@passwordHash", changePassword ? PasswordService.Hash(input.NewPassword!) : null),
                ("@userId", userId)))
            {
                updated = await command.ExecuteNonQueryAsync();
            }

            // Keep a patient login's patient record in step with the account's name.
            await using (var syncPatient = Db.Command(connection,
                "UPDATE patient SET FirstName = @firstName, LastName = @lastName WHERE UserId = @userId;", transaction,
                ("@firstName", Truncate(input.FirstName.Trim(), 60)),
                ("@lastName", Truncate(input.LastName.Trim(), 60)),
                ("@userId", userId)))
            {
                await syncPatient.ExecuteNonQueryAsync();
            }

            if (updated > 0 && StaffAuthService.ToDbRole(input.Role) == "Provider")
            {
                var specialty = NullIfEmpty(input.Specialty);
                await using (var providerCommand = Db.Command(connection, """
                    INSERT INTO provider (UserId, Specialty, Phone, IsActive)
                    SELECT @userId, @specialty, @phone, 1
                    FROM DUAL
                    WHERE NOT EXISTS (SELECT 1 FROM provider WHERE UserId = @userId);
                    """, transaction, ("@userId", userId), ("@specialty", specialty), ("@phone", NullIfEmpty(input.Phone))))
                {
                    await providerCommand.ExecuteNonQueryAsync();
                }

                await using var specialtyCommand = Db.Command(connection,
                    "UPDATE provider SET Specialty = @specialty WHERE UserId = @userId;",
                    transaction, ("@specialty", specialty), ("@userId", userId));
                await specialtyCommand.ExecuteNonQueryAsync();
            }

            return updated;
        });
    }

    /// <summary>
    /// Removes the account's password (works for staff and patient accounts). At the next login the user
    /// enters only their username or email and is forced to create a new password.
    /// </summary>
    public static Task<int> ClearPasswordAsync(int userId)
    {
        return Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = '' WHERE UserId = @userId;",
            ("@userId", userId));
    }

    public static Task<int> SetPasswordAsync(int userId, string newPassword)
    {
        return Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = @passwordHash WHERE UserId = @userId;",
            ("@passwordHash", PasswordService.Hash(newPassword)),
            ("@userId", userId));
    }

    /// <summary>
    /// Records that reference the account and must be kept (appointments, visit history, invoices, payments).
    /// Returns a readable list, or null when the account can be deleted.
    /// </summary>
    public static async Task<string?> GetDeleteBlockersAsync(int userId)
    {
        await using var connection = await Db.OpenAsync();
        return await GetDeleteBlockersAsync(connection, null, userId);
    }

    private static async Task<string?> GetDeleteBlockersAsync(MySqlConnection connection, MySqlTransaction? transaction, int userId)
    {
        const string sql = """
            SELECT
              (SELECT COUNT(*) FROM appointment AS a
                 WHERE a.BookedByUserId = @userId
                    OR a.ProviderId IN (SELECT ProviderId FROM provider WHERE UserId = @userId)
                    OR a.PatientId IN (SELECT PatientId FROM patient WHERE UserId = @userId)) AS Appointments,
              (SELECT COUNT(*) FROM appointmenthistory WHERE ChangedByUserId = @userId) AS HistoryEntries,
              (SELECT COUNT(*) FROM invoice AS i
                 WHERE i.CreatedByUserId = @userId
                    OR i.VoidedByUserId = @userId
                    OR i.PatientId IN (SELECT PatientId FROM patient WHERE UserId = @userId)) AS Invoices,
              (SELECT COUNT(*) FROM payment WHERE ReceivedByUserId = @userId) AS Payments;
            """;
        await using var command = Db.Command(connection, sql, transaction, ("@userId", userId));
        await using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();
        var parts = new List<string>();
        void Add(string column, string label)
        {
            int n = reader.Int(column);
            if (n > 0) parts.Add($"{n} {label}");
        }
        Add("Appointments", "appointment(s)");
        Add("HistoryEntries", "appointment change(s)");
        Add("Invoices", "invoice(s)");
        Add("Payments", "payment(s)");
        return parts.Count > 0 ? string.Join(", ", parts) : null;
    }

    /// <summary>
    /// Permanently deletes an account and the rows that belong only to it, in one transaction:
    /// its activity log entries, provider profile (with weekly hours and time blocks) and, for patient
    /// logins, the patient record and medical profile. Refuses (InvalidOperationException) when the
    /// account is referenced by appointments, appointment history, invoices or payments.
    /// Returns false when the account no longer exists.
    /// </summary>
    public static Task<bool> DeleteUserAsync(int userId) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var lockUser = Db.Command(connection,
                "SELECT UserId FROM useraccount WHERE UserId = @userId FOR UPDATE;", transaction, ("@userId", userId)))
            {
                if (await lockUser.ExecuteScalarAsync() is null)
                    return false;
            }

            if (await GetDeleteBlockersAsync(connection, transaction, userId) is string blockers)
                throw new InvalidOperationException($"This account is linked to {blockers}, so it cannot be deleted.");

            string[] statements =
            {
                "DELETE FROM accesslog WHERE UserId = @userId OR PatientId IN (SELECT PatientId FROM patient WHERE UserId = @userId);",
                "DELETE FROM providertimeblock WHERE ProviderId IN (SELECT ProviderId FROM provider WHERE UserId = @userId);",
                "DELETE FROM provideravailability WHERE ProviderId IN (SELECT ProviderId FROM provider WHERE UserId = @userId);",
                "DELETE FROM provider WHERE UserId = @userId;",
                "DELETE FROM patientmedicalprofile WHERE PatientId IN (SELECT PatientId FROM patient WHERE UserId = @userId);",
                "DELETE FROM patient WHERE UserId = @userId;",
                "DELETE FROM useraccount WHERE UserId = @userId;"
            };
            foreach (var sql in statements)
            {
                await using var command = Db.Command(connection, sql, transaction, ("@userId", userId));
                await command.ExecuteNonQueryAsync();
            }

            return true;
        });

    public static Task<int> DeactivateUserAsync(int userId)
    {
        return Db.ExecuteAsync("UPDATE useraccount SET IsActive = 0 WHERE UserId = @userId;", ("@userId", userId));
    }

    /// <summary>Random temporary password (no easily confused characters).</summary>
    public static string GenerateTemporaryPassword(int length = 12)
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string all = upper + lower + digits;

        var chars = new char[length];
        chars[0] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
        chars[1] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
        chars[2] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
        for (int i = 3; i < length; i++)
        {
            chars[i] = all[RandomNumberGenerator.GetInt32(all.Length)];
        }

        RandomNumberGenerator.Shuffle(chars.AsSpan());
        return new string(chars);
    }

    // ---------------------------------------------------------------- Providers

    public static Task<List<AdminProviderRow>> GetProvidersAsync()
    {
        const string sql = """
            SELECT p.ProviderId, p.UserId, COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   ua.Username, p.Specialty, p.Phone, p.IsActive
            FROM provider AS p
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            ORDER BY p.ProviderId DESC;
            """;

        return Db.QueryAsync(sql, r => new AdminProviderRow(
            r.Int("ProviderId"),
            r.Int("UserId"),
            r.Str("ProviderName"),
            r.Str("Username"),
            r.Str("Specialty"),
            r.Str("Phone"),
            r.Bool("IsActive")));
    }

    /// <summary>Looks up the login account that a provider profile should link to.</summary>
    public static Task<AdminLinkedAccount?> FindAccountForProviderAsync(string username)
    {
        const string sql = """
            SELECT ua.UserId, r.RoleName, p.ProviderId
            FROM useraccount AS ua
            INNER JOIN role AS r ON r.RoleId = ua.RoleId
            LEFT JOIN provider AS p ON p.UserId = ua.UserId
            WHERE ua.Username = @username;
            """;

        return Db.QuerySingleAsync(sql, r => new AdminLinkedAccount(
            r.Int("UserId"),
            StaffAuthService.ToUiRole(r.Str("RoleName")),
            r.NullableInt("ProviderId")),
            ("@username", username));
    }

    /// <summary>Inserts (providerId null) or updates a provider and its account's full name. Returns the ProviderId.</summary>
    public static Task<int> SaveProviderAsync(int? providerId, AdminProviderInput input)
    {
        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            int id;
            if (providerId is int existingId)
            {
                await using var update = Db.Command(connection, """
                    UPDATE provider
                    SET UserId = @userId, Specialty = @specialty, Phone = @phone, IsActive = @isActive
                    WHERE ProviderId = @providerId;
                    """, transaction,
                    ("@userId", input.UserId),
                    ("@specialty", input.Specialty),
                    ("@phone", NullIfEmpty(input.Phone)),
                    ("@isActive", input.IsActive ? 1 : 0),
                    ("@providerId", existingId));
                await update.ExecuteNonQueryAsync();
                id = existingId;
            }
            else
            {
                await using var insert = Db.Command(connection, """
                    INSERT INTO provider (UserId, Specialty, Phone, IsActive)
                    VALUES (@userId, @specialty, @phone, @isActive);
                    """, transaction,
                    ("@userId", input.UserId),
                    ("@specialty", input.Specialty),
                    ("@phone", NullIfEmpty(input.Phone)),
                    ("@isActive", input.IsActive ? 1 : 0));
                await insert.ExecuteNonQueryAsync();
                id = checked((int)insert.LastInsertedId);
            }

            return id;
        });
    }

    public static Task<int> DeactivateProviderAsync(int providerId)
    {
        return Db.ExecuteAsync("UPDATE provider SET IsActive = 0 WHERE ProviderId = @providerId;", ("@providerId", providerId));
    }

    public static Task<List<AdminAvailabilityRow>> GetAvailabilityAsync(int providerId)
    {
        const string sql = """
            SELECT DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd
            FROM provideravailability
            WHERE ProviderId = @providerId AND DayOfWeek IS NOT NULL
            ORDER BY DayOfWeek, StartTime;
            """;

        return Db.QueryAsync(sql, r => new AdminAvailabilityRow(
            (DayOfWeek)r.Int("DayOfWeek"),
            r.Time("StartTime"),
            r.Time("EndTime"),
            r.Time("BreakStart"),
            r.Time("BreakEnd")),
            ("@providerId", providerId));
    }

    /// <summary>Replaces all weekly availability rows of a provider in one transaction.</summary>
    public static Task<int> ReplaceAvailabilityAsync(int providerId, IReadOnlyList<AdminAvailabilityRow> rows)
    {
        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var delete = Db.Command(connection,
                "DELETE FROM provideravailability WHERE ProviderId = @providerId;", transaction,
                ("@providerId", providerId)))
            {
                await delete.ExecuteNonQueryAsync();
            }

            foreach (var row in rows)
            {
                await using var insert = Db.Command(connection, """
                    INSERT INTO provideravailability (ProviderId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd)
                    VALUES (@providerId, @dayOfWeek, @startTime, @endTime, @breakStart, @breakEnd);
                    """, transaction,
                    ("@providerId", providerId),
                    ("@dayOfWeek", (int)row.Day),
                    ("@startTime", row.Start),
                    ("@endTime", row.End),
                    ("@breakStart", row.BreakStart),
                    ("@breakEnd", row.BreakEnd));
                await insert.ExecuteNonQueryAsync();
            }

            return rows.Count;
        });
    }

    /// <summary>Blocked time for a provider that has not ended yet (or has no end).</summary>
    public static Task<List<AdminTimeBlockRow>> GetTimeBlocksAsync(int providerId, DateTime since)
    {
        const string sql = """
            SELECT BlockId, StartDateTime, EndDateTime, Reason
            FROM providertimeblock
            WHERE ProviderId = @providerId AND (EndDateTime IS NULL OR EndDateTime >= @since)
            ORDER BY BlockId DESC;
            """;

        return Db.QueryAsync(sql, r => new AdminTimeBlockRow(
            r.Int("BlockId"),
            r.Date("StartDateTime"),
            r.Date("EndDateTime"),
            r.Str("Reason")),
            ("@providerId", providerId), ("@since", since));
    }

    public static async Task<int> AddTimeBlockAsync(int providerId, DateTime start, DateTime end, string reason)
    {
        var id = await Db.InsertAsync("""
            INSERT INTO providertimeblock (ProviderId, StartDateTime, EndDateTime, Reason)
            VALUES (@providerId, @start, @end, @reason);
            """,
            ("@providerId", providerId),
            ("@start", start),
            ("@end", end),
            ("@reason", NullIfEmpty(reason)));
        return checked((int)id);
    }

    public static Task<int> DeleteTimeBlockAsync(int providerId, int blockId)
    {
        return Db.ExecuteAsync(
            "DELETE FROM providertimeblock WHERE BlockId = @blockId AND ProviderId = @providerId;",
            ("@blockId", blockId), ("@providerId", providerId));
    }

    // ---------------------------------------------------------------- Reports

    public static Task<List<AdminProviderOption>> GetProviderOptionsAsync()
    {
        const string sql = """
            SELECT p.ProviderId, COALESCE(ua.FullName, ua.Username) AS ProviderName
            FROM provider AS p
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            ORDER BY ProviderName;
            """;

        return Db.QueryAsync(sql, r => new AdminProviderOption(r.Int("ProviderId"), r.Str("ProviderName")));
    }

    /// <param name="to">Exclusive upper bound.</param>
    public static Task<List<AdminReportAppointmentRow>> GetAppointmentsByProviderAsync(DateTime from, DateTime to, int? providerId)
    {
        const string sql = """
            SELECT COALESCE(ua.FullName, ua.Username) AS ProviderName,
                   COUNT(*) AS Total,
                   SUM(CASE WHEN s.StatusName = 'Completed' THEN 1 ELSE 0 END) AS Completed,
                   SUM(CASE WHEN s.StatusName = 'Cancelled' THEN 1 ELSE 0 END) AS Cancelled,
                   SUM(CASE WHEN s.StatusName = 'No Show' THEN 1 ELSE 0 END) AS NoShow
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            INNER JOIN provider AS p ON p.ProviderId = a.ProviderId
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            WHERE a.StartDateTime >= @from AND a.StartDateTime < @to
              AND (@providerId IS NULL OR a.ProviderId = @providerId)
            GROUP BY p.ProviderId, ua.FullName, ua.Username
            ORDER BY ProviderName;
            """;

        return Db.QueryAsync(sql, r => new AdminReportAppointmentRow(
            r.Str("ProviderName"),
            r.Int("Total"),
            r.Int("Completed"),
            r.Int("Cancelled"),
            r.Int("NoShow")),
            ("@from", from), ("@to", to), ("@providerId", providerId));
    }

    /// <summary>Cancelled + No Show appointments per weekday.</summary>
    public static async Task<Dictionary<DayOfWeek, int>> GetCancellationsByWeekdayAsync(DateTime from, DateTime to, int? providerId)
    {
        // MySQL DAYOFWEEK(): 1 = Sunday ... 7 = Saturday.
        const string sql = """
            SELECT DAYOFWEEK(a.StartDateTime) AS DayNo, COUNT(*) AS Total
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            WHERE s.StatusName IN ('Cancelled', 'No Show')
              AND a.StartDateTime >= @from AND a.StartDateTime < @to
              AND (@providerId IS NULL OR a.ProviderId = @providerId)
            GROUP BY DayNo;
            """;

        var rows = await Db.QueryAsync(sql, r => (Day: r.Int("DayNo"), Total: r.Int("Total")),
            ("@from", from), ("@to", to), ("@providerId", providerId));

        var result = Enum.GetValues<DayOfWeek>().ToDictionary(d => d, _ => 0);
        foreach (var (day, total) in rows)
        {
            if (day is >= 1 and <= 7)
            {
                result[(DayOfWeek)(day - 1)] = total;
            }
        }
        return result;
    }

    /// <summary>
    /// Invoices per invoice day. Billed = SUM(Quantity * UnitPrice); Collected = payments recorded against those invoices.
    /// With a provider filter only invoices linked to that provider's appointments are counted.
    /// Voided invoices are excluded.
    /// </summary>
    public static Task<List<AdminReportBillingRow>> GetBillingByDayAsync(DateTime from, DateTime to, int? providerId)
    {
        const string sql = """
            SELECT DATE(i.InvoiceDate) AS InvoiceDay,
                   COUNT(*) AS Invoices,
                   COALESCE(SUM(items.Billed), 0) AS Billed,
                   COALESCE(SUM(paid.Collected), 0) AS Collected
            FROM invoice AS i
            LEFT JOIN (
                SELECT InvoiceId, SUM(COALESCE(Quantity, 1) * COALESCE(UnitPrice, 0)) AS Billed
                FROM invoiceitem
                GROUP BY InvoiceId
            ) AS items ON items.InvoiceId = i.InvoiceId
            LEFT JOIN (
                SELECT InvoiceId, SUM(COALESCE(Amount, 0)) AS Collected
                FROM payment
                GROUP BY InvoiceId
            ) AS paid ON paid.InvoiceId = i.InvoiceId
            LEFT JOIN appointment AS a ON a.AppointmentId = i.AppointmentId
            WHERE i.InvoiceDate >= @from AND i.InvoiceDate < @to
              AND i.VoidedAt IS NULL
              AND (@providerId IS NULL OR a.ProviderId = @providerId)
            GROUP BY InvoiceDay
            ORDER BY InvoiceDay;
            """;

        return Db.QueryAsync(sql, r => new AdminReportBillingRow(
            r.Date("InvoiceDay") ?? DateTime.MinValue,
            r.Int("Invoices"),
            r.Dec("Billed"),
            r.Dec("Collected")),
            ("@from", from), ("@to", to), ("@providerId", providerId));
    }

    /// <summary>Visits per patient: completed appointments or appointments with a visit record.</summary>
    public static Task<List<AdminReportVisitRow>> GetVisitsByPatientAsync(DateTime from, DateTime to, int? providerId)
    {
        const string sql = """
            SELECT COALESCE(NULLIF(CONCAT_WS(' ', pt.FirstName, pt.LastName), ''), pt.PatientNumber) AS PatientName,
                   COUNT(*) AS Visits,
                   MAX(a.StartDateTime) AS LastVisit
            FROM appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            INNER JOIN patient AS pt ON pt.PatientId = a.PatientId
            LEFT JOIN visitrecord AS v ON v.AppointmentId = a.AppointmentId
            WHERE (s.StatusName = 'Completed' OR v.VisitId IS NOT NULL)
              AND a.StartDateTime >= @from AND a.StartDateTime < @to
              AND (@providerId IS NULL OR a.ProviderId = @providerId)
            GROUP BY pt.PatientId, pt.FirstName, pt.LastName, pt.PatientNumber
            ORDER BY Visits DESC, PatientName;
            """;

        return Db.QueryAsync(sql, r => new AdminReportVisitRow(
            r.Str("PatientName"),
            r.Int("Visits"),
            r.Date("LastVisit")),
            ("@from", from), ("@to", to), ("@providerId", providerId));
    }

    private static object? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static object? Truncate(string value, int max) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Length <= max ? value : value[..max];
}
