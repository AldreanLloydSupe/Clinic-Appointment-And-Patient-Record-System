using System.Configuration;

namespace Clinic_Appoinment_And_Patient_Record_System;

public static class DatabaseSettings
{
    public static string MySqlConnectionString =>
        ConfigurationManager.ConnectionStrings["ClinicDB"]?.ConnectionString
        ?? throw new InvalidOperationException("The ClinicDB MySQL connection entry is missing from App.config.");

    public static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["SQLServerConnection"]?.ConnectionString
        ?? throw new InvalidOperationException("The SQLServerConnection entry is missing from App.config.");
}
