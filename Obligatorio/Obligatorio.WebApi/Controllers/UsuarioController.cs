using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.Entities;
using Obligatorio.Exceptions;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Obligatorio.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private ILoginUsuario _LoginUsuarioCu;
        private IUpdateContrasena _UpdateContrasenaCU;
        private IVerTodosLosUsuarios _VerTodosLosUsuarios;

        public UsuarioController(ILoginUsuario loginUsuarioCu, IUpdateContrasena updateContrasenaCU, IVerTodosLosUsuarios verTodosLosUsuarios)
        {
            _LoginUsuarioCu = loginUsuarioCu;
            _UpdateContrasenaCU = updateContrasenaCU;
            _VerTodosLosUsuarios = verTodosLosUsuarios;
        }

        [HttpGet]
        [Authorize]
        public ActionResult VerTodosLosUsuarios()
        {
            try
            {
                IEnumerable<UsuarioDTO> usuarios = _VerTodosLosUsuarios.verTodosLosUsuarios();
                return Ok(usuarios);
            }
            catch (UsuarioException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost("login")]//VER DE HACER EL LOGIN SIMPLEMENTE PASANDOLE EL USUARIODTO
        public ActionResult Login([FromBody] LoginDTO dto)
        {
            if (dto== null) return BadRequest("No se proporcionaron datos correctos para el login");

            try
            {
                UsuarioDTO usuario = _LoginUsuarioCu.Login(dto.Email, dto.Contrasena);

                if (usuario == null) return Unauthorized("Credenciales incorrectas");

                string token = TokenHandler.GenerarToken(usuario);

                usuario.Token = token;

                return Ok(usuario);
                //Session.SetString("nombre", logueado.Nombre);
                //Session.SetString("rol", logueado.Rol.ToString());//Hacemos un ToString para tener el Rol en string
                //Session.SetInt32("usuarioId", logueado.Id);
            }
            catch(UsuarioException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Ocurrió un error inesperado. Intente nuevamente más tarde");
            }
        }

        [HttpPut]
        [Authorize]
        public ActionResult UpdateContrasena(int id)
        {
            if (id <= 0) return BadRequest("El id es incorrecto");

            try
            {
                _UpdateContrasenaCU.UpdateContrasenaUsuario(id);
                return Ok();
            }
            catch (UsuarioException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Ocurrió un error inesperado. Intente nuevamente más tarde");
            }
        }
    }
}
