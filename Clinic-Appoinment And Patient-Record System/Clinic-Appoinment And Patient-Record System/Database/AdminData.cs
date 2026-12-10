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
    string Role,
    string Email,
    string Phone,
    bool IsActive,
    DateTime? LastLogin,
    bool HasProviderProfile);

public sealed record AdminUserInput(string Username, string FullName, string Role, string Email, string Phone, bool IsActive, string? NewPassword);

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

/// <summary>All SQL used by the administrator screens (dashboard, users, providers, reports).</summary>
public static class AdminData
{
    public const int MinimumPasswordLength = 8;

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
    public static async Task TryLogAsync(string action)
    {
        if (UserSession.CurrentUserId is not int userId)
        {
            return;
        }

        try
        {
            await Db.ExecuteAsync(
                "INSERT INTO accesslog (UserId, Action, LoggedAt) VALUES (@userId, @action, NOW());",
                ("@userId", userId),
                ("@action", action.Length > 30 ? action[..30] : action));
        }
        catch (MySqlException)
        {
            // Audit logging is best-effort.
        }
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
            SELECT ua.UserId, ua.Username, ua.FullName, ua.Email, ua.Phone, ua.IsActive, r.RoleName,
                   (SELECT MAX(al.LoggedAt) FROM accesslog AS al WHERE al.UserId = ua.UserId) AS LastLogin,
                   (SELECT COUNT(*) FROM provider AS p WHERE p.UserId = ua.UserId) AS ProviderCount
            FROM useraccount AS ua
            INNER JOIN role AS r ON r.RoleId = ua.RoleId
            ORDER BY ua.Username;
            """;

        return Db.QueryAsync(sql, r => new AdminUserRow(
            r.Int("UserId"),
            r.Str("Username"),
            r.Str("FullName"),
            StaffAuthService.ToUiRole(r.Str("RoleName")),
            r.Str("Email"),
            r.Str("Phone"),
            r.Bool("IsActive"),
            r.Date("LastLogin"),
            r.Int("ProviderCount") > 0));
    }

    public static async Task<bool> UsernameExistsAsync(string username, int? exceptUserId)
    {
        var count = await Db.ScalarAsync(
            "SELECT COUNT(*) FROM useraccount WHERE Username = @username AND UserId <> @exceptUserId;",
            ("@username", username),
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

    /// <summary>Removes the account's password so the user must create a new one at next login.</summary>
    public static Task<int> ClearPasswordAsync(int userId)
    {
        return Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = '' WHERE UserId = @userId;",
            ("@userId", userId));
    }

    private static Task<int> InsertUserAsync(AdminUserInput input, string passwordHash)
    {
        const string sql = """
            INSERT INTO useraccount (RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt)
            SELECT RoleId, @username, @passwordHash, @fullName, @email, @phone, @isActive, NOW()
            FROM role
            WHERE RoleName = @roleName;
            """;

        return Db.InTransactionAsync(async (connection, transaction) =>
        {
            long id;
            await using (var command = Db.Command(connection, sql, transaction,
                ("@username", input.Username),
                ("@passwordHash", passwordHash),
                ("@fullName", input.FullName),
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
                    "INSERT INTO provider (UserId, Specialty, Phone, IsActive) VALUES (@userId, NULL, @phone, 1);",
                    transaction, ("@userId", id), ("@phone", NullIfEmpty(input.Phone)));
                await providerCommand.ExecuteNonQueryAsync();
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
                FullName = @fullName,
                Email = @email,
                Phone = @phone,
                IsActive = @isActive,
                RoleId = (SELECT r.RoleId FROM role AS r WHERE r.RoleName = @roleName){(changePassword ? ",\n    PasswordHash = @passwordHash" : string.Empty)}
            WHERE UserId = @userId;
            """;

        return Db.ExecuteAsync(sql,
            ("@username", input.Username),
            ("@fullName", input.FullName),
            ("@email", NullIfEmpty(input.Email)),
            ("@phone", NullIfEmpty(input.Phone)),
            ("@isActive", input.IsActive ? 1 : 0),
            ("@roleName", StaffAuthService.ToDbRole(input.Role)),
            ("@passwordHash", changePassword ? PasswordService.Hash(input.NewPassword!) : null),
            ("@userId", userId));
    }

    public static Task<int> SetPasswordAsync(int userId, string newPassword)
    {
        return Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = @passwordHash WHERE UserId = @userId;",
            ("@passwordHash", PasswordService.Hash(newPassword)),
            ("@userId", userId));
    }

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
            ORDER BY ProviderName;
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

            await using var rename = Db.Command(connection,
                "UPDATE useraccount SET FullName = @fullName WHERE UserId = @userId;", transaction,
                ("@fullName", input.Name),
                ("@userId", input.UserId));
            await rename.ExecuteNonQueryAsync();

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
            ORDER BY StartDateTime;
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
                SELECT InvoiceId, SUM(COALESCE(Quantity, 0) * COALESCE(UnitPrice, 0)) AS Billed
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
}
