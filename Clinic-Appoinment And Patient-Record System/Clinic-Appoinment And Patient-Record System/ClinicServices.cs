namespace Clinic_Appoinment_And_Patient_Record_System;

public static class ClinicServices
{
    public static AppointmentService Appointments { get; } =
        new(new MySqlAppointmentRepository(DatabaseSettings.ConnectionString));

    public static PatientService Patients { get; } =
        new(new MySqlPatientRepository(DatabaseSettings.ConnectionString));
}
