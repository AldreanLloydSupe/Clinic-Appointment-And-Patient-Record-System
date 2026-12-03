using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class MySqlAppointmentRepository : IAppointmentRepository
{
    private readonly string connectionString;

    public MySqlAppointmentRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<long> CreateAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO appointments
                (patient_id, patient_name, provider, appointment_type, appointment_date, appointment_time, reason, status)
            VALUES
                (@patient_id, @patient_name, @provider, @appointment_type, @appointment_date, @appointment_time, @reason, 'Requested');
            SELECT LAST_INSERT_ID();
            """;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@patient_id", appointment.PatientId);
        command.Parameters.AddWithValue("@patient_name", appointment.PatientName);
        command.Parameters.AddWithValue("@provider", appointment.Provider);
        command.Parameters.AddWithValue("@appointment_type", appointment.AppointmentType);
        command.Parameters.AddWithValue("@appointment_date", appointment.AppointmentDate.Date);
        command.Parameters.AddWithValue("@appointment_time", appointment.AppointmentTime);
        command.Parameters.AddWithValue("@reason", appointment.Reason);
        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id, patient_id, patient_name, provider, appointment_type,
                   appointment_date, appointment_time, reason, status
            FROM appointments
            ORDER BY appointment_date, appointment_time;
            """;

        var appointments = new List<AppointmentRecord>();
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            appointments.Add(new AppointmentRecord(
                reader.GetInt64("id"),
                reader.GetString("patient_id"),
                reader.GetString("patient_name"),
                reader.GetString("provider"),
                reader.GetString("appointment_type"),
                reader.GetDateTime("appointment_date"),
                reader.GetString("appointment_time"),
                reader.GetString("reason"),
                reader.GetString("status")));
        }

        return appointments;
    }

    public async Task UpdateStatusAsync(long appointmentId, string status, CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE appointments SET status = @status WHERE id = @id;";
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", appointmentId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
