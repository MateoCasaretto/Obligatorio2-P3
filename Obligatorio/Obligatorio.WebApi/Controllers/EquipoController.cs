using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.Exceptions;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.EquipoCU;

namespace Obligatorio.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EquipoController : ControllerBase
    {
        private IBuscarEquipoPorMonto _BuscarEquipoPorMonto;

        public EquipoController(IBuscarEquipoPorMonto buscarEquipoPorMonto)
        {
            _BuscarEquipoPorMonto = buscarEquipoPorMonto;
        }

        [HttpGet("equipoMonto")]
        public IActionResult BuscarEquipoPorMonto(int monto)
        {
            if (monto <= 0) return BadRequest("El monto debe ser mayor que cero.");
            try
            {
                List<EquipoDTO> equipos = _BuscarEquipoPorMonto.buscarEquipoPorMonto(monto);
                return Ok(equipos);
            }catch (EquipoException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }

}
