// --- MODEL DE LA CLASE MATERIA ---
// ruta del proyecto: SistemaInstituto.Entities
namespace SistemaInstituto.Entities.Models
{
    // clase que representa la tabla materia
    public class Materia
    {
     
        // ATRIBUTOS / PROPIEDADES DE LA TABLA MATERIA
       

        // id de la materia
        // corresponde a la columna: id_materia
        public int IdMateria { get; set; }

        // nombre de la materia
        // corresponde a la columna: nombre_materia
        public string NombreMateria { get; set; } = "";

        // id de la carrera a la que pertenece la materia
        // corresponde a la columna: id_carrera
        public int IdCarrera { get; set; }
    }
}