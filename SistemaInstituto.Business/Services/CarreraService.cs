//SERVICIO PARA GESTIONAR LAS CARRERAS DE LA INSTITUCIÓN
using SistemaInstituto.Data.Repositories;
using SistemaInstituto.Entities.Models;



namespace SistemaInstituto.Business.Services
{
    public class CarreraService
    {
        // Objeto de acceso a datos para carreras
        CarreraRepository repository = new CarreraRepository();


        public List<Carrera> ListarCarreras()
        {
            // Llama al método del repositorio para obtener la lista de carreras
            return repository.ListarCarreras();
        }
    }
}
