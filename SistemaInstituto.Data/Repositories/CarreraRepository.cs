// --------------CARRERA REPOSITORY----------------

// esta capa se enlaza con el gestor de base de datos, es decir, con el SQL Server,
// y se encarga de ejecutar los procedimientos almacenados (SP) que se encuentran en
// la base de datos. En este caso, el UsuarioRepository tiene un método Login que ejecuta
// el SP sp_login_usuario para verificar las credenciales del usuario. El CarreraRepository,
// aunque está vacío por ahora, se utilizará para manejar las operaciones relacionadas con la entidad Carrera en la base de datos.

using Microsoft.Data.SqlClient;
using SistemaInstituto.Data.Conexion;
using SistemaInstituto.Entities.Models;

namespace SistemaInstituto.Data.Repositories
{
    public class CarreraRepository
    {
        // OBJETO PARA CONECTARSE A LA BASE DE DATOS SQL SERVER
        ConexionDB conexion = new ConexionDB();

        //metodo listar carreras
        public List<Carrera> ListarCarreras()
        {
            //lista donde se almacenara todas las carreras obtenidas de la base de datos
            List<Carrera> lista = new List<Carrera>();
            //using cierra automaticamente la conexion a la base de datos una vez que se haya ejecutado el bloque de codigo
            using (SqlConnection conn = conexion.GetConnection())
            {
                // abrir la conexion a la base de datos
                conn.Open();
                //consulta sql para listar las carreras, se ejecuta el procedimiento almacenado sp_listar_carreras
                string sql = "SELECT * FROM Carrera";
                // Objeto para  ejecutar consultas sql
                SqlCommand cmd = new SqlCommand(sql, conn);
                // ejecuta la consulta y obtiene resultados en un SqlDataReader
                SqlDataReader dr = cmd.ExecuteReader();
                // recorre todos los registros obtenidos

                while (dr.Read())
                {
                    // crea un objeto Carrera con los datos obtenidos de la base de datos
                    Carrera carrera = new Carrera();
                    //obtiene y conviert  id_carrera en entero
                    carrera.IdCarrera = Convert.ToInt32(dr["id_carrera"]);
                    //obtener nombre de la carrera
                    carrera.Nombre = dr["nombre_carrera"].ToString(); //43
                    //agregamos objeto a la lista
                    lista.Add(carrera);


                }

            }
            // retornar  lista de carreras
            return lista;
        }

    }
}
