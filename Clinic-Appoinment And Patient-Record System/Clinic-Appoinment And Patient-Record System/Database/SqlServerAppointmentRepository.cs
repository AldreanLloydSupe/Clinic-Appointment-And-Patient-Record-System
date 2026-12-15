using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class SqlServerAppointmentRepository : IAppointmentRepository
{
    private readonly string connectionString;

    public SqlServerAppointmentRepository(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task<int> CreateAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.Appointment
                (PatientId, ProviderId, AppointmentTypeId, StatusId, BookedByUserId,
                 StartDateTime, EndDateTime, ReasonForVisit)
            OUTPUT INSERTED.AppointmentId
            SELECT @patient_id, @provider_id, appointmentType.AppointmentTypeId,
                   appointmentStatus.StatusId, @booked_by_user_id, @start_date_time,
                   DATEADD(MINUTE, appointmentType.DurationMinutes, @start_date_time), @reason
            FROM dbo.AppointmentType AS appointmentType
            CROSS JOIN dbo.AppointmentStatus AS appointmentStatus
            WHERE appointmentType.AppointmentTypeId = @appointment_type_id
              AND appointmentType.IsActive = 1
              AND appointmentStatus.StatusName = 'Requested';
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@patient_id", appointment.PatientId);
        command.Parameters.AddWithValue("@provider_id", appointment.ProviderId);
        command.Parameters.AddWithValue("@appointment_type_id", appointment.AppointmentTypeId);
        command.Parameters.AddWithValue("@booked_by_user_id", appointment.BookedByUserId);
        command.Parameters.AddWithValue("@start_date_time", appointment.StartDateTime);
        command.Parameters.AddWithValue("@reason", appointment.Reason);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is int appointmentId
            ? appointmentId
            : throw new InvalidOperationException("The appointment type or Requested status is missing or inactive.");
    }

    public async Task<IReadOnlyList<ProviderOption>> GetActiveProvidersAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT p.ProviderId, ua.FullName
            FROM dbo.Provider AS p
            INNER JOIN dbo.UserAccount AS ua ON ua.UserId = p.UserId
            WHERE p.IsActive = 1 AND ua.IsActive = 1
            ORDER BY ua.FullName;
            """;

        var providers = new List<ProviderOption>();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            providers.Add(new ProviderOption(
                reader.GetInt32(reader.GetOrdinal("ProviderId")),
                reader.GetString(reader.GetOrdinal("FullName"))));
        }

        return providers;
    }

    public async Task<IReadOnlyList<AppointmentTypeOption>> GetActiveAppointmentTypesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT AppointmentTypeId, TypeName, DurationMinutes
            FROM dbo.AppointmentType
            WHERE IsActive = 1
            ORDER BY TypeName;
            """;

        var types = new List<AppointmentTypeOption>();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            types.Add(new AppointmentTypeOption(
                reader.GetInt32(reader.GetOrdinal("AppointmentTypeId")),
                reader.GetString(reader.GetOrdinal("TypeName")),
                reader.GetInt32(reader.GetOrdinal("DurationMinutes"))));
        }

        return types;
    }

    public async Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT a.AppointmentId, a.PatientId,
                   CONCAT(p.FirstName, ' ', p.LastName) AS PatientName,
                   ua.FullName AS ProviderName, t.TypeName, a.StartDateTime, a.EndDateTime,
                   a.ReasonForVisit, s.StatusName
            FROM dbo.Appointment AS a
            INNER JOIN dbo.Patient AS p ON p.PatientId = a.PatientId
            INNER JOIN dbo.Provider AS provider ON provider.ProviderId = a.ProviderId
            INNER JOIN dbo.UserAccount AS ua ON ua.UserId = provider.UserId
            INNER JOIN dbo.AppointmentType AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            INNER JOIN dbo.AppointmentStatus AS s ON s.StatusId = a.StatusId
            ORDER BY a.StartDateTime;
            """;

        var appointments = new List<AppointmentRecord>();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            appointments.Add(new AppointmentRecord(
                reader.GetInt32(reader.GetOrdinal("AppointmentId")),
                reader.GetInt32(reader.GetOrdinal("PatientId")),
                reader.GetString(reader.GetOrdinal("PatientName")),
                reader.GetString(reader.GetOrdinal("ProviderName")),
                reader.GetString(reader.GetOrdinal("TypeName")),
                reader.GetDateTime(reader.GetOrdinal("StartDateTime")),
                reader.GetDateTime(reader.GetOrdinal("EndDateTime")),
                reader.GetString(reader.GetOrdinal("ReasonForVisit")),
                reader.GetString(reader.GetOrdinal("StatusName"))));
        }

        return appointments;
    }

    public async Task UpdateStatusAsync(int appointmentId, string status, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE appointment
            SET StatusId = appointmentStatus.StatusId
            FROM dbo.Appointment AS appointment
            INNER JOIN dbo.AppointmentStatus AS appointmentStatus
                ON appointmentStatus.StatusName = @status
            WHERE appointment.AppointmentId = @appointment_id;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@appointment_id", appointmentId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
