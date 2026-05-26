
namespace SistemaInstituto.Entities.Models
{
    public class Estudiante
    {
        // atributos
        public int IdEstudiante { get; set; }

        public string Nombres { get; set; } = "";

        public int Edad { get; set; } 

        public int IdCarrera { get; set;} 
    }
}
