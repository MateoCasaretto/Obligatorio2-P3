using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.UsuarioCU
{
    public class UpdateContrasena : IUpdateContrasena
    {
        private IUserRepository _repositorio;
        public UpdateContrasena(IUserRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public void UpdateContrasenaUsuario(int id)
        {
            _repositorio.ResetarContrasena(id);
        }
    }
}
