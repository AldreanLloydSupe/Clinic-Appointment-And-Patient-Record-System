using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

public sealed record StaffAccount(int UserId, string Username, string FullName, string Role, int? ProviderId, string PasswordHash)
{
    /// <summary>
    /// True when an administrator created (or reset) the account without a password.
    /// Such accounts store an empty PasswordHash. Values starting with "SETUP$" come from an
    /// earlier one-time-code version and are treated the same way.
    /// </summary>
    public bool NeedsPassword =>
        string.IsNullOrEmpty(PasswordHash) || PasswordHash.StartsWith("SETUP$", StringComparison.Ordinal);
}

public enum StaffLoginStatus
{
    NotFound,
    Success,
    PasswordSetupRequired
}

public sealed record StaffLoginResult(StaffLoginStatus Status, StaffAccount? Account);

/// <summary>Signs in Admin, Receptionist and Provider accounts stored in UserAccount.</summary>
public static class StaffAuthService
{
    /// <summary>Configured on the admin Settings page, default 8.</summary>
    public static int MinimumPasswordLength => ClinicSettings.MinimumPasswordLength;

    /// <summary>Maps database role names to the names the UI uses.</summary>
    public static string ToUiRole(string dbRole) => dbRole == "Admin" ? "Administrator" : dbRole;

    public static string ToDbRole(string uiRole) => uiRole == "Administrator" ? "Admin" : uiRole;

    /// <param name="login">The account's username or email address.</param>
    public static async Task<StaffLoginResult> AuthenticateAsync(string login, string password)
    {
        var account = await FindActiveAsync(login);
        if (account == null)
        {
            return new StaffLoginResult(StaffLoginStatus.NotFound, null);
        }

        // New account created by an administrator without a password: the user signs in with only
        // their username or email and must create a password before they can continue.
        if (account.NeedsPassword)
        {
            return new StaffLoginResult(StaffLoginStatus.PasswordSetupRequired, account);
        }

        if (!PasswordService.Verify(password, account.PasswordHash))
        {
            return new StaffLoginResult(StaffLoginStatus.NotFound, null);
        }

        return new StaffLoginResult(StaffLoginStatus.Success, await EnsureProviderProfileAsync(account));
    }

    /// <summary>
    /// Saves the first password for an account that has none. Only succeeds while the stored
    /// value is unchanged, so it cannot overwrite a password that was already created.
    /// </summary>
    public static async Task<StaffAccount?> SetFirstPasswordAsync(StaffAccount account, string newPassword)
    {
        if (!account.NeedsPassword)
        {
            throw new InvalidOperationException("This account already has a password.");
        }

        if (newPassword.Length < MinimumPasswordLength)
        {
            throw new ArgumentException($"The password must be at least {MinimumPasswordLength} characters.");
        }

        var hash = PasswordService.Hash(newPassword);
        var updated = await Db.ExecuteAsync(
            "UPDATE useraccount SET PasswordHash = @hash WHERE UserId = @userId AND IsActive = 1 AND PasswordHash = @oldHash;",
            ("@hash", hash), ("@userId", account.UserId), ("@oldHash", account.PasswordHash));
        if (updated == 0)
        {
            return null;
        }

        return await EnsureProviderProfileAsync(account with { PasswordHash = hash });
    }

    private static Task<StaffAccount?> FindActiveAsync(string login)
    {
        // Match the username first, then the email (email is not unique in the schema).
        const string sql = """
            SELECT ua.UserId, ua.Username, COALESCE(ua.FullName, ua.Username) AS FullName,
                   r.RoleName, p.ProviderId, ua.PasswordHash
            FROM useraccount AS ua
            INNER JOIN role AS r ON r.RoleId = ua.RoleId
            LEFT JOIN provider AS p ON p.UserId = ua.UserId
            WHERE (ua.Username = @login OR ua.Email = @login)
              AND ua.IsActive = 1 AND r.RoleName <> 'Patient'
            ORDER BY (ua.Username = @login) DESC, ua.UserId
            LIMIT 1;
            """;

        return Db.QuerySingleAsync(sql, r => new StaffAccount(
            r.Int("UserId"),
            r.Str("Username"),
            r.Str("FullName"),
            ToUiRole(r.Str("RoleName")),
            r.NullableInt("ProviderId"),
            r.Str("PasswordHash")), ("@login", login.Trim()));
    }

    /// <summary>Provider accounts need a provider row to use the provider screens; create one if missing.</summary>
    private static async Task<StaffAccount> EnsureProviderProfileAsync(StaffAccount account)
    {
        if (account.Role != "Provider" || account.ProviderId != null)
        {
            return account;
        }

        var providerId = await Db.InsertAsync(
            "INSERT INTO provider (UserId, Specialty, Phone, IsActive) VALUES (@userId, NULL, NULL, 1);",
            ("@userId", account.UserId));
        return account with { ProviderId = checked((int)providerId) };
    }
}
