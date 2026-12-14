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

        // The patient number is assigned by the repository inside the insert transaction (see PatientNumbers).
        var patient = new NewPatient(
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

    /// <summary>Finds an active patient login by username or email (no password check).</summary>
    public Task<PatientAccount?> FindAccountAsync(string login, CancellationToken cancellationToken = default) =>
        repository.FindByEmailAsync(login.Trim(), cancellationToken);

    /// <summary>True when an administrator created the patient account without a password.</summary>
    public static bool NeedsPassword(PatientAccount patient) => string.IsNullOrEmpty(patient.PasswordHash);

    /// <summary>
    /// Saves the first password of a patient account that has none. Only succeeds while the account
    /// still has no password, so it cannot overwrite one that was already created. Returns the updated account.
    /// </summary>
    public async Task<PatientAccount?> SetFirstPasswordAsync(PatientAccount patient, string newPassword)
    {
        if (!NeedsPassword(patient))
            throw new InvalidOperationException("This account already has a password.");
        int minimumLength = ClinicSettings.MinimumPasswordLength;
        if (newPassword.Length < minimumLength)
            throw new ArgumentException($"The password must be at least {minimumLength} characters.");

        var hash = PasswordService.Hash(newPassword);
        var updated = await Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = @hash WHERE UserId = @userId AND IsActive = 1 AND PasswordHash = '';",
            ("@hash", hash), ("@userId", patient.UserId));
        return updated > 0 ? patient with { PasswordHash = hash } : null;
    }

    public async Task<PatientAccount?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var patient = await repository.FindByEmailAsync(email.Trim(), cancellationToken);
        return patient != null && PasswordService.Verify(password, patient.PasswordHash) ? patient : null;
    }
}
