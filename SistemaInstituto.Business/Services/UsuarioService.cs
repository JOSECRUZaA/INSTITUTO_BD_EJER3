//SERVICES USUARIO SERVICE.CS
using SistemaInstituto.Data.Repositories;
using SistemaInstituto.Entities.Models;

namespace SistemaInstituto.Business.Services
{
    public class UsuarioService
    {
        //Objeto de acceso a datos
        UsuarioRepository respository = new UsuarioRepository();

        public bool Login(Usuario usuario) 
        { 
            //La capa Business llar al Repository para valida el usuario y password
            return respository.Login(usuario);
        }
    }
}
