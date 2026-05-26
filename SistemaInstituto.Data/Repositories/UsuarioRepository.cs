using Microsoft.Data.SqlClient;
using SistemaInstituto.Data.Conexion;
using SistemaInstituto.Entities.Models;
using System.Data;

namespace SistemaInstituto.Data.Repositories
{
    public class UsuarioRepository
    {
        //Objeto para conectarse la base de datos
        ConexionDB conexion = new ConexionDB();

        //Método que devuelve el estado de un usuario para conectar se a la BD
        public bool Login(Usuario usuario)
        {

            // using cierra automáticamente la conexión al finalizar el bloque
            using (SqlConnection conn = conexion.GetConnection())
            {
                // Abrir conexión SQL Server
                conn.Open();

                // Ejecutar Stored Procedure
                SqlCommand cmd = new SqlCommand("sp_login_usuario", conn);

                // Indica que el comando es un SP y no un SELECT normal
                cmd.CommandType = CommandType.StoredProcedure;

                // Enviar parámetro @usuario al SP
                cmd.Parameters.AddWithValue("@usuario", usuario.User);

                // Enviar parámetro @password al SP
                cmd.Parameters.AddWithValue("@password", usuario.Password);

                // Ejecuta la consulta y lee resultados
                SqlDataReader dr = cmd.ExecuteReader();

                // HasRows devuelve true si existe al menos un registro
                return dr.HasRows;
            }
        }
    }
}
