using Obligatorio.Enums;
using Obligatorio.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Unico : Pago 
    {
        public DateTime? FechaDePago { get; set; }
        public int? NumeroRecibo { get; set; }

        public Unico() { }
        public Unico(DateTime fechaDePago, int id, MetodoPago MetodoPago, Gasto gasto, Usuario usuario, string description, int montoPago, int MontoRestanteAPagar, int? numeroRecibo) : base(id, MetodoPago, gasto, usuario, description, montoPago, MontoRestanteAPagar)
        {
            FechaDePago = fechaDePago;
            NumeroRecibo = ObtenerNumeroRecibo();
        }


        private void ValidarDatosUnico(DateTime? fechaDePago) { 
            if (fechaDePago == null) throw new PagoException("La fecha de pago es obligatoria para pagos únicos.");
            if (fechaDePago.Value.Date != DateTime.Today) throw new PagoException("La fecha de pago debe ser igual a la de hoy.");
            //if (NumeroRecibo <= 0) throw new PagoException("El numero de recibo debe ser mayor a 0");
        }

        public override void Validar()
        {
            base.Validar();
            ValidarDatosUnico(FechaDePago);
        }

        public override int CalcularRestanteAPagar()
        {
            return 0;
        }

        public override DateTime? ObtenerFechaDesde()
        {
            return null;
        }

        public override DateTime? ObtenerFechaHasta()
        {
            return null;
        }
        public override DateTime? ObtenerFechaPago()
        {
            return FechaDePago;
        }

        public override int? ObtenerNumeroRecibo()
        {
            Random rnd = new Random();
            return NumeroRecibo = rnd.Next(1000, 10000);
        }
    }
}
