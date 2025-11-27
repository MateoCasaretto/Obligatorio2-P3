using Obligatorio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.DTOs
{
    public class RegistroDTO
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }
        public int UsuarioId { get; set; }
        public UsuarioDTO UsuarioDTO { get; set; }
        public int GastoId { get; set; }
        public GastoDTO GastoDTO { get; set; }

    }
}
