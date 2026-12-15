namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>All screens use the MySQL ClinicDB database (connection "ClinicDB" in App.config).</summary>
public static class ClinicServices
{
    public static AppointmentService Appointments { get; } =
        new(new MySqlAppointmentRepository());

    public static PatientService Patients { get; } =
        new(new MySqlPatientRepository(DatabaseSettings.MySqlConnectionString));
}
