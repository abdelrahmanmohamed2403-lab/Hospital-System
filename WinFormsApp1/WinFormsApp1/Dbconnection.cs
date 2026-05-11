using System.Data.SqlClient;

namespace ConsoleApp1
{
    internal class DBConnection
    {
        private static readonly string _connectionString =
            "Server=MESHA\\SQLEXPRESS;Database=HospitalSystem;Trusted_Connection=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}