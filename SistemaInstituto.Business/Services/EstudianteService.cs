//  ESTUDIANTE SERVICE.CS

using System.Data;
using SistemaInstituto.Data.Repositories;
using SistemaInstituto.Entities.Models;

namespace SistemaInstituto.Business.Services
{
    // =========================================
    // CAPA BUSINESS / SERVICES
    // =========================================
    // Esta capa contiene la lógica del negocio.
    // Se comunica entre la UI y el Repository.

    public class EstudianteService
    {
        // =========================================
        // INSTANCIA DEL REPOSITORY
        // =========================================

        // Objeto que accede a la capa Data
        private EstudianteRepository repository = new EstudianteRepository();

        // =========================================
        // LISTAR ESTUDIANTES
        // =========================================

        public DataTable Listar()
        {
            // Solicita al repository la lista de estudiantes
            return repository.Listar();
        }

        // =========================================
        // INSERTAR ESTUDIANTE
        // =========================================

        public void Insertar(Estudiante est)
        {
            // Envía el estudiante al repository para guardar
            repository.Insertar(est);
        }

        // =========================================
        // EDITAR ESTUDIANTE
        // =========================================

        public void Editar(Estudiante est)
        {
            // Envía datos modificados al repository
            repository.Editar(est);
        }

        // =========================================
        // ELIMINAR ESTUDIANTE
        // =========================================

        public void Eliminar(int id)
        {
            // Envía el ID al repository para eliminar
            repository.Eliminar(id);
        }

        // =========================================
        // BUSCAR ESTUDIANTE
        // =========================================

        public DataTable Buscar(string texto)
        {
            // Envía texto al repository para buscar estudiantes
            return repository.Buscar(texto);
        }
    }
}