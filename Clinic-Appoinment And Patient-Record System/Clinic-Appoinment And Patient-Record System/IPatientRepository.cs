using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public interface IPatientRepository
{
    Task<long> CreateAsync(NewPatient patient, CancellationToken cancellationToken = default);
    Task<PatientAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
}
