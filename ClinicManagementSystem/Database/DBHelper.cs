using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Database
{
    public static class DBHelper
    {
        public static string ConnectionString =>
            LocalConfig.IsConfigured && !string.IsNullOrEmpty(LocalConfig.ConnectionString)
                ? LocalConfig.ConnectionString
                : "Server=.\\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(string connectionString)
        {
            try
            {
                using var con = new SqlConnection(connectionString);
                con.Open();
                return true;
            }
            catch { return false; }
        }
    }
}