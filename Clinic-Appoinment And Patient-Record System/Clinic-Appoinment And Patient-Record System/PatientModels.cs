namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record NewPatient(
    string PatientCode,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string PasswordHash);

public sealed record PatientAccount(
    long Id,
    string PatientCode,
    string FullName,
    string Email,
    string Phone,
    string PasswordHash);
