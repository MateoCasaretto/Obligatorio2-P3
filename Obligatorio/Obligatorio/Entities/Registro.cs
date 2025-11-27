using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Registro
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }

        [ForeignKey(nameof(User))]
        public int usuarioId { get; set; }
        public Usuario User { get; set; }

        [ForeignKey(nameof(Gasto))]
        public int? GastoId { get; set; }  
        public Gasto Gasto { get; set; }

        public Registro() { }
        public Registro(int id, string accion, DateTime fecha, Usuario usuario)
        {
            this.Id = id;
            this.Accion = accion;
            this.Fecha = fecha;
            this.User = usuario;
        }
    }
}
