using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU
{
    public interface ILoginUsuario
    {
        public UsuarioDTO Login(string email, string contrasena);
    }
}
