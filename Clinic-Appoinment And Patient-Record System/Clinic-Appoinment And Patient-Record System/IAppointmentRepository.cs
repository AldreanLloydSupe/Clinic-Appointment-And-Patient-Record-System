using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public interface IAppointmentRepository
{
    Task<int> CreateAsync(NewAppointment appointment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProviderOption>> GetActiveProvidersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentTypeOption>> GetActiveAppointmentTypesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(int appointmentId, string status, CancellationToken cancellationToken = default);
}
