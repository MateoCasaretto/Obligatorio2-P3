using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.Mappers
{
    public class GastoMapper
    {
        public static Gasto FromDTO (GastoDTO dto)
        {
            return new Gasto
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
        }

        public static GastoDTO ToDTO(Gasto gasto)
        {
            return new GastoDTO
            {
                Id = gasto.Id,
                Name = gasto.Name,
                Description = gasto.Description
            };
        }
    }
}
