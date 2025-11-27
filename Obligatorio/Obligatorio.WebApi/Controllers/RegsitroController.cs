using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;

namespace ObligatorioWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RegsitroController : ControllerBase
    {
        private IObtenerRegistrosPorGasto _ObtenerRegistrosPorGasto;

        public RegsitroController(IObtenerRegistrosPorGasto ObtenerRegistrosPorGasto)
        {
            _ObtenerRegistrosPorGasto = ObtenerRegistrosPorGasto;
        }

        [HttpGet]
        public IActionResult ObtenerRegistroPorGasto(int id)
        {
            if (id <= 0) return BadRequest("El id no es correcto");

            try
            {
                List<RegistroDTO> registros = _ObtenerRegistrosPorGasto.ObtenerRegistrosPorGasto(id);
                return Ok(registros);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}
