using System.Configuration;
using System.Globalization;
using Microsoft.Data.SqlClient;
using MySqlConnector;

internal static class Program
{
    private const string MissingText = "NOT PROVIDED";
    private static readonly DateTime MissingDateOfBirth = new(1900, 1, 1);

    private sealed record ExceptionRow(string TableName, string SourceId, string Reason);
    private sealed record AppointmentTarget(int AppointmentId, int PatientId);
    private sealed record VisitTarget(int VisitId, int AppointmentId, int PatientId);

    private static async Task<int> Main(string[] args)
    {
        var inspectSource = args.Contains("--inspect-source", StringComparer.OrdinalIgnoreCase);
        if (!inspectSource && !args.Contains("--execute", StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine("This tool copies clinic_app data to ClinicDB. Source data is not modified.");
            Console.WriteLine("Set CLINIC_MYSQL_SOURCE to the MySQL source connection string, then run with --execute.");
            Console.WriteLine("Use --inspect-source to list source table names without migrating data.");
            return 2;
        }

        var sourceConnectionString = Environment.GetEnvironmentVariable("CLINIC_MYSQL_SOURCE");
        var targetConnectionString = ConfigurationManager.ConnectionStrings["SQLServerConnection"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(sourceConnectionString) || string.IsNullOrWhiteSpace(targetConnectionString))
        {
            if (string.IsNullOrWhiteSpace(sourceConnectionString))
            {
                Console.Error.WriteLine("Set CLINIC_MYSQL_SOURCE in the environment.");
                return 2;
            }
            if (!inspectSource) Console.Error.WriteLine("Configure SQLServerConnection in App.config.");
            if (!inspectSource) return 2;
        }

        if (inspectSource)
        {
            await using var source = new MySqlConnection(sourceConnectionString);
            await source.OpenAsync();
            await using var command = new MySqlCommand("SHOW TABLES;", source);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync()) Console.WriteLine(reader.GetString(0));
            return 0;
        }

        if (string.IsNullOrWhiteSpace(targetConnectionString))
        {
            Console.Error.WriteLine("Configure SQLServerConnection in App.config.");
            return 2;
        }

        var exceptions = new List<ExceptionRow>();
        var reportDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClinicDBMigrator");
        Directory.CreateDirectory(reportDirectory);
        var reportPath = Path.Combine(reportDirectory, $"MigrationExceptions_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        try
        {
            await using var source = new MySqlConnection(sourceConnectionString);
            await using var target = new SqlConnection(targetConnectionString);
            await source.OpenAsync();
            await target.OpenAsync();

            var sourcePatients = await ReadRowsAsync(source, "SELECT id, patient_code, first_name, last_name, date_of_birth, phone, email, address, password_hash, is_active, created_at FROM patients ORDER BY id;");
            var sourceAppointments = await ReadRowsAsync(source, "SELECT id, patient_id, patient_name, provider, appointment_type, appointment_date, appointment_time, reason, status, cancellation_reason, created_at FROM appointments ORDER BY id;");
            var sourceVisits = await ReadRowsAsync(source, "SELECT id, appointment_id, patient_id, provider, visit_date, status, completed_at FROM visits ORDER BY id;");
            var sourceVisitNotes = await ReadRowsAsync(source, "SELECT visit_id, chief_complaint, observations, diagnosis, treatment_plan, notes FROM visit_notes;");
            var sourceInvoices = await ReadRowsAsync(source, "SELECT id, visit_id, invoice_number, status, invoice_date FROM invoices ORDER BY id;");
            var sourceInvoiceItems = await ReadRowsAsync(source, "SELECT id, invoice_id, description, quantity, unit_price FROM invoice_items ORDER BY id;");
            var sourcePayments = await ReadRowsAsync(source, "SELECT id, invoice_id, amount, payment_date, method FROM payments ORDER BY id;");

            using var transaction = target.BeginTransaction();
            if (await SettingExistsAsync(target, transaction, "LegacyMySQLMigrationComplete"))
            {
                transaction.Rollback();
                Console.Error.WriteLine("ClinicDB already has a LegacyMySQLMigrationComplete marker; refusing to duplicate a prior migration.");
                return 3;
            }

            var roleId = await GetRequiredIdAsync(target, transaction, "SELECT RoleId FROM dbo.Role WHERE RoleName = 'Patient';", "Patient role");
            var providers = await LoadProviderMapAsync(target, transaction);
            var appointmentTypes = await LoadAppointmentTypeMapAsync(target, transaction);
            var appointmentStatuses = await LoadStatusMapAsync(target, transaction);
            var patientIds = new Dictionary<long, int>();
            var appointmentIds = new Dictionary<long, AppointmentTarget>();
            var visitIds = new Dictionary<long, VisitTarget>();
            var invoiceIds = new Dictionary<long, int>();
            var invoiceStatusRows = new List<(long SourceId, string Status)>();

            foreach (var row in sourcePatients)
            {
                var sourceId = Long(row, "id").ToString(CultureInfo.InvariantCulture);
                var patientNumber = Text(row, "patient_code");
                var firstName = Text(row, "first_name");
                var lastName = Text(row, "last_name");
                if (string.IsNullOrWhiteSpace(patientNumber) || patientNumber.Length > 20 ||
                    string.IsNullOrWhiteSpace(firstName) || firstName.Length > 60 ||
                    string.IsNullOrWhiteSpace(lastName) || lastName.Length > 60)
                {
                    exceptions.Add(new("patients", sourceId, "Required patient number/name is empty or exceeds ClinicDB column length; row skipped."));
                    continue;
                }

                if (await PatientNumberExistsAsync(target, transaction, patientNumber))
                {
                    exceptions.Add(new("patients", sourceId, "PatientNumber already exists in ClinicDB; row skipped to avoid attaching legacy data to an unrelated record."));
                    continue;
                }

                var dateOfBirth = NullableDate(row, "date_of_birth");
                var phone = Text(row, "phone");
                var emergencyName = MissingText;
                var emergencyPhone = MissingText;
                var address = Text(row, "address");
                var email = Text(row, "email");
                if (dateOfBirth is null)
                {
                    dateOfBirth = MissingDateOfBirth;
                    exceptions.Add(new("patients", sourceId, "DateOfBirth missing; 1900-01-01 placeholder inserted for review."));
                }
                if (string.IsNullOrWhiteSpace(phone) || phone.Length > 20)
                {
                    phone = MissingText;
                    exceptions.Add(new("patients", sourceId, "Phone missing or too long; NOT PROVIDED placeholder inserted for review."));
                }
                exceptions.Add(new("patients", sourceId, "Emergency contact is absent from the source schema; NOT PROVIDED placeholders inserted for review."));
                if (!string.IsNullOrWhiteSpace(address))
                    exceptions.Add(new("patients", sourceId, "Legacy address has no ClinicDB destination column; source record left intact."));

                int? userId = null;
                var passwordHash = Text(row, "password_hash");
                var userName = string.IsNullOrWhiteSpace(email) || email.Length > 100 ? patientNumber : email;
                var accountEmail = string.IsNullOrWhiteSpace(email) || email.Length > 100 ? null : email;
                var fullName = $"{firstName} {lastName}";
                if (!string.IsNullOrWhiteSpace(passwordHash) && fullName.Length <= 100 && userName.Length <= 50 &&
                    !await UserNameExistsAsync(target, transaction, userName))
                {
                    userId = await InsertUserAsync(target, transaction, roleId, userName, passwordHash, fullName,
                        accountEmail, phone, Bool(row, "is_active"), Date(row, "created_at"));
                }
                else if (!string.IsNullOrWhiteSpace(passwordHash))
                {
                    exceptions.Add(new("patients", sourceId, "Portal account not created because its username/full name is too long or already exists; patient row will have no UserId."));
                }

                var patientId = await InsertPatientAsync(target, transaction, patientNumber, userId, firstName, lastName,
                    dateOfBirth.Value, phone, accountEmail, emergencyName, emergencyPhone, Bool(row, "is_active"));
                await InsertProfileAsync(target, transaction, patientId);
                patientIds[Long(row, "id")] = patientId;
            }

            foreach (var row in sourceAppointments)
            {
                var sourceId = Long(row, "id");
                if (NullableLong(row, "patient_id") is not { } sourcePatientId || !patientIds.TryGetValue(sourcePatientId, out var patientId))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), "Patient is missing, incomplete, or unmapped; appointment skipped."));
                    continue;
                }

