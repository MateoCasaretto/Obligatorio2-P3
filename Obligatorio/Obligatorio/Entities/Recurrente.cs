using Obligatorio.Enums;
using Obligatorio.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Recurrente : Pago
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }

        public Recurrente() { }
        public Recurrente(DateTime desde, DateTime hasta, int id, MetodoPago metodoPago, Gasto gasto, Usuario usuario, string description, int MontoPago, int MontoRestanteAPagar) : base(id, metodoPago, gasto, usuario, description, MontoPago, MontoRestanteAPagar)
        {
            Desde = desde;
            Hasta = hasta;

        }

        private void ValidarDatosRecurrente(DateTime? desde, DateTime? hasta)
        {
            if (desde == null || hasta == null) throw new PagoException("Debe ingresar fechas válidas para pagos recurrentes.");
            if (hasta < desde) throw new PagoException("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.");
            if (desde.Value.Date != DateTime.Today) throw new PagoException("La fecha 'Desde' debe ser igual a la de hoy.");
            //if (hasta.Value.Month - desde.Value.Month < 1) throw new PagoException("El período del pago recurrente debe abarcar al menos un mes.");
        }

        public override void Validar()
        {
            base.Validar();
            ValidarDatosRecurrente(Desde, Hasta);
        }



        private int CalcularCantidadMeses(DateTime desde, DateTime hasta)
        {
            return ((hasta.Year - desde.Year) * 12) + (hasta.Month - desde.Month) + 1;
        }

        public override int CalcularRestanteAPagar()
        {
            int meses = CalcularCantidadMeses(Desde.Value, Hasta.Value);
            this.MontoRestanteAPagar = (MontoPago * meses) - MontoPago;
            return MontoRestanteAPagar;
        }
        public override DateTime? ObtenerFechaDesde()
        {
            return Desde;
        }

        public override DateTime? ObtenerFechaHasta()
        {
            return Hasta;
        }
        public override DateTime? ObtenerFechaPago()
        {
            return null;
        }


        public override int? ObtenerNumeroRecibo()
        {
            return null;
        }
    }
}
