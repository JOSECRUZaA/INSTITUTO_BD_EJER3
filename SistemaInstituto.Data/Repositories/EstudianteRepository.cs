
// ------------- ESTUDIANTE REPOSITORY -------------

using Microsoft.Data.SqlClient;
using SistemaInstituto.Data.Conexion;
using SistemaInstituto.Entities.Models;
using System.Data;
using System.Reflection.Metadata.Ecma335;

namespace SistemaInstituto.Data.Repositories
{
    public class EstudianteRepository
    {
        // procedimientos alamcenados
        //objeto de conexion a sql server
        ConexionDB conexion = new ConexionDB();


        //  METODO PARA LISTAR ESTUDIANTES
        public DataTable Listar()
        {
            // database alamcenara  los registros
            DataTable tabla = new DataTable();

            // using cierra automaticamente la conexion a la base de datos una vez que se haya ejecutado el bloque de codigo
            using (SqlConnection conn = conexion.GetConnection())
            {
                // abrir la conexion a la base de datos
                conn.Open();
                //sqladapter ejecutar consultas y  llenar tablas en memeria
                SqlDataAdapter da = new SqlDataAdapter("sp_listar_estudiantes", conn);

                //select command indica que es un store procedure
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                //llenar la tabla en memoria
                da.Fill(tabla);
            }
            return tabla;

        }
        //METODO PARA INSERTAR ESTUDIANTES
        public void Insertar(Estudiante est)
        {
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();
                //ejecutar store procedure para insertar estudiantes
                SqlCommand cmd = new SqlCommand("sp_insertar_estudiante", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                //Enviar datos al store procedure
                cmd.Parameters.AddWithValue("@nombre", est.Nombres);
                cmd.Parameters.AddWithValue("@edad", est.Edad);
                cmd.Parameters.AddWithValue("@id_carrera", est.IdCarrera);
                //EJECUTAR EL COMANDO
                cmd.ExecuteNonQuery();

            }


        }

        // METODO PARA EDITAR ESTUDIANTES
        public void Editar(Estudiante est)
        {
            // using cierra automaticamente la conexion
            // a la base de datos al finalizar el bloque
            using (SqlConnection conn = conexion.GetConnection())
            {
                // abrir conexion a sql server
                conn.Open();

                // objeto SqlCommand para ejecutar
                // el procedimiento almacenado
                SqlCommand cmd = new SqlCommand("sp_editar_estudiante", conn);

                // indicar que se trabajara
                // con un Stored Procedure
                cmd.CommandType = CommandType.StoredProcedure;

                // enviar los parametros al stored procedure

                // enviar id del estudiante a editar
                cmd.Parameters.AddWithValue("@id_estudiante", est.IdEstudiante);

                // enviar nombre del estudiante
                // debe coincidir exactamente con el SP (@nombre)
                cmd.Parameters.AddWithValue("@nombre", est.Nombres);

                // enviar edad del estudiante
                cmd.Parameters.AddWithValue("@edad", est.Edad);

                // enviar id de la carrera seleccionada
                cmd.Parameters.AddWithValue("@id_carrera", est.IdCarrera);

                // ejecutar el procedimiento almacenado
                cmd.ExecuteNonQuery();
            }
        }
        // METODO PARA ELIMINAR ESTUDIANTE
        public void Eliminar(int id)
        {
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();
                //ejecutar store procedure para eliminar estudiantes
                SqlCommand cmd = new SqlCommand("sp_eliminar_estudiante", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                //Enviar id  del estudiante a eliminar al store procedure
                cmd.Parameters.AddWithValue("@id_estudiante", id);
                //EJECUTAR EL COMANDO
                cmd.ExecuteNonQuery();
            }
        }
        // METODO PARA BUSCAR ESTUDIANTE POR NOMBRE

        public DataTable Buscar(string texto)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();

                //ejecutar store procedure para buscar estudiantes por nombre
                SqlDataAdapter da = new SqlDataAdapter("sp_buscar_estudiante", conn);

                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                //Enviar el nombre a buscar al store procedure
                da.SelectCommand.Parameters.AddWithValue("@texto", texto);
                //llenar la tabla en memoria con los resultados de la busqueda
                da.Fill(tabla);
            }
            return tabla;
        }
    }

}