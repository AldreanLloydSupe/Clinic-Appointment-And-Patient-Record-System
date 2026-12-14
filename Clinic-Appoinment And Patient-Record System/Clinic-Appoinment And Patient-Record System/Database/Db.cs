using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Small helper around MySqlConnector for the ClinicDB MySQL database.
/// Every call opens its own pooled connection, so it is safe to use from any form.
/// Parameters are passed as ("@name", value) tuples; null values are sent as SQL NULL.
/// </summary>
public static class Db
{
    public static async Task<MySqlConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new MySqlConnection(DatabaseSettings.MySqlConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    public static MySqlCommand Command(MySqlConnection connection, string sql, MySqlTransaction? transaction, params (string Name, object? Value)[] parameters)
    {
        var command = new MySqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
        return command;
    }

    public static async Task<List<T>> QueryAsync<T>(string sql, Func<DbDataReader, T> map, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, sql, null, parameters);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<T>();
        while (await reader.ReadAsync())
        {
            rows.Add(map(reader));
        }
        return rows;
    }

    public static async Task<T?> QuerySingleAsync<T>(string sql, Func<DbDataReader, T> map, params (string Name, object? Value)[] parameters) where T : class
    {
        var rows = await QueryAsync(sql, map, parameters);
        return rows.Count > 0 ? rows[0] : null;
    }

    public static async Task<int> ExecuteAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, sql, null, parameters);
        return await command.ExecuteNonQueryAsync();
    }

    /// <summary>Runs an INSERT and returns the new AUTO_INCREMENT id.</summary>
    public static async Task<long> InsertAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, sql, null, parameters);
        await command.ExecuteNonQueryAsync();
        return command.LastInsertedId;
    }

    public static async Task<object?> ScalarAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        await using var connection = await OpenAsync();
        await using var command = Command(connection, sql, null, parameters);
        var result = await command.ExecuteScalarAsync();
        return result is DBNull ? null : result;
    }

    /// <summary>Runs several statements in one transaction; rolls back if the callback throws.</summary>
    public static async Task<T> InTransactionAsync<T>(Func<MySqlConnection, MySqlTransaction, Task<T>> work)
    {
        await using var connection = await OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var result = await work(connection, transaction);
        await transaction.CommitAsync();
        return result;
    }

    /// <summary>
    /// Like <see cref="InTransactionAsync{T}"/>, but runs <paramref name="work"/> again (up to
    /// <see cref="PatientNumbers.MaxAttempts"/> times) when MySQL rolls it back because it collided with
    /// another transaction. Used where patients are created, so simultaneous registrations never fail.
    /// </summary>
    public static async Task<T> InTransactionWithRetryAsync<T>(Func<MySqlConnection, MySqlTransaction, Task<T>> work)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await InTransactionAsync(work);
            }
            catch (MySqlException ex) when (attempt < PatientNumbers.MaxAttempts && PatientNumbers.IsRetryable(ex))
            {
                await Task.Delay(50 * attempt);
            }
        }
    }

    // Null-safe reader helpers (ClinicDB columns are mostly nullable).
    public static string Str(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal)) ?? string.Empty;
    }

    public static int Int(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));
    }

    public static int? NullableInt(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : Convert.ToInt32(reader.GetValue(ordinal));
    }

    public static decimal Dec(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0m : Convert.ToDecimal(reader.GetValue(ordinal));
    }

    public static bool Bool(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return !reader.IsDBNull(ordinal) && Convert.ToInt32(reader.GetValue(ordinal)) != 0;
    }

    public static DateTime? Date(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : Convert.ToDateTime(reader.GetValue(ordinal));
    }

    /// <summary>Reads a MySQL TIME column (returned as TimeSpan).</summary>
    public static TimeSpan? Time(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : (TimeSpan)reader.GetValue(ordinal);
    }
}
