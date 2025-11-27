using Obligatorio.Enums;
using Obligatorio.Exceptions;
using Obligatorio.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public abstract class Pago : IValidable
    {
        public int Id { get; set; }
        [Required]
        public MetodoPago metodoPago {  get; set; }
        [ForeignKey(nameof(Usuario))] public int usuarioId { get; set; }
        [ForeignKey(nameof(Gasto))] public int gastoId { get; set; }
        [Required]
        public Gasto Gasto { get; set; }
        public Usuario Usuario { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int MontoPago {  get; set; }
        public int MontoRestanteAPagar { get; set; }

        public Pago() { }

        public Pago(int id, MetodoPago MetodoPago, Gasto gasto, Usuario usuario, string description, int montoPago, int montoRestanteAPagar)
        {
            Id = id;
            metodoPago = MetodoPago;
            Gasto = gasto;
            Usuario = usuario;
            Description = description;
            MontoPago = montoPago;
            MontoRestanteAPagar = montoRestanteAPagar;
        }

        private void ValidarDatos(string description, int montoPago)
        {
            if (string.IsNullOrEmpty(description)) throw new PagoException("La descripción es obligatoria.");
            if (description.Length < 5) throw new PagoException("La descripción debe tener al menos 5 caracteres.");
            if (montoPago <= 0) throw new PagoException("El monto del pago debe ser mayor que 0.");
        }

        public virtual void Validar()
        {
            ValidarDatos(Description, MontoPago);
        }

        public abstract DateTime? ObtenerFechaDesde();

        public abstract DateTime? ObtenerFechaHasta();

        public abstract DateTime? ObtenerFechaPago();

        public abstract int? ObtenerNumeroRecibo();

        public abstract int CalcularRestanteAPagar();


    }
}
