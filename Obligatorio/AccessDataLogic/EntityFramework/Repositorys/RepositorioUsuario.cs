using Obligatorio.Entities;
using Obligatorio.Exceptions;
using Obligatorio.RepositoryInterfaces;
using Obligatorio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessDataLogic.EntityFramework.Repositorys
{
    public class RepositorioUsuario : IUserRepository
    {

        private ObligatorioContext _context;

        public RepositorioUsuario(ObligatorioContext context)
        {
            this._context = context;
        }
        public void Add(Usuario newValue)
        {
            try
            {
                newValue.Email = new EmailVO(newValue.Nombre, newValue.Apellido);

                if(_context.Usuarios.Any(u => u.Email.Email == newValue.Email.Email))
                {
                    newValue.Email.AgregarNumeroRandom();
                }

                _context.Usuarios.Add(newValue);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar el usuario", ex);
            }
        }

        public IEnumerable<Usuario> FindAll()
        {
            return _context.Usuarios;
        }

        public Usuario FindByID(int id)
        {
            throw new NotImplementedException();
        }

        public Usuario Login(string email, string contrasena)
        {
            return _context.Usuarios
                .Where(usuario => usuario.Contrasena == contrasena && usuario.Email.Email == email)
                .FirstOrDefault();  
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void ResetarContrasena(int idUsuario)
        {
            Usuario userAResetear = _context.Usuarios.FirstOrDefault(u => u.Id == idUsuario);

            if(userAResetear == null)
            {
                throw new UsuarioException("Error con el usuario");
            }

            userAResetear.GenerarNuevaContrasena();

            _context.Usuarios.Update(userAResetear);
            _context.SaveChanges();
        }

        public void Update(Usuario value)
        {
            throw new NotImplementedException();
        }
    }
}
