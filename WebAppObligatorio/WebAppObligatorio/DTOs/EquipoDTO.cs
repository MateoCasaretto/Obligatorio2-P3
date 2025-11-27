using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAppObligatorio.DTOs
{
    public class EquipoDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<UsuarioDTO> usuarioDTOs { get; set; }
    }
}
