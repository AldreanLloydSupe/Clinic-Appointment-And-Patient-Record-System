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

    public Task<long> RegisterAsync(string fullName, string email, string phone, string password, CancellationToken cancellationToken = default)
    {
        var nameParts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (nameParts.Length < 2) throw new ArgumentException("Enter the patient's first and last name.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Username/email is required.");
        if (password.Length < 8) throw new ArgumentException("Password must contain at least 8 characters.");

        var patient = new NewPatient(
            $"PAT-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            nameParts[0],
            nameParts[1],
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
