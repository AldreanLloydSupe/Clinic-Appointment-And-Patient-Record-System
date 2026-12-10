namespace Clinic_Appoinment_And_Patient_Record_System;

/// <param name="Id">Username or patient number shown in the UI.</param>
/// <param name="Role">"Administrator", "Receptionist", "Provider" or "Patient".</param>
/// <param name="UserId">UserAccount.UserId of the signed-in user (0 for the built-in admin login).</param>
/// <param name="ProviderId">Provider.ProviderId when the user is a provider.</param>
public sealed record AuthenticatedUser(
    string Id,
    string DisplayName,
    string Role,
    int UserId = 0,
    int? ProviderId = null);

public static class UserSession
{
    public static AuthenticatedUser? Current { get; set; }

    /// <summary>UserAccount id of the signed-in user, or null when none (e.g. built-in admin).</summary>
    public static int? CurrentUserId => Current is { UserId: > 0 } user ? user.UserId : null;

    public static void SignOut()
    {
        if (CurrentUserId is int userId)
        {
            // Fire-and-forget: logging is best-effort and must not delay the logout.
            _ = AuditLog.TryLogForUserAsync(userId, AuditLog.Logout);
        }

        Current = null;
        PatientSession.Current = null;
    }

    public static string RoleDisplay(string fallbackRole, string fallbackName)
    {
        var user = Current;
        return user != null && user.Role.Equals(fallbackRole, StringComparison.OrdinalIgnoreCase)
            ? $"Role: {user.Role} - {user.DisplayName}"
            : $"Role: {fallbackRole} - {fallbackName}";
    }

    public static string WelcomeDisplay(string fallbackName)
    {
        return Current?.Role.Equals("Patient", StringComparison.OrdinalIgnoreCase) == true
            ? $"Welcome, {Current.DisplayName}"
            : $"Welcome, {fallbackName}";
    }
}
