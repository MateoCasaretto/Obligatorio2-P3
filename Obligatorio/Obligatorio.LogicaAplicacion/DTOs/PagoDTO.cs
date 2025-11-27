using Obligatorio.Entities;
using Obligatorio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.LogicaAplicacion.DTOs
{
    public class PagoDTO
    {
        public int Id { get; set; }
        public string tipo { get; set; }
        public MetodoPago metodoPago { get; set; }
        public string Description { get; set; }
        public int gastoId { get; set; }
        public int usuarioId { get; set; }
        public GastoDTO? Gasto { get; set; }
        public UsuarioDTO? Usuario { get; set; }
        public DateTime? FechaDePago { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int MontoPago {  get; set; }
        public int MontoRestanteAPagar {  get; set; }
        public int? ReciboDePago { get; set; }


    }
}
