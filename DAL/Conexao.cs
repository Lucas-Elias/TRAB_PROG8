using System.Data.SqlClient;

namespace SistemaCursos.DAL
{
    public class Conexao
    {
        private static string connString =
            "Server=tcp:trabalho-fatec-eastus.database.windows.net,1433;" +
            "Database=db-faculdade-trabalho-ze;" +
            "User Id=AlunoFatec;" +
            "Password=F@tec@123;" +
            "Encrypt=True;" +
            "TrustServerCertificate=False;" +
            "Connection Timeout=30;";

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(connString);
            conn.Open();
            return conn;
        }
    }
}
