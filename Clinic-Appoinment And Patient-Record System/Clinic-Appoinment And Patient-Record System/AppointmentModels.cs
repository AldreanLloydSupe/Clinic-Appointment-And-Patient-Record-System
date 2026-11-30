using System;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record AppointmentRecord(
    long Id,
    string PatientId,
    string PatientName,
    string Provider,
    string AppointmentType,
    DateTime AppointmentDate,
    string AppointmentTime,
    string Reason,
    string Status);

public sealed record NewAppointment(
    string PatientId,
    string PatientName,
    string Provider,
    string AppointmentType,
    DateTime AppointmentDate,
    string AppointmentTime,
    string Reason);
