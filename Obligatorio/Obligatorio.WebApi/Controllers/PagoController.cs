using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.Entities;
using Obligatorio.Exceptions;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu;

namespace Obligatorio.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PagoController : ControllerBase
    {
        private IObtenerPagoPorId _obtenerPagoPorId;
        private IObtenerPagosPorUsuario _obtenerPagosPorUsuario;

        private IAddRecurrente _addRecurrente;
        private IAddUnico _addUnico; 

        public PagoController(IObtenerPagoPorId obtenerPagoPorId, IAddRecurrente addRecurrente, IAddUnico addUnico, IObtenerPagosPorUsuario obtenerPagosPorUsuario)
        {
            this._obtenerPagoPorId = obtenerPagoPorId;
            _addRecurrente = addRecurrente;
            _addUnico = addUnico;
            _obtenerPagosPorUsuario = obtenerPagosPorUsuario;
        }

        [HttpGet("{id}", Name = "GetPagoPorId")] //Ponemos "Parametros" para poder agregar en la Url el id de un pago
        [ProducesResponseType(typeof(PagoDTO),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<PagoDTO> GetPagoPorId(int id)
        {
            try
            {
                PagoDTO pago = _obtenerPagoPorId.ObtenerPagoPorId(id);
                if(pago == null)
                {
                    return NotFound();
                }
                return Ok(pago);
            }
            catch (Exception ex) //Deberia ir un PagoException
            {
                return BadRequest(ex.Message);
            }
            
        }

        [HttpGet]
        public ActionResult<PagoDTO> ObtenerPagosPorUsuario(int id)
        {
            if (id == null) return BadRequest("Error en los datos enviados");
            try
            {
                List<PagoDTO> pagos = _obtenerPagosPorUsuario.ObenerPagosPorUsuario(id);
                return Ok(pagos);
            }
            catch (PagoException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost]
        public IActionResult AltaPago([FromBody] PagoDTO? pago)
        {
            if(pago == null) return BadRequest("No se proporcionaron datos para el alta");

            if (pago.tipo != "Unico" && pago.tipo != "Recurrente") return BadRequest("Tipo de pago inválido");

            try
            {
                if(pago.tipo == "Unico")
                {
                    _addUnico.AlataPagoUnico(pago);
                }
                else if(pago.tipo == "Recurrente")
                {
                    _addRecurrente.AltaPagoRecurrente(pago);
                }
            }catch(PagoException ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return StatusCode(500, "Error interno del servidor");
            }
            //PagoDTO pagoCreado = _obtenerPagoPorId.ObtenerPagoPorId(pago.Id);

            return CreatedAtRoute("GetPagoPorId", new { id = pago.Id }, pago);

        }
    }
}
