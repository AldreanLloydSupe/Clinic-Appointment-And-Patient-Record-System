using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class SqlServerPatientRepository : IPatientRepository
{
    private readonly string connectionString;

    public SqlServerPatientRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<int> CreateAsync(NewPatient patient, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        const string userSql = """
            INSERT INTO dbo.UserAccount (RoleId, Username, PasswordHash, FullName, Email, Phone)
            OUTPUT INSERTED.UserId
            SELECT RoleId, @username, @password_hash, @full_name, @email, @phone
            FROM dbo.Role
            WHERE RoleName = 'Patient';
            """;

        int userId;
        await using (var userCommand = new SqlCommand(userSql, connection, transaction))
        {
            userCommand.Parameters.AddWithValue("@username", patient.Email);
            userCommand.Parameters.AddWithValue("@password_hash", patient.PasswordHash);
            userCommand.Parameters.AddWithValue("@full_name", $"{patient.FirstName} {patient.LastName}");
            userCommand.Parameters.AddWithValue("@email", patient.Email);
            userCommand.Parameters.AddWithValue("@phone", patient.Phone);
            var result = await userCommand.ExecuteScalarAsync(cancellationToken);
            userId = result is int id
                ? id
                : throw new InvalidOperationException("The Patient role is missing from ClinicDB.");
        }

        const string patientSql = """
            INSERT INTO dbo.Patient
                (PatientNumber, UserId, FirstName, LastName, DateOfBirth, Phone, Email,
                 EmergencyContactName, EmergencyContactPhone)
            OUTPUT INSERTED.PatientId
            VALUES
                (@patient_number, @user_id, @first_name, @last_name, @date_of_birth, @phone, @email,
                 @emergency_contact_name, @emergency_contact_phone);
            """;

        // Same numbering as PatientNumbers.NextAsync: P-{year}-{0001...}; UPDLOCK/HOLDLOCK serialises concurrent sign-ups.
        var prefix = $"P-{DateTime.Today.Year}-";
        string patientNumber;
        await using (var numberCommand = new SqlCommand("""
            SELECT COALESCE(MAX(CAST(SUBSTRING(PatientNumber, @start_pos, 20) AS INT)), 0)
            FROM dbo.Patient WITH (UPDLOCK, HOLDLOCK)
            WHERE PatientNumber LIKE @prefix_like;
            """, connection, transaction))
        {
            numberCommand.Parameters.AddWithValue("@start_pos", prefix.Length + 1);
            numberCommand.Parameters.AddWithValue("@prefix_like", prefix + "%");
            patientNumber = $"{prefix}{Convert.ToInt32(await numberCommand.ExecuteScalarAsync(cancellationToken)) + 1:0000}";
        }

        int patientId;
        await using (var patientCommand = new SqlCommand(patientSql, connection, transaction))
        {
            patientCommand.Parameters.AddWithValue("@patient_number", patientNumber);
            patientCommand.Parameters.AddWithValue("@user_id", userId);
            patientCommand.Parameters.AddWithValue("@first_name", patient.FirstName);
            patientCommand.Parameters.AddWithValue("@last_name", patient.LastName);
            patientCommand.Parameters.AddWithValue("@date_of_birth", patient.DateOfBirth.Date);
            patientCommand.Parameters.AddWithValue("@phone", patient.Phone);
            patientCommand.Parameters.AddWithValue("@email", patient.Email);
            patientCommand.Parameters.AddWithValue("@emergency_contact_name", patient.EmergencyContactName);
            patientCommand.Parameters.AddWithValue("@emergency_contact_phone", patient.EmergencyContactPhone);
            patientId = Convert.ToInt32(await patientCommand.ExecuteScalarAsync(cancellationToken));
        }

        const string profileSql = "INSERT INTO dbo.PatientMedicalProfile (PatientId) VALUES (@patient_id);";
        await using (var profileCommand = new SqlCommand(profileSql, connection, transaction))
        {
            profileCommand.Parameters.AddWithValue("@patient_id", patientId);
            await profileCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return patientId;
    }

    public async Task<PatientAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT p.PatientId, ua.UserId, p.PatientNumber,
                   CONCAT(p.FirstName, ' ', p.LastName) AS FullName,
                   COALESCE(ua.Email, '') AS Email, p.Phone, ua.PasswordHash
            FROM dbo.UserAccount AS ua
            INNER JOIN dbo.Patient AS p ON p.UserId = ua.UserId
            WHERE ua.Username = @username AND ua.IsActive = 1 AND p.IsActive = 1;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", email);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;

        return new PatientAccount(
            reader.GetInt32(reader.GetOrdinal("PatientId")),
            reader.GetInt32(reader.GetOrdinal("UserId")),
            reader.GetString(reader.GetOrdinal("PatientNumber")),
            reader.GetString(reader.GetOrdinal("FullName")),
            reader.GetString(reader.GetOrdinal("Email")),
            reader.GetString(reader.GetOrdinal("Phone")),
            reader.GetString(reader.GetOrdinal("PasswordHash")));
    }
}
