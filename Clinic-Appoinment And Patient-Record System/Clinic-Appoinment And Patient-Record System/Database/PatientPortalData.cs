using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record PatientProfileInput(
    string FirstName,
    string LastName,
    DateTime DateOfBirth,
    string Phone,
    string EmergencyContactName,
    string EmergencyContactPhone,
    bool ConsentGiven);

/// <summary>Database access for the patient portal screens (the signed-in patient's own data only).</summary>
public static class PatientPortalData
{
    /// <summary>Statuses a patient may still cancel or reschedule.</summary>
    public static bool IsChangeable(ReceptionData.AppointmentItem appointment) =>
        appointment.Status is "Requested" or "Confirmed" or "Awaiting Patient" && appointment.Start > DateTime.Now;

    public static bool IsUpcoming(ReceptionData.AppointmentItem appointment) =>
        appointment.Start >= DateTime.Now && appointment.Status is "Requested" or "Confirmed" or "Awaiting Patient" or "Checked In" or "In Progress";

    /// <summary>The clinic proposed a new time for this appointment and is waiting for the patient's answer.</summary>
    public static bool IsAwaitingPatient(ReceptionData.AppointmentItem appointment) =>
        appointment.Status == "Awaiting Patient" && appointment.Start > DateTime.Now;

    /// <summary>Accepts the new time the clinic proposed; the clinic then confirms the appointment.</summary>
    public static async Task AcceptProposedTimeAsync(int patientId, int appointmentId)
    {
        var appointment = (await GetAppointmentsAsync(patientId)).FirstOrDefault(a => a.Id == appointmentId)
            ?? throw new InvalidOperationException("This appointment was not found in your account.");

        if (!IsAwaitingPatient(appointment))
        {
            throw new InvalidOperationException($"This appointment is {appointment.Status.ToLowerInvariant()}, so there is no new time to accept.");
        }

        await ReceptionData.AcceptProposedTimeAsync(appointmentId);
    }

    public static Task<List<ReceptionData.AppointmentItem>> GetAppointmentsAsync(int patientId) =>
        ReceptionData.GetAppointmentsAsync(patientId: patientId);

    /// <summary>
    /// Cancels one of the patient's own appointments, enforcing the clinic's cancellation cutoff.
    /// Throws <see cref="InvalidOperationException"/> with a user-friendly message when not allowed.
    /// </summary>
    public static async Task CancelAsync(int patientId, int appointmentId, string reason)
    {
        var appointment = (await GetAppointmentsAsync(patientId)).FirstOrDefault(a => a.Id == appointmentId)
            ?? throw new InvalidOperationException("This appointment was not found in your account.");

        if (!IsChangeable(appointment))
        {
            throw new InvalidOperationException($"This appointment is {appointment.Status.ToLowerInvariant()} and can no longer be cancelled online.");
        }

        int cutoffHours = ClinicSettings.CancellationCutoffHours;
        if (appointment.Start < DateTime.Now.AddHours(cutoffHours))
        {
            throw new InvalidOperationException(
                $"Appointments can only be cancelled online at least {cutoffHours} hours in advance. Please call the clinic.");
        }

        await ReceptionData.ChangeStatusAsync(appointmentId, "Cancelled", string.IsNullOrWhiteSpace(reason) ? "Cancelled by patient" : reason);
    }

    /// <summary>Moves one of the patient's own appointments to a free slot (it returns to "Requested").</summary>
    public static async Task RescheduleAsync(int patientId, int appointmentId, DateTime newStart)
    {
        var appointment = (await GetAppointmentsAsync(patientId)).FirstOrDefault(a => a.Id == appointmentId)
            ?? throw new InvalidOperationException("This appointment was not found in your account.");

        if (!IsChangeable(appointment))
        {
            throw new InvalidOperationException($"This appointment is {appointment.Status.ToLowerInvariant()} and can no longer be rescheduled online.");
        }

        if (!await ReceptionData.IsSlotFreeAsync(appointment.ProviderId, newStart, appointment.DurationMinutes, appointmentId))
        {
            throw new InvalidOperationException("That time is no longer available. Pick another time.");
        }

        await ReceptionData.RescheduleAsync(appointmentId, newStart);
    }

    public static Task<ReceptionData.PatientDetails?> GetProfileAsync(int patientId) =>
        ReceptionData.GetPatientAsync(patientId);

    /// <summary>Updates the contact details a patient may change themselves (not email/login or medical notes).</summary>
    public static Task UpdateProfileAsync(int patientId, int userId, PatientProfileInput input) =>
        Db.InTransactionAsync(async (connection, transaction) =>
        {
            await using (var patient = Db.Command(connection, """
                UPDATE patient
                SET FirstName = @first_name,
                    LastName = @last_name,
                    DateOfBirth = @date_of_birth,
                    Phone = @phone,
                    EmergencyContactName = @emergency_name,
                    EmergencyContactPhone = @emergency_phone,
                    ConsentDate = CASE WHEN @consent = 1 THEN COALESCE(ConsentDate, CURDATE()) ELSE NULL END,
                    ConsentGiven = @consent
                WHERE PatientId = @patient_id AND UserId = @user_id;
                """, transaction,
                ("@first_name", input.FirstName),
                ("@last_name", input.LastName),
                ("@date_of_birth", input.DateOfBirth.Date),
                ("@phone", input.Phone),
                ("@emergency_name", input.EmergencyContactName),
                ("@emergency_phone", input.EmergencyContactPhone),
                ("@consent", input.ConsentGiven ? 1 : 0),
                ("@patient_id", patientId),
                ("@user_id", userId)))
            {
                if (await patient.ExecuteNonQueryAsync() == 0)
                {
                    throw new InvalidOperationException("Your patient record could not be found.");
                }
            }

            await using (var account = Db.Command(connection, """
                UPDATE useraccount SET FirstName = @first_name, LastName = @last_name, Phone = @phone WHERE UserId = @user_id;
                """, transaction,
                ("@first_name", input.FirstName.Trim()),
                ("@last_name", input.LastName.Trim()),
                ("@phone", input.Phone),
                ("@user_id", userId)))
            {
                await account.ExecuteNonQueryAsync();
            }

            return true;
        });

    /// <summary>Changes the patient's password after verifying the current one. Returns false when the current password is wrong.</summary>
    public static async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        int minimumLength = ClinicSettings.MinimumPasswordLength;
        if (newPassword.Length < minimumLength)
        {
            throw new ArgumentException($"The new password must be at least {minimumLength} characters.");
        }

        var storedHash = Convert.ToString(await Db.ScalarAsync(
            "SELECT PasswordHash FROM useraccount WHERE UserId = @user_id AND IsActive = 1;",
            ("@user_id", userId)));

        if (string.IsNullOrEmpty(storedHash) || !PasswordService.Verify(currentPassword, storedHash))
        {
            return false;
        }

        await Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = @hash WHERE UserId = @user_id;",
            ("@hash", PasswordService.Hash(newPassword)),
            ("@user_id", userId));
        return true;
    }
}
