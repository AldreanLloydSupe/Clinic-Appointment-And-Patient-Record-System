using System;
using System.Configuration;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ClinicDB"].ConnectionString;

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}