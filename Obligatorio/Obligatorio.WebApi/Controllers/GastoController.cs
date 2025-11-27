using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplicacion.CasoDeUso.RegistroCU;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;

namespace Obligatorio.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GastoController : ControllerBase
    {
        private IVerTodosLosGastos _VerTodosLosGastos;

        public GastoController(IVerTodosLosGastos VerTodosLosGastos)
        {
            _VerTodosLosGastos = VerTodosLosGastos;
        }

        [HttpGet]
        public IActionResult ObtenerTodosLosGastos()
        {
            try
            {
                IEnumerable<GastoDTO> gastos = _VerTodosLosGastos.VerTodosLosGastos();
                return Ok(gastos);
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
