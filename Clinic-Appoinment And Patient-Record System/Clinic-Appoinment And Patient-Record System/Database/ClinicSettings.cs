using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Clinic-wide settings stored in the ClinicSetting table (key/value).
/// Values are cached after <see cref="TryLoadAsync"/>; the typed properties fall back
/// to sensible defaults when a value is missing or invalid.
/// </summary>
public static class ClinicSettings
{
    public const string ClinicNameKey = "ClinicName";
    public const string AddressKey = "ClinicAddress";
    public const string PhoneKey = "ClinicPhone";
    public const string EmailKey = "ClinicEmail";
    public const string OpeningTimeKey = "OpeningTime";
    public const string ClosingTimeKey = "ClosingTime";
    public const string SlotMinutesKey = "SlotMinutes";
    public const string MaxBookingDaysAheadKey = "MaxBookingDaysAhead";
    public const string CancellationCutoffHoursKey = "CancellationCutoffHours";
    public const string MinimumPasswordLengthKey = "MinPasswordLength";

    /// <summary>ClinicSetting.SettingValue is VARCHAR(200).</summary>
    public const int MaxValueLength = 200;

    public const int DefaultMinimumPasswordLength = 8;

    private static Dictionary<string, string> cache = new(StringComparer.OrdinalIgnoreCase);

    public static string ClinicName => Get(ClinicNameKey, "Family Care Clinic");
    public static int SlotMinutes => GetInt(SlotMinutesKey, 15, 5, 240);
    public static int MaxBookingDaysAhead => GetInt(MaxBookingDaysAheadKey, 90, 1, 365);
    public static int CancellationCutoffHours => GetInt(CancellationCutoffHoursKey, 24, 0, 168);
    public static int MinimumPasswordLength => GetInt(MinimumPasswordLengthKey, DefaultMinimumPasswordLength, 6, 64);
    public static TimeSpan OpeningTime => GetTime(OpeningTimeKey, new TimeSpan(8, 0, 0));
    public static TimeSpan ClosingTime => GetTime(ClosingTimeKey, new TimeSpan(17, 0, 0));

    public static string Get(string key, string fallback = "")
    {
        return cache.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
    }

    /// <summary>Reads all settings from the database and refreshes the cache.</summary>
    public static async Task<IReadOnlyDictionary<string, string>> LoadAsync()
    {
        var rows = await Db.QueryAsync(
            "SELECT SettingKey, SettingValue FROM clinicsetting;",
            r => (Key: r.Str("SettingKey"), Value: r.Str("SettingValue")));

        cache = rows.ToDictionary(r => r.Key, r => r.Value, StringComparer.OrdinalIgnoreCase);
        return cache;
    }

    /// <summary>Loads the settings, keeping the current cache/defaults if the database is unavailable.</summary>
    public static async Task TryLoadAsync()
    {
        try
        {
            await LoadAsync();
        }
        catch (Exception)
        {
            // Defaults are used until the settings can be read.
        }
    }

    /// <summary>Inserts or updates the given settings in one transaction, then refreshes the cache.</summary>
    public static async Task SaveAsync(IReadOnlyDictionary<string, string> values)
    {
        await Db.InTransactionAsync(async (connection, transaction) =>
        {
            foreach (var (key, value) in values)
            {
                string trimmed = value.Trim();
                await using var command = Db.Command(connection, """
                    INSERT INTO clinicsetting (SettingKey, SettingValue)
                    VALUES (@key, @value)
                    ON DUPLICATE KEY UPDATE SettingValue = VALUES(SettingValue);
                    """, transaction,
                    ("@key", key),
                    ("@value", trimmed.Length > MaxValueLength ? trimmed[..MaxValueLength] : trimmed));
                await command.ExecuteNonQueryAsync();
            }

            return values.Count;
        });

        await LoadAsync();
    }

    public static string FormatTime(TimeSpan time) => time.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

    private static int GetInt(string key, int fallback, int min, int max)
    {
        return int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= min && value <= max
            ? value
            : fallback;
    }

    private static TimeSpan GetTime(string key, TimeSpan fallback)
    {
        return TimeSpan.TryParseExact(Get(key), @"hh\:mm", CultureInfo.InvariantCulture, out var value)
               && value >= TimeSpan.Zero && value < TimeSpan.FromDays(1)
            ? value
            : fallback;
    }
}
