// MATERIA SERVICE
// Esta clase se encarga de la lógica del negocio relacionada con las materias.
// RUTA: SistemaInstituto.Business/Services/MateriaService.cs
using SistemaInstituto.Data.Repositories;// para acceder a los métodos del repository
using SistemaInstituto.Entities.Models;// para usar el modelo de Materia
using System.Data;// para usar DataTable en el método Listar

namespace SistemaInstituto.Business.Services

{
    // =========================================
    // CAPA BUSINESS / SERVICES
    // =========================================
    // Esta capa contiene la lógica del negocio.
    // Se comunica entre la UI y el Repository.
    public class MateriaService
    {
        // INSTANCIA DEL REPOSITORY
   

        // Objeto que accede a la capa Data
        private MateriaRepository repository = new MateriaRepository();

        // LISTAR MATERIAS
        
        public DataTable Listar()
        {
            // Solicita al repository la lista de materias
            return repository.Listar();
        }

        
        // INSERTAR MATERIA 
        public void Insertar(Materia mat)
        {
            // Envía la materia al repository para guardar
            repository.Insertar(mat);
        }

        // =========================================
        // EDITAR MATERIA
        // =========================================

        public void Editar(Materia mat)
        {
            // Envía datos modificados al repository
            repository.Editar(mat);
        }

        // ELIMINAR MATERIA
        public void Eliminar(int id)
        {
            // Envía el ID al repository para eliminar
            repository.Eliminar(id);
        }

        // BUSCAR MATERIA
        public DataTable Buscar(string texto)
        {
            // Envía texto al repository para buscar estudiantes
            return repository.Buscar(texto);
        }

    }
}
