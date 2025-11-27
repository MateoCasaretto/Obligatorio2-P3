using Obligatorio.Entities;
using Obligatorio.LogicaAplicacion.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.Mappers
{
    public class RegistroMapper
    {
        public static Registro FromDTO(RegistroDTO dto)
        {
            
            return new Registro
            {
                Id = dto.Id,
                Accion = dto.Accion,
                Fecha = dto.Fecha,
                usuarioId = dto.UsuarioId
            };
        }

        public static RegistroDTO ToDTO(Registro registro)
        {
            UsuarioDTO userDto = null;
            if (registro.User != null)
            {
                userDto = UsuarioMapper.ToDTO(registro.User);
            }
            return new RegistroDTO
            {
                Id = registro.Id,
                Accion = registro.Accion,
                Fecha = registro.Fecha,
                UsuarioId = registro.usuarioId,
                UsuarioDTO = userDto
            };
        }

    }
}
