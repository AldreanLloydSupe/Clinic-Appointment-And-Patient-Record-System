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

    public async Task<long> CreateAsync(NewPatient patient, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO patients (patient_code, first_name, last_name, email, phone, password_hash)
            VALUES (@code, @first_name, @last_name, @email, @phone, @password_hash);
            SELECT LAST_INSERT_ID();
            """;
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@code", patient.PatientCode);
        command.Parameters.AddWithValue("@first_name", patient.FirstName);
        command.Parameters.AddWithValue("@last_name", patient.LastName);
        command.Parameters.AddWithValue("@email", patient.Email);
        command.Parameters.AddWithValue("@phone", patient.Phone);
        command.Parameters.AddWithValue("@password_hash", patient.PasswordHash);
        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<PatientAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id, patient_code, first_name, last_name, email, phone, password_hash
            FROM patients
            WHERE email = @email AND is_active = 1
            LIMIT 1;
            """;
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        return new PatientAccount(
            reader.GetInt64("id"),
            reader.GetString("patient_code"),
            $"{reader.GetString("first_name")} {reader.GetString("last_name")}",
            reader.GetString("email"),
            reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
            reader.GetString("password_hash"));
    }
}
