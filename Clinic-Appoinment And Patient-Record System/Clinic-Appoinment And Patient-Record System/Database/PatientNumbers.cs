using System;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Assigns patient numbers: P-{year}-{0001, 0002, ...}, counting up within each year.
/// Every place that creates a patient (reception, self sign-up, admin) uses this, so numbers never
/// collide or skip formats. Patient numbers are permanent: the database refuses to change them.
/// </summary>
public static class PatientNumbers
{
    /// <summary>
    /// Returns the next free patient number. Must run inside the transaction that inserts the patient:
    /// FOR UPDATE makes a concurrent registration wait until this one commits, and the UNIQUE index on
    /// PatientNumber is the final guarantee against duplicates. For the first patient of a year there is
    /// no row to lock yet, so two registrations at that exact moment can deadlock; MySQL then rolls one
    /// back and the caller retries it (<see cref="Db.InTransactionWithRetryAsync{T}"/>, <see cref="IsRetryable"/>).
    /// </summary>
    public static async Task<string> NextAsync(MySqlConnection connection, MySqlTransaction transaction, CancellationToken cancellationToken = default)
    {
        var prefix = $"P-{DateTime.Today.Year}-";
        await using var command = Db.Command(connection, """
            SELECT COALESCE(MAX(CAST(SUBSTRING(PatientNumber, @start_pos) AS UNSIGNED)), 0)
            FROM patient
            WHERE PatientNumber LIKE @prefix_like
            FOR UPDATE;
            """, transaction, ("@start_pos", prefix.Length + 1), ("@prefix_like", prefix + "%"));
        var next = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken) ?? 0) + 1;
        return $"{prefix}{next:0000}";
    }

    /// <summary>How many times a patient registration is attempted when it collides with another one.</summary>
    public const int MaxAttempts = 3;

    /// <summary>
    /// Deadlock / lock wait timeout (the transaction was rolled back and can simply be run again), or a
    /// duplicate patient number from a registration that committed at the same moment.
    /// </summary>
    public static bool IsRetryable(MySqlException ex) =>
        ex.ErrorCode is MySqlErrorCode.LockDeadlock or MySqlErrorCode.LockWaitTimeout
        || (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry && ex.Message.Contains("PatientNumber", StringComparison.OrdinalIgnoreCase));
}
