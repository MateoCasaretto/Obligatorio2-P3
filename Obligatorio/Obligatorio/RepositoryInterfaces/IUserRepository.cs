using Obligatorio.Entities;
using Obligatorio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.RepositoryInterfaces
{
    public interface IUserRepository : IRepository<Usuario>
    {
        //TODO --- Declarar metodo para encontrar por ID/NOMBRE!! 
        public Usuario Login(string email, string contrasena);
        public void ResetarContrasena(int idUsuario);
    }
}
