using Microsoft.Data.SqlClient;

namespace CrochetBusinessApp
{
    public class Database
    {
        private string connectionString =
            @"Server=.\SQLEXPRESS;Database=CrochetBusinessDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
