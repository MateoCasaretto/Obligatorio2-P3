using Obligatorio.Exceptions;
using Obligatorio.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Gasto : IValidable
    {

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }


        public Gasto() { }
        public Gasto(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }

        private void ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(Name)) throw new GastoException("El nombre del gasto es obligatorio");

            if (Name.Length < 3) throw new GastoException("El nombre del gasto debe tener al menos 3 caracteres");

            if (string.IsNullOrWhiteSpace(Description)) throw new GastoException("La descripción del gasto es obligatoria");

            if (Description.Length < 5) throw new GastoException("La descripción del gasto debe tener al menos 5 caracteres");
        }

        public void Validar()
        {
            ValidarDatos();
        }
    }
}
