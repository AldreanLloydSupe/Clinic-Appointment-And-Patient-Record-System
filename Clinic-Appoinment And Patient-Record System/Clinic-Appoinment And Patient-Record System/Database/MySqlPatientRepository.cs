using System;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class MySqlPatientRepository : IPatientRepository
{
    private readonly string connectionString;

    public MySqlPatientRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<int> CreateAsync(NewPatient patient, CancellationToken cancellationToken = default)
    {
        // Retried when it collides with another registration at the same moment (see PatientNumbers).
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await CreateOnceAsync(patient, cancellationToken);
            }
            catch (MySqlException ex) when (attempt < PatientNumbers.MaxAttempts && PatientNumbers.IsRetryable(ex))
            {
                await Task.Delay(50 * attempt, cancellationToken);
            }
        }
    }

    private async Task<int> CreateOnceAsync(NewPatient patient, CancellationToken cancellationToken)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        const string userSql = """
            INSERT INTO useraccount (RoleId, Username, PasswordHash, FirstName, LastName, Email, Phone, IsActive, CreatedAt)
            SELECT RoleId, @username, @password_hash, @first_name, @last_name, @email, @phone, 1, CURRENT_TIMESTAMP
            FROM role
            WHERE RoleName = 'Patient';
            """;

        int userId;
        await using (var userCommand = new MySqlCommand(userSql, connection, (MySqlTransaction)transaction))
        {
            userCommand.Parameters.AddWithValue("@username", patient.Email);
            userCommand.Parameters.AddWithValue("@password_hash", patient.PasswordHash);
            userCommand.Parameters.AddWithValue("@first_name", patient.FirstName);
            userCommand.Parameters.AddWithValue("@last_name", patient.LastName);
            userCommand.Parameters.AddWithValue("@email", patient.Email);
            userCommand.Parameters.AddWithValue("@phone", patient.Phone);
            if (await userCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                throw new InvalidOperationException("The Patient role is missing from ClinicDB.");
            userId = checked((int)userCommand.LastInsertedId);
        }

        const string patientSql = """
            INSERT INTO patient
                (PatientNumber, UserId, FirstName, LastName, DateOfBirth, Phone, Email,
                 EmergencyContactName, EmergencyContactPhone, IsActive)
            VALUES
                (@patient_number, @user_id, @first_name, @last_name, @date_of_birth, @phone, @email,
                 @emergency_contact_name, @emergency_contact_phone, 1);
            """;

        var patientNumber = await PatientNumbers.NextAsync(connection, transaction, cancellationToken);
        int patientId;
        await using (var patientCommand = new MySqlCommand(patientSql, connection, (MySqlTransaction)transaction))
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
            await patientCommand.ExecuteNonQueryAsync(cancellationToken);
            patientId = checked((int)patientCommand.LastInsertedId);
        }

        const string profileSql = "INSERT INTO patientmedicalprofile (PatientId) VALUES (@patient_id);";
        await using (var profileCommand = new MySqlCommand(profileSql, connection, (MySqlTransaction)transaction))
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
                   TRIM(CONCAT_WS(' ', p.FirstName, p.LastName)) AS FullName,
                   COALESCE(ua.Email, '') AS Email, COALESCE(p.Phone, '') AS Phone, ua.PasswordHash
            FROM useraccount AS ua
            INNER JOIN patient AS p ON p.UserId = ua.UserId
            WHERE (ua.Username = @username OR ua.Email = @username) AND ua.IsActive = 1 AND p.IsActive = 1
            ORDER BY (ua.Username = @username) DESC, ua.UserId
            LIMIT 1;
            """;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@username", email);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;

        return new PatientAccount(
            reader.GetInt32("PatientId"),
            reader.GetInt32("UserId"),
            reader.GetString("PatientNumber"),
            reader.GetString("FullName"),
            reader.GetString("Email"),
            reader.GetString("Phone"),
            reader.GetString("PasswordHash"));
    }
}
