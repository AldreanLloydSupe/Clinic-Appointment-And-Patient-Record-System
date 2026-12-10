using System;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Best-effort writes to the AccessLog table, usable from every role's screens.
/// A logging failure never breaks the action the user just performed.
/// </summary>
public static class AuditLog
{
    /// <summary>AccessLog.Action is VARCHAR(30).</summary>
    public const int MaxActionLength = 30;

    public const string Login = "Login";
    public const string Logout = "Logout";
    public const string FailedLogin = "Failed login";
    public const string ViewedPatientRecord = "Viewed patient record";

    /// <summary>Logs an action for the signed-in user. Skipped for the built-in admin login (no UserAccount row).</summary>
    public static Task TryLogAsync(string action, int? patientId = null, int? visitId = null)
    {
        return UserSession.CurrentUserId is int userId
            ? TryLogForUserAsync(userId, action, patientId, visitId)
            : Task.CompletedTask;
    }

    public static async Task TryLogForUserAsync(int userId, string action, int? patientId = null, int? visitId = null)
    {
        try
        {
            await Db.ExecuteAsync(
                """
                INSERT INTO accesslog (UserId, PatientId, VisitId, Action, LoggedAt)
                VALUES (@userId, @patientId, @visitId, @action, NOW());
                """,
                ("@userId", userId),
                ("@patientId", patientId),
                ("@visitId", visitId),
                ("@action", action.Length > MaxActionLength ? action[..MaxActionLength] : action));
        }
        catch (Exception)
        {
            // Audit logging is best-effort.
        }
    }

    /// <summary>
    /// Records a failed sign-in against the account the typed username/email belongs to.
    /// AccessLog.UserId is required, so attempts for unknown names cannot be recorded.
    /// </summary>
    public static async Task TryLogFailedLoginAsync(string login)
    {
        login = login.Trim();
        if (login.Length == 0)
        {
            return;
        }

        try
        {
            var userId = await Db.ScalarAsync(
                """
                SELECT UserId FROM useraccount
                WHERE Username = @login OR Email = @login
                ORDER BY (Username = @login) DESC, UserId
                LIMIT 1;
                """,
                ("@login", login));

            if (userId != null)
            {
                await TryLogForUserAsync(Convert.ToInt32(userId), FailedLogin);
            }
        }
        catch (Exception)
        {
            // Audit logging is best-effort.
        }
    }
}
