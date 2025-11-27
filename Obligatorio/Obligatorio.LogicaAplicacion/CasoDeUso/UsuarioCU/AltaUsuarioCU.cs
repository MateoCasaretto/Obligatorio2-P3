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
    public class AltaUsuarioCU : IAaltaUsuario
    {
        private IUserRepository _repositorio;
        public AltaUsuarioCU(IUserRepository repositorio)
        {
            _repositorio = repositorio;
        }
        public void AltaUsuario(UsuarioDTO usuarioDto)
        {
            Usuario usuario = UsuarioMapper.FromDTO(usuarioDto);
            usuario.Validar();
            _repositorio.Add(usuario);
        }
    }
}