                var providerName = Text(row, "provider");
                var typeName = Text(row, "appointment_type");
                if (!providers.TryGetValue(providerName, out var providerId))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), $"Provider '{providerName}' has no exact match in ClinicDB; appointment skipped."));
                    continue;
                }
                if (!appointmentTypes.TryGetValue(typeName, out var appointmentType))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), $"Appointment type '{typeName}' has no exact match in ClinicDB; appointment skipped."));
                    continue;
                }

                var statusName = MapAppointmentStatus(Text(row, "status"));
                if (statusName is null || !appointmentStatuses.TryGetValue(statusName, out var statusId))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), "Appointment status has no ClinicDB mapping; appointment skipped."));
                    continue;
                }
                var date = Date(row, "appointment_date").Date;
                if (!DateTime.TryParse(Text(row, "appointment_time"), CultureInfo.CurrentCulture, DateTimeStyles.None, out var time))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), "Appointment time could not be parsed; appointment skipped."));
                    continue;
                }
                var start = date.Add(time.TimeOfDay);
                var end = start.AddMinutes(appointmentType.DurationMinutes);
                var reason = Text(row, "reason");
                var cancellationReason = Text(row, "cancellation_reason");
                if (reason.Length > 300 || cancellationReason.Length > 300)
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), "Reason or cancellation reason exceeds ClinicDB's 300-character limit; appointment skipped."));
                    continue;
                }
                if (await HasProviderOverlapAsync(target, transaction, providerId, start, end, statusId, appointmentStatuses))
                {
                    exceptions.Add(new("appointments", sourceId.ToString(CultureInfo.InvariantCulture), "Appointment overlaps an existing active appointment for the provider; appointment skipped."));
                    continue;
                }

                var targetId = await InsertAppointmentAsync(target, transaction, patientId, providerId, appointmentType.Id,
                    statusId, start, end, reason, string.IsNullOrWhiteSpace(cancellationReason) ? null : cancellationReason,
                    NullableDate(row, "created_at"));
                appointmentIds[sourceId] = new(targetId, patientId);
            }

            var notesByVisit = sourceVisitNotes.ToDictionary(row => Long(row, "visit_id"));
            foreach (var row in sourceVisits)
            {
                var sourceVisitId = Long(row, "id");
                var sourceAppointmentId = Long(row, "appointment_id");
                if (!appointmentIds.TryGetValue(sourceAppointmentId, out var appointment))
                {
                    exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Related appointment was not migrated; visit skipped."));
                    continue;
                }

                notesByVisit.TryGetValue(sourceVisitId, out var note);
                var complaint = note is null ? null : Text(note, "chief_complaint");
                if (string.IsNullOrWhiteSpace(complaint))
                {
                    complaint = "NOT RECORDED";
                    exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Chief complaint missing; NOT RECORDED placeholder inserted for review."));
                }
                var observations = note is null ? null : Text(note, "observations");
                var treatment = note is null ? null : Text(note, "treatment_plan");
                if (complaint.Length > 300 || observations?.Length > 2000 || treatment?.Length > 2000)
                {
                    exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Visit note exceeds ClinicDB column length; visit skipped."));
                    continue;
                }

                var legacyStatus = Text(row, "status");
                var complete = string.Equals(legacyStatus, "Completed", StringComparison.OrdinalIgnoreCase);
                if (!complete)
                    exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), $"Visit status '{legacyStatus}' is not stored in VisitRecord; IsComplete set to 0."));
                if (note is not null && !string.IsNullOrWhiteSpace(Text(note, "notes")))
                    exceptions.Add(new("visit_notes", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Legacy free-form Notes has no ClinicDB destination column; source record left intact."));
                var legacyVisitPatientId = NullableLong(row, "patient_id");
                if (legacyVisitPatientId is null || !patientIds.TryGetValue(legacyVisitPatientId.Value, out var mappedPatientId) || mappedPatientId != appointment.PatientId)
                {
                    exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Visit patient is missing or differs from its appointment; the appointment's patient is used."));
                }

                var targetVisitId = await InsertVisitAsync(target, transaction, appointment.AppointmentId, complaint,
                    observations, treatment, complete, NullableDate(row, "completed_at"));
                visitIds[sourceVisitId] = new(targetVisitId, appointment.AppointmentId, appointment.PatientId);
                if (note is not null && !string.IsNullOrWhiteSpace(Text(note, "diagnosis")))
                {
                    var diagnosis = Text(note, "diagnosis");
                    if (diagnosis.Length <= 300)
                        await InsertDiagnosisAsync(target, transaction, targetVisitId, diagnosis);
                    else
                        exceptions.Add(new("visit_notes", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Diagnosis exceeds ClinicDB's 300-character limit; diagnosis skipped."));
                }
                exceptions.Add(new("visits", sourceVisitId.ToString(CultureInfo.InvariantCulture), "Legacy VisitDate is not represented in ClinicDB VisitRecord; source value remains in MySQL."));
            }

            foreach (var row in sourceInvoices)
            {
                var sourceId = Long(row, "id");
                var sourceVisitId = Long(row, "visit_id");
                var invoiceNumber = Text(row, "invoice_number");
                if (!visitIds.TryGetValue(sourceVisitId, out var visit) || invoiceNumber.Length > 20)
                {
                    exceptions.Add(new("invoices", sourceId.ToString(CultureInfo.InvariantCulture), "Related visit is unmapped or invoice number exceeds 20 characters; invoice skipped."));
                    continue;
                }
                if (await InvoiceNumberExistsAsync(target, transaction, invoiceNumber))
                {
                    exceptions.Add(new("invoices", sourceId.ToString(CultureInfo.InvariantCulture), "InvoiceNumber already exists in ClinicDB; invoice skipped."));
                    continue;
                }
                invoiceIds[sourceId] = await InsertInvoiceAsync(target, transaction, invoiceNumber, visit.PatientId,
                    visit.AppointmentId, Date(row, "invoice_date"));
                invoiceStatusRows.Add((sourceId, Text(row, "status")));
            }

            foreach (var row in sourceInvoiceItems)
            {
                var sourceId = Long(row, "id");
                if (!invoiceIds.TryGetValue(Long(row, "invoice_id"), out var invoiceId))
                {
                    exceptions.Add(new("invoice_items", sourceId.ToString(CultureInfo.InvariantCulture), "Related invoice was not migrated; item skipped."));
                    continue;
                }
                var quantity = Decimal(row, "quantity");
                var price = Decimal(row, "unit_price");
                var description = Text(row, "description");
                if (quantity <= 0 || quantity != decimal.Truncate(quantity) || quantity > int.MaxValue ||
                    price < 0 || price > 99999999.99m || description.Length > 200)
                {
                    exceptions.Add(new("invoice_items", sourceId.ToString(CultureInfo.InvariantCulture), "Quantity, unit price, or description does not fit ClinicDB constraints; item skipped."));
                    continue;
                }
                await InsertInvoiceItemAsync(target, transaction, invoiceId, description, (int)quantity, price);
            }

            foreach (var row in sourcePayments)
            {
                var sourceId = Long(row, "id");
                if (!invoiceIds.TryGetValue(Long(row, "invoice_id"), out var invoiceId))
                {
                    exceptions.Add(new("payments", sourceId.ToString(CultureInfo.InvariantCulture), "Related invoice was not migrated; payment skipped."));
                    continue;
                }
                var method = Text(row, "method") switch
                {
                    "Cash" => "Cash",
                    "Card" => "Credit/Debit Card",
                    _ => null
                };
                var amount = Decimal(row, "amount");
                if (method is null || amount <= 0 || amount > 99999999.99m)
                {
                    exceptions.Add(new("payments", sourceId.ToString(CultureInfo.InvariantCulture), "Payment method or amount does not fit ClinicDB; payment skipped."));
                    continue;
                }
                await InsertPaymentAsync(target, transaction, invoiceId, amount, method, Date(row, "payment_date"));
            }

            foreach (var invoice in invoiceStatusRows)
                exceptions.Add(new("invoices", invoice.SourceId.ToString(CultureInfo.InvariantCulture), $"Legacy status '{invoice.Status}' is not stored; vw_InvoiceSummary derives payment status from imported items and payments."));

            await InsertSettingAsync(target, transaction, "LegacyMySQLMigrationComplete", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            await transaction.CommitAsync();
            await WriteReportAsync(reportPath, exceptions);
            Console.WriteLine($"Migration completed. Exceptions: {exceptions.Count}. Report: {reportPath}");
            return 0;
        }
        catch (Exception ex)
        {
            exceptions.Add(new("migration", "", $"Migration rolled back: {ex.GetType().Name}: {ex.Message}"));
            await WriteReportAsync(reportPath, exceptions);
            Console.Error.WriteLine($"Migration failed; ClinicDB transaction was rolled back. Report: {reportPath}");
            return 1;
        }
    }

    private static async Task<List<Dictionary<string, object?>>> ReadRowsAsync(MySqlConnection connection, string sql)
    {
        var rows = new List<Dictionary<string, object?>>();
        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
            rows.Add(row);
        }
        return rows;
    }

    private static string Text(Dictionary<string, object?> row, string name) => row[name] is null ? string.Empty : Convert.ToString(row[name], CultureInfo.InvariantCulture) ?? string.Empty;
    private static long Long(Dictionary<string, object?> row, string name) => Convert.ToInt64(row[name], CultureInfo.InvariantCulture);
    private static long? NullableLong(Dictionary<string, object?> row, string name) => row[name] is null ? null : Long(row, name);
    private static DateTime Date(Dictionary<string, object?> row, string name) => Convert.ToDateTime(row[name], CultureInfo.InvariantCulture);
    private static DateTime? NullableDate(Dictionary<string, object?> row, string name) => row[name] is null ? null : Date(row, name);
    private static decimal Decimal(Dictionary<string, object?> row, string name) => Convert.ToDecimal(row[name], CultureInfo.InvariantCulture);
    private static bool Bool(Dictionary<string, object?> row, string name) => Convert.ToBoolean(row[name], CultureInfo.InvariantCulture);

    private static async Task<bool> SettingExistsAsync(SqlConnection connection, SqlTransaction transaction, string key)
    {
        await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.ClinicSetting WHERE SettingKey = @key;", connection, transaction);
        command.Parameters.AddWithValue("@key", key);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    private static async Task<int> GetRequiredIdAsync(SqlConnection connection, SqlTransaction transaction, string sql, string description)
    {
        await using var command = new SqlCommand(sql, connection, transaction);
        return await command.ExecuteScalarAsync() is int id ? id : throw new InvalidOperationException($"ClinicDB is missing {description}; run database/ClinicDB.sql first.");
    }

    private static async Task<Dictionary<string, int>> LoadProviderMapAsync(SqlConnection connection, SqlTransaction transaction)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        var ambiguous = new HashSet<string>(StringComparer.Ordinal);
        const string sql = "SELECT p.ProviderId, ua.FullName FROM dbo.Provider AS p INNER JOIN dbo.UserAccount AS ua ON ua.UserId = p.UserId WHERE p.IsActive = 1 AND ua.IsActive = 1;";
        await using var command = new SqlCommand(sql, connection, transaction);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var name = reader.GetString(1);
            if (!result.TryAdd(name, reader.GetInt32(0))) ambiguous.Add(name);
        }
        foreach (var name in ambiguous) result.Remove(name);
        return result;
    }

    private static async Task<Dictionary<string, (int Id, int DurationMinutes)>> LoadAppointmentTypeMapAsync(SqlConnection connection, SqlTransaction transaction)
    {
        var result = new Dictionary<string, (int, int)>(StringComparer.Ordinal);
        const string sql = "SELECT AppointmentTypeId, TypeName, DurationMinutes FROM dbo.AppointmentType WHERE IsActive = 1;";
        await using var command = new SqlCommand(sql, connection, transaction);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result[reader.GetString(1)] = (reader.GetInt32(0), reader.GetInt32(2));
        return result;
    }

    private static async Task<Dictionary<string, int>> LoadStatusMapAsync(SqlConnection connection, SqlTransaction transaction)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        await using var command = new SqlCommand("SELECT StatusId, StatusName FROM dbo.AppointmentStatus;", connection, transaction);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result[reader.GetString(1)] = reader.GetInt32(0);
        return result;
    }

    private static string? MapAppointmentStatus(string source) => source switch
    {
        "Requested" => "Requested",
        "Approved" => "Confirmed",
        "Scheduled" => "Confirmed",
        "Checked in" => "Checked In",
        "Completed" => "Completed",
        "Cancelled" => "Cancelled",
        "No-show" => "No Show",
        _ => null
    };

    private static async Task<bool> PatientNumberExistsAsync(SqlConnection c, SqlTransaction t, string value) => await ExistsAsync(c, t, "SELECT COUNT(*) FROM dbo.Patient WHERE PatientNumber = @value;", value);
    private static async Task<bool> UserNameExistsAsync(SqlConnection c, SqlTransaction t, string value) => await ExistsAsync(c, t, "SELECT COUNT(*) FROM dbo.UserAccount WHERE Username = @value;", value);
    private static async Task<bool> InvoiceNumberExistsAsync(SqlConnection c, SqlTransaction t, string value) => await ExistsAsync(c, t, "SELECT COUNT(*) FROM dbo.Invoice WHERE InvoiceNumber = @value;", value);

    private static async Task<bool> ExistsAsync(SqlConnection c, SqlTransaction t, string sql, string value)
    {
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@value", value);
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    private static async Task<int> InsertUserAsync(SqlConnection c, SqlTransaction t, int roleId, string username, string hash, string fullName, string? email, string phone, bool active, DateTime createdAt)
    {
        const string sql = "INSERT INTO dbo.UserAccount (RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive, CreatedAt) OUTPUT INSERTED.UserId VALUES (@role, @username, @hash, @name, @email, @phone, @active, @created);";
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@role", roleId);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@hash", hash);
        command.Parameters.AddWithValue("@name", fullName);
        command.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);
        command.Parameters.AddWithValue("@phone", phone);
        command.Parameters.AddWithValue("@active", active);
        command.Parameters.AddWithValue("@created", createdAt);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task<int> InsertPatientAsync(SqlConnection c, SqlTransaction t, string number, int? userId, string first, string last, DateTime dob, string phone, string? email, string emergencyName, string emergencyPhone, bool active)
    {
        const string sql = "INSERT INTO dbo.Patient (PatientNumber, UserId, FirstName, LastName, DateOfBirth, Phone, Email, EmergencyContactName, EmergencyContactPhone, IsActive) OUTPUT INSERTED.PatientId VALUES (@number, @user, @first, @last, @dob, @phone, @email, @emergency_name, @emergency_phone, @active);";
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@number", number);
        command.Parameters.AddWithValue("@user", (object?)userId ?? DBNull.Value);
        command.Parameters.AddWithValue("@first", first);
        command.Parameters.AddWithValue("@last", last);
        command.Parameters.AddWithValue("@dob", dob.Date);
        command.Parameters.AddWithValue("@phone", phone);
        command.Parameters.AddWithValue("@email", (object?)email ?? DBNull.Value);
        command.Parameters.AddWithValue("@emergency_name", emergencyName);
        command.Parameters.AddWithValue("@emergency_phone", emergencyPhone);
        command.Parameters.AddWithValue("@active", active);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task InsertProfileAsync(SqlConnection c, SqlTransaction t, int patientId)
    {
        await using var command = new SqlCommand("INSERT INTO dbo.PatientMedicalProfile (PatientId) VALUES (@id);", c, t);
        command.Parameters.AddWithValue("@id", patientId);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<bool> HasProviderOverlapAsync(SqlConnection c, SqlTransaction t, int providerId, DateTime start, DateTime end, int statusId, Dictionary<string, int> statuses)
    {
        var excludedIds = statuses.Where(x => x.Key is "Cancelled" or "No Show").Select(x => x.Value).ToArray();
        await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Appointment WHERE ProviderId = @provider AND StartDateTime < @end AND EndDateTime > @start AND StatusId NOT IN (@cancelled, @no_show);", c, t);
        command.Parameters.AddWithValue("@provider", providerId);
        command.Parameters.AddWithValue("@start", start);
        command.Parameters.AddWithValue("@end", end);
        command.Parameters.AddWithValue("@cancelled", excludedIds[0]);
        command.Parameters.AddWithValue("@no_show", excludedIds[1]);
        if (excludedIds.Contains(statusId)) return false;
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    private static async Task<int> InsertAppointmentAsync(SqlConnection c, SqlTransaction t, int patientId, int providerId, int typeId, int statusId, DateTime start, DateTime end, string reason, string? cancellationReason, DateTime? createdAt)
    {
        const string sql = "INSERT INTO dbo.Appointment (PatientId, ProviderId, AppointmentTypeId, StatusId, BookedByUserId, StartDateTime, EndDateTime, ReasonForVisit, CancellationReason, CreatedAt) OUTPUT INSERTED.AppointmentId VALUES (@patient, @provider, @type, @status, NULL, @start, @end, @reason, @cancellation, @created);";
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@patient", patientId);
        command.Parameters.AddWithValue("@provider", providerId);
        command.Parameters.AddWithValue("@type", typeId);
        command.Parameters.AddWithValue("@status", statusId);
        command.Parameters.AddWithValue("@start", start);
        command.Parameters.AddWithValue("@end", end);
        command.Parameters.AddWithValue("@reason", reason);
        command.Parameters.AddWithValue("@cancellation", (object?)cancellationReason ?? DBNull.Value);
        command.Parameters.AddWithValue("@created", (object?)createdAt ?? DateTime.Now);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task<int> InsertVisitAsync(SqlConnection c, SqlTransaction t, int appointmentId, string complaint, string? observations, string? treatment, bool complete, DateTime? completedAt)
    {
        const string sql = "INSERT INTO dbo.VisitRecord (AppointmentId, ChiefComplaint, Observations, TreatmentPlan, IsComplete, CompletedAt) OUTPUT INSERTED.VisitId VALUES (@appointment, @complaint, @observations, @treatment, @complete, @completed);";
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@appointment", appointmentId);
        command.Parameters.AddWithValue("@complaint", complaint);
        command.Parameters.AddWithValue("@observations", (object?)observations ?? DBNull.Value);
        command.Parameters.AddWithValue("@treatment", (object?)treatment ?? DBNull.Value);
        command.Parameters.AddWithValue("@complete", complete);
        command.Parameters.AddWithValue("@completed", (object?)completedAt ?? DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task InsertDiagnosisAsync(SqlConnection c, SqlTransaction t, int visitId, string description)
    {
        await using var command = new SqlCommand("INSERT INTO dbo.Diagnosis (VisitId, Description) VALUES (@visit, @description);", c, t);
        command.Parameters.AddWithValue("@visit", visitId);
        command.Parameters.AddWithValue("@description", description);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<int> InsertInvoiceAsync(SqlConnection c, SqlTransaction t, string number, int patientId, int appointmentId, DateTime date)
    {
        const string sql = "INSERT INTO dbo.Invoice (InvoiceNumber, PatientId, AppointmentId, InvoiceDate) OUTPUT INSERTED.InvoiceId VALUES (@number, @patient, @appointment, @date);";
        await using var command = new SqlCommand(sql, c, t);
        command.Parameters.AddWithValue("@number", number);
        command.Parameters.AddWithValue("@patient", patientId);
        command.Parameters.AddWithValue("@appointment", appointmentId);
        command.Parameters.AddWithValue("@date", date);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task InsertInvoiceItemAsync(SqlConnection c, SqlTransaction t, int invoiceId, string description, int quantity, decimal price)
    {
        await using var command = new SqlCommand("INSERT INTO dbo.InvoiceItem (InvoiceId, Description, Quantity, UnitPrice) VALUES (@invoice, @description, @quantity, @price);", c, t);
        command.Parameters.AddWithValue("@invoice", invoiceId);
        command.Parameters.AddWithValue("@description", description);
        command.Parameters.AddWithValue("@quantity", quantity);
        command.Parameters.AddWithValue("@price", price);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task InsertPaymentAsync(SqlConnection c, SqlTransaction t, int invoiceId, decimal amount, string method, DateTime date)
    {
        await using var command = new SqlCommand("INSERT INTO dbo.Payment (InvoiceId, Amount, Method, PaymentDate) VALUES (@invoice, @amount, @method, @date);", c, t);
        command.Parameters.AddWithValue("@invoice", invoiceId);
        command.Parameters.AddWithValue("@amount", amount);
        command.Parameters.AddWithValue("@method", method);
        command.Parameters.AddWithValue("@date", date);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task InsertSettingAsync(SqlConnection c, SqlTransaction t, string key, string value)
    {
        await using var command = new SqlCommand("INSERT INTO dbo.ClinicSetting (SettingKey, SettingValue) VALUES (@key, @value);", c, t);
        command.Parameters.AddWithValue("@key", key);
        command.Parameters.AddWithValue("@value", value);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task WriteReportAsync(string path, IEnumerable<ExceptionRow> rows)
    {
        await using var writer = new StreamWriter(path, append: false);
        await writer.WriteLineAsync("Table,SourceId,Reason");
        foreach (var row in rows)
        {
            await writer.WriteLineAsync($"{Csv(row.TableName)},{Csv(row.SourceId)},{Csv(row.Reason)}");
        }
    }

    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
