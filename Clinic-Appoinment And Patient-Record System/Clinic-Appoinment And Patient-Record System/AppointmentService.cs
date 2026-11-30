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

    public Task<long> RequestAsync(NewAppointment appointment, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(appointment.PatientId)) throw new ArgumentException("Patient is required.");
        if (string.IsNullOrWhiteSpace(appointment.Provider)) throw new ArgumentException("Provider is required.");
        if (string.IsNullOrWhiteSpace(appointment.AppointmentType)) throw new ArgumentException("Appointment type is required.");
        if (string.IsNullOrWhiteSpace(appointment.AppointmentTime)) throw new ArgumentException("Appointment time is required.");
        return repository.CreateAsync(appointment, cancellationToken);
    }

    public Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task CancelAsync(long appointmentId, CancellationToken cancellationToken = default) =>
        repository.UpdateStatusAsync(appointmentId, "Cancelled", cancellationToken);
}
