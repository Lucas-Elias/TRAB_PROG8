using System.Data.SqlClient;

namespace SistemaCursos.DAL
{
    public class Conexao
    {
        private static string connString =
            "Server=localhost;Database=faculdade;User Id=sa;Password=1234;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            var conn = new SqlConnection(connString);
            conn.Open();
            return conn;
        }
    }
}
