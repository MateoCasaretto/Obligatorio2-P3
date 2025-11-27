using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAppObligatorio.Enums;
using WebAppObligatorio.ValueObjects;

namespace WebAppObligatorio.DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Contrasena { get; set; }
        public EmailVO email { get; set; }
        public RolUsuario Rol { get; set; }
        public string Token { get; set; }
    }
}
