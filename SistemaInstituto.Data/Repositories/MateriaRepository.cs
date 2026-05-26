//   MATERIA REPOSITORY.CS
using Microsoft.Data.SqlClient; // para conectarse a SQL Server
using SistemaInstituto.Data.Conexion; // para usar la clase de conexión a la base de datos  
using SistemaInstituto.Entities.Models; // para usar el modelo de Materia
using System.Data; // para usar DataTable
// Ruta del proyecto: SistemaInstituto.Data/Repositories/MateriaRepository.cs
namespace SistemaInstituto.Data.Repositories
{
    public class MateriaRepository
    {
        //procedimientos almacenados
        //objeto de conexion a sql server
        ConexionDB conexion = new ConexionDB();

        //  METODO PARA LISTAR MATERIAS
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
                SqlDataAdapter da = new SqlDataAdapter("sp_listar_materias", conn);

                //select command indica que es un store procedure
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                //llenar la tabla en memoria
                da.Fill(tabla);
            }
            return tabla;

        }
        //METODO PARA INSERTAR MATERIA
        public void Insertar(Materia mat)
        {
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();
                //ejecutar store procedure para insertar materias
                SqlCommand cmd = new SqlCommand("sp_insertar_materia", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                //Enviar datos al store procedure
                cmd.Parameters.AddWithValue("@nombre_materia", mat.NombreMateria);
                cmd.Parameters.AddWithValue("@id_carrera", mat.IdCarrera);
                //EJECUTAR EL COMANDO
                cmd.ExecuteNonQuery();

            }


        }

        // METODO PARA EDITAR MATERIAS
        public void Editar(Materia mat)
        {
            // using cierra automaticamente la conexion
            // a la base de datos al finalizar el bloque
            using (SqlConnection conn = conexion.GetConnection())
            {
                // abrir conexion a sql server
                conn.Open();

                // objeto SqlCommand para ejecutar
                // el procedimiento almacenado
                SqlCommand cmd = new SqlCommand("sp_editar_materia", conn);

                // indicar que se trabajara
                // con un Stored Procedure
                cmd.CommandType = CommandType.StoredProcedure;

                // enviar los parametros al stored procedure

                // enviar id del materia a editar
                cmd.Parameters.AddWithValue("@id_materia", mat.IdMateria);

                // enviar nombre del materia
                // debe coincidir exactamente con el SP (@nombre)
                cmd.Parameters.AddWithValue("@nombre_materia", mat.NombreMateria);

                // enviar id de la carrera seleccionada
                cmd.Parameters.AddWithValue("@id_carrera", mat.IdCarrera);

                // ejecutar el procedimiento almacenado
                cmd.ExecuteNonQuery();
            }
        }
        // METODO PARA ELIMINAR MATERIA
        public void Eliminar(int id)
        {
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();
                //ejecutar store procedure para eliminar materias
                SqlCommand cmd = new SqlCommand("sp_eliminar_materia", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                //Enviar id  del materia a eliminar al store procedure
                cmd.Parameters.AddWithValue("@id_materia", id);
                //EJECUTAR EL COMANDO
                cmd.ExecuteNonQuery();
            }
        }
        // METODO PARA BUSCAR MATERIA POR NOMBRE

        public DataTable Buscar(string texto)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = conexion.GetConnection())
            {
                conn.Open();

                //ejecutar store procedure para buscar materias por nombre
                SqlDataAdapter da = new SqlDataAdapter("sp_buscar_materia", conn);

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
