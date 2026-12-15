using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class AppointmentService
{
    private readonly IAppointmentRepository repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        this.repository = repository;
    }

    /// <summary>
    /// Validates the request, then books it atomically (slot re-check, appointment row and history row
    /// in one transaction). Throws <see cref="ReceptionData.SlotTakenException"/> if the time was taken.
    /// </summary>
    public Task<int> BookAsync(NewAppointment appointment, int durationMinutes)
    {
        Validate(appointment);
        return ReceptionData.BookAppointmentAsync(appointment, durationMinutes);
    }

    /// <summary>
    /// Books a walk-in patient (today, saved as Checked In). Same checks as <see cref="BookAsync"/> except
    /// "start must be in the future": the start time is worked out in the database transaction, not chosen.
    /// </summary>
    public Task<(int AppointmentId, ReceptionData.WalkInOption Option)> BookWalkInAsync(NewAppointment appointment, int durationMinutes)
    {
        ValidateCommon(appointment);
        return ReceptionData.BookWalkInAsync(appointment, durationMinutes);
    }

    public Task<int> RequestAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        Validate(appointment);
        return repository.CreateAsync(appointment, cancellationToken);
    }

    private static void ValidateCommon(NewAppointment appointment)
    {
        if (appointment.PatientId <= 0) throw new ArgumentException("Patient is required.");
        if (appointment.BookedByUserId <= 0) throw new ArgumentException("The booking user is required.");
        if (appointment.ProviderId <= 0) throw new ArgumentException("Select a provider.");
        if (appointment.AppointmentTypeId <= 0) throw new ArgumentException("Select an appointment type.");
    }

    private static void Validate(NewAppointment appointment)
    {
        ValidateCommon(appointment);
        if (appointment.StartDateTime <= DateTime.Now) throw new ArgumentException("Select a future appointment time.");
        int maxDaysAhead = ClinicSettings.MaxBookingDaysAhead;
        if (appointment.StartDateTime.Date > DateTime.Today.AddDays(maxDaysAhead))
            throw new ArgumentException($"Appointments can be booked at most {maxDaysAhead} days ahead.");
    }

    public Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<ProviderOption>> GetActiveProvidersAsync(CancellationToken cancellationToken = default) =>
        repository.GetActiveProvidersAsync(cancellationToken);

    public Task<IReadOnlyList<AppointmentTypeOption>> GetActiveAppointmentTypesAsync(CancellationToken cancellationToken = default) =>
        repository.GetActiveAppointmentTypesAsync(cancellationToken);

    public Task CancelAsync(int appointmentId, CancellationToken cancellationToken = default) =>
        repository.UpdateStatusAsync(appointmentId, "Cancelled", cancellationToken);
}
