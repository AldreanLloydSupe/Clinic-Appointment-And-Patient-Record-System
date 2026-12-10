using System;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record NewPatient(
    string PatientCode,
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    string Email,
    string Phone,
    string EmergencyContactName,
    string EmergencyContactPhone,
    string PasswordHash);

public sealed record PatientAccount(
    int PatientId,
    int UserId,
    string PatientCode,
    string FullName,
    string Email,
    string Phone,
    string PasswordHash);
