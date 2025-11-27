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
    public class VerTodosLosUsuariosCU : IVerTodosLosUsuarios
    {
        private IUserRepository _repositorio;
        public VerTodosLosUsuariosCU(IUserRepository repositorio)
        {
            _repositorio = repositorio;
        }
        public List<UsuarioDTO> verTodosLosUsuarios()
        {
            return _repositorio.FindAll().Select(
                     usuario => UsuarioMapper.ToDTO(usuario)
                 ).ToList();
        }
    }
}
