using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public interface IAppointmentRepository
{
    Task<long> CreateAsync(NewAppointment appointment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AppointmentRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(long appointmentId, string status, CancellationToken cancellationToken = default);
}
