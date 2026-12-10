
using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace LodgeLink
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            ConfigurationManager
            .ConnectionStrings["LodgeLinkDB"]?.ConnectionString;

        public static SqlConnection GetConnection()
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "LodgeLinkDB connection string was not found in App.config.");
            }

            return new SqlConnection(connectionString);
        }

        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();

                    message = "Successfully connected to LodgeLinkDB!";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Database connection failed: " + ex.Message;
                return false;
            }
        }
    }
}
