using System;
using System.Threading;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed class PatientService
{
    private readonly IPatientRepository repository;

    public PatientService(IPatientRepository repository)
    {
        this.repository = repository;
    }

    public Task<long> RegisterAsync(string firstName, string lastName, string email, string phone, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Enter the patient's first and last name.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Username/email is required.");
        if (password.Length < 8) throw new ArgumentException("Password must contain at least 8 characters.");

        var patient = new NewPatient(
            $"PAT-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            firstName.Trim(),
            lastName.Trim(),
            email.Trim(),
            phone.Trim(),
            PasswordService.Hash(password));
        return repository.CreateAsync(patient, cancellationToken);
    }

    public async Task<PatientAccount?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var patient = await repository.FindByEmailAsync(email.Trim(), cancellationToken);
        return patient != null && PasswordService.Verify(password, patient.PasswordHash) ? patient : null;
    }
}
