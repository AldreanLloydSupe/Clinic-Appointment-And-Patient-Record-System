using System;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record AppointmentRecord(
    int Id,
    int PatientId,
    string PatientName,
    string Provider,
    string AppointmentType,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string Reason,
    string Status);

public sealed record NewAppointment(
    int PatientId,
    int BookedByUserId,
    int ProviderId,
    int AppointmentTypeId,
    DateTime StartDateTime,
    string Reason);

public sealed record ProviderOption(int ProviderId, string FullName);

public sealed record AppointmentTypeOption(int AppointmentTypeId, string TypeName, int DurationMinutes);
