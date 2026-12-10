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

    public Task<int> RequestAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        if (appointment.PatientId <= 0) throw new ArgumentException("Patient is required.");
        if (appointment.BookedByUserId <= 0) throw new ArgumentException("The booking user is required.");
        if (appointment.ProviderId <= 0) throw new ArgumentException("Select a provider.");
        if (appointment.AppointmentTypeId <= 0) throw new ArgumentException("Select an appointment type.");
        if (appointment.StartDateTime <= DateTime.Now) throw new ArgumentException("Select a future appointment time.");
        int maxDaysAhead = ClinicSettings.MaxBookingDaysAhead;
        if (appointment.StartDateTime.Date > DateTime.Today.AddDays(maxDaysAhead))
            throw new ArgumentException($"Appointments can be booked at most {maxDaysAhead} days ahead.");
        return repository.CreateAsync(appointment, cancellationToken);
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
