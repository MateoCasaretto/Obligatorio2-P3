using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;
using Obligatorio.LogicaAplicacion.Mappers;
using Obligatorio.RepositoryInterfaces;
using Obligatorio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.CasoDeUso.UsuarioCU
{
    public class LoginUsuarioCU : ILoginUsuario
    {
        private IUserRepository _repositorio;
        public LoginUsuarioCU(IUserRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public UsuarioDTO Login(string email, string contrasena)
        {
            Usuario logueado = this._repositorio.Login(email, contrasena);
            UsuarioDTO toReturn = UsuarioMapper.ToDTO(logueado);
            return toReturn;
        }
    }
}
