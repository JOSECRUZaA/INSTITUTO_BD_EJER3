using Microsoft.Data.SqlClient;

namespace SistemaInstituto.Data.Conexion
{
    public class ConexionDB
    {
        // Cadena de conexión a SQL Server
        // Server=.  -> servidor local
        // Database -> nombre de la base de datos
        // Trusted_Connection=True -> autenticación de Windows
        // TrustServerCertificate=True -> evita errores SSL locales
        private string cadena =
              @"Server=.; Database=InstitutoDB; Trusted_Connection=True; TrustServerCertificate=True;";


        public SqlConnection GetConnection()
        {
            // Retorna un objeto de conexión SQL Server
            return new SqlConnection(cadena);
        }
    }

}
