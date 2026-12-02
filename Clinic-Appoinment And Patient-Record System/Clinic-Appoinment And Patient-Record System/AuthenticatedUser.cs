namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record AuthenticatedUser(
    string Id,
    string DisplayName,
    string Role);

public static class UserSession
{
    public static AuthenticatedUser? Current { get; set; }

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
