using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class MySqlAppointmentRepository : IAppointmentRepository
{
    public async Task<int> CreateAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        const string sql = """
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
            """;

        var id = await Db.InsertAsync(sql,
            ("@patient_id", appointment.PatientId),
            ("@provider_id", appointment.ProviderId),
            ("@appointment_type_id", appointment.AppointmentTypeId),
            ("@booked_by_user_id", appointment.BookedByUserId),
            ("@start_date_time", appointment.StartDateTime),
            ("@reason", appointment.Reason));
        return id > 0
            ? checked((int)id)
            : throw new InvalidOperationException("The appointment type or Requested status is missing or inactive.");
    }

    public async Task<IReadOnlyList<ProviderOption>> GetActiveProvidersAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT p.ProviderId, COALESCE(ua.FullName, ua.Username) AS FullName
            FROM provider AS p
            INNER JOIN useraccount AS ua ON ua.UserId = p.UserId
            WHERE p.IsActive = 1 AND ua.IsActive = 1
            ORDER BY FullName;
            """;
        return await Db.QueryAsync(sql, r => new ProviderOption(r.Int("ProviderId"), r.Str("FullName")));
    }

    public async Task<IReadOnlyList<AppointmentTypeOption>> GetActiveAppointmentTypesAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT AppointmentTypeId, TypeName, COALESCE(DurationMinutes, 30) AS DurationMinutes
            FROM appointmenttype
            WHERE IsActive = 1
            ORDER BY TypeName;
            """;
        return await Db.QueryAsync(sql, r => new AppointmentTypeOption(r.Int("AppointmentTypeId"), r.Str("TypeName"), r.Int("DurationMinutes")));
    }

    public async Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT a.AppointmentId, a.PatientId,
                   TRIM(CONCAT_WS(' ', p.FirstName, p.LastName)) AS PatientName,
                   COALESCE(ua.FullName, ua.Username) AS ProviderName, t.TypeName,
                   a.StartDateTime, a.EndDateTime, a.ReasonForVisit, s.StatusName
            FROM appointment AS a
            INNER JOIN patient AS p ON p.PatientId = a.PatientId
            INNER JOIN provider AS pr ON pr.ProviderId = a.ProviderId
            INNER JOIN useraccount AS ua ON ua.UserId = pr.UserId
            INNER JOIN appointmenttype AS t ON t.AppointmentTypeId = a.AppointmentTypeId
            INNER JOIN appointmentstatus AS s ON s.StatusId = a.StatusId
            ORDER BY a.StartDateTime;
            """;
        return await Db.QueryAsync(sql, r => new AppointmentRecord(
            r.Int("AppointmentId"),
            r.Int("PatientId"),
            r.Str("PatientName"),
            r.Str("ProviderName"),
            r.Str("TypeName"),
            r.Date("StartDateTime") ?? DateTime.MinValue,
            r.Date("EndDateTime") ?? DateTime.MinValue,
            r.Str("ReasonForVisit"),
            r.Str("StatusName")));
    }

    public async Task UpdateStatusAsync(int appointmentId, string status, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE appointment AS a
            INNER JOIN appointmentstatus AS s ON s.StatusName = @status
            SET a.StatusId = s.StatusId
            WHERE a.AppointmentId = @appointment_id;
            """;
        if (await Db.ExecuteAsync(sql, ("@status", status), ("@appointment_id", appointmentId)) == 0)
            throw new InvalidOperationException($"Appointment {appointmentId} or status '{status}' was not found.");
    }
}
