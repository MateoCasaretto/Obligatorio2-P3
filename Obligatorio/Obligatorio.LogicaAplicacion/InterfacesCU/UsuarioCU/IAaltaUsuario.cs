using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU
{
    public interface IAaltaUsuario
    {

        public void AltaUsuario(UsuarioDTO usuario);

    }
}
