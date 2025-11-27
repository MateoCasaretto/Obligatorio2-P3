using Azure;
using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.Mappers
{
    public class PagoMapper
    {
        public static PagoDTO ToDTO(Pago pago)
        {
            if (pago == null) return null;
            UsuarioDTO userDto = null;
            if (pago.Usuario != null)
            {
                userDto = UsuarioMapper.ToDTO(pago.Usuario); 
            }

            GastoDTO gastoDTO = null;
            if (pago.Gasto != null)
            {
                gastoDTO = GastoMapper.ToDTO(pago.Gasto);
            }


            return new PagoDTO
            {
                Id = pago.Id,
                metodoPago = pago.metodoPago,
                Gasto = gastoDTO,
                usuarioId = pago.usuarioId,   
                Description = pago.Description,
                tipo = pago.GetType().Name,
                Desde = pago.ObtenerFechaDesde(),
                Hasta = pago.ObtenerFechaHasta(),
                FechaDePago = pago.ObtenerFechaPago(),
                Usuario = userDto,
                MontoPago = pago.MontoPago,
                MontoRestanteAPagar = pago.CalcularRestanteAPagar(),
                ReciboDePago = pago.ObtenerNumeroRecibo()
            };
        }
        

        public static Pago ToUnico(PagoDTO dto)
        {
            return new Unico
            {
                Id = dto.Id,
                metodoPago = dto.metodoPago,
                usuarioId = dto.usuarioId,
                gastoId = dto.gastoId,
                Description = dto.Description,
                FechaDePago = dto.FechaDePago,
                MontoPago = dto.MontoPago,
                MontoRestanteAPagar = dto.MontoRestanteAPagar,
                NumeroRecibo = dto.ReciboDePago
                
            };
        }

        public static Pago ToRecurrente(PagoDTO dto)
        {
            return new Recurrente
            {
                Id = dto.Id,
                metodoPago = dto.metodoPago,
                gastoId = dto.gastoId,
                usuarioId = dto.usuarioId,
                Description = dto.Description,
                Desde = dto.Desde,
                Hasta = dto.Hasta,
                MontoPago = dto.MontoPago,
                MontoRestanteAPagar = dto.MontoRestanteAPagar

            };
        }
    }
}
