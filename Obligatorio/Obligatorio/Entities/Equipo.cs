using Obligatorio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Equipo : IValidable
    {
        public int Id { get; set; }         
        public string Name { get; set; }  
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>(); 
        public Equipo() { }

        public Equipo(int id, string name, List<Usuario> usuarios)
        {
            Id = id;
            Name = name;
            Usuarios = usuarios;
        }

        public void Validar()
        {
            throw new NotImplementedException();
        }
    }
}
