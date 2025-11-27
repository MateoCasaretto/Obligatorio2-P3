using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.Mappers
{
    public class EquipoMapper
    {
        public static Equipo FromDTO(EquipoDTO dto)
        {
            return new Equipo
            {
                Id = dto.Id,
                Name = dto.Name,
                Usuarios = dto.usuarioDTOs
                        .Select(u => UsuarioMapper.FromDTO(u))
                        .ToList()
            };
        }
        public static EquipoDTO ToDTO(Equipo equipo)
        {
            if (equipo == null)
            {
                return null;
            }

            return new EquipoDTO
            {
                Id = equipo.Id,
                Name = equipo.Name,
                usuarioDTOs = equipo.Usuarios
                            .Select(u => UsuarioMapper.ToDTO(u))
                            .ToList()
            };
        }
    }
}
