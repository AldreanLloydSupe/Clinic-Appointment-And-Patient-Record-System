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

    public Task<int> RegisterAsync(
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string email,
        string phone,
        string emergencyContactName,
        string emergencyContactPhone,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Enter the patient's first and last name.");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Username/email is required.");
        if (dateOfBirth.Date > DateTime.Today) throw new ArgumentException("Date of birth cannot be in the future.");
        if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Enter the patient's contact number.");
        if (string.IsNullOrWhiteSpace(emergencyContactName) || string.IsNullOrWhiteSpace(emergencyContactPhone))
            throw new ArgumentException("Enter the emergency contact's name and phone number.");
        int minimumLength = ClinicSettings.MinimumPasswordLength;
        if (password.Length < minimumLength) throw new ArgumentException($"Password must contain at least {minimumLength} characters.");

        var patient = new NewPatient(
            $"PAT-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
            firstName.Trim(),
            lastName.Trim(),
            dateOfBirth.Date,
            email.Trim(),
            phone.Trim(),
            emergencyContactName.Trim(),
            emergencyContactPhone.Trim(),
            PasswordService.Hash(password));
        return repository.CreateAsync(patient, cancellationToken);
    }

    public async Task<PatientAccount?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var patient = await repository.FindByEmailAsync(email.Trim(), cancellationToken);
        return patient != null && PasswordService.Verify(password, patient.PasswordHash) ? patient : null;
    }
}
