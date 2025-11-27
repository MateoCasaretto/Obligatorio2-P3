using Obligatorio.Enums;
using Obligatorio.Exceptions;
using Obligatorio.Interfaces;
using Obligatorio.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.Entities
{
    public class Usuario : IValidable
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Apellido { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "La contrasena debe ser de al menos 8 caracteres")]
        public string Contrasena { get; set; }
        public EmailVO Email { get; set; }
        [Required]
        public RolUsuario Rol { get; set; }
        public int? EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        public Usuario() { }

        public Usuario(int id, string name, string lastName, string contrasena, EmailVO email, RolUsuario rol)
        {
            //TODO --- Debemos agregar el id en el constructor?
            Id = id;
            Nombre = name;
            Apellido = lastName;
            this.Contrasena = contrasena;
            this.Email = email;
            this.Rol = rol;
        }
        public void GenerarNuevaContrasena()
        {
            string chars = "abcdefghijklmnopqrstuvwxyz";
            Random r = new Random();
            string nueva = "";

            for (int i = 0; i < 8; i++)
            {
                nueva += chars[r.Next(chars.Length)];//Esto toma una letra aleatoria de chars
            }

            this.Contrasena = nueva;
        }
        private void ValidarDatos(string nombre, string apellido, string contrasena)
        {
            if (string.IsNullOrEmpty(nombre)) throw new UsuarioException("El nombre es obligatorio");
            if (nombre.Length < 3) throw new UsuarioException("El nombre debe tener al menos 3 caracteres");
            if (string.IsNullOrEmpty(apellido)) throw new UsuarioException("El apellido es obligatorio");
            if (apellido.Length < 3) throw new UsuarioException("El apellido debe tener al menos 3 caracteres");
            if (string.IsNullOrEmpty(contrasena) || contrasena.Length < 8) throw new UsuarioException("La contraseña debe tener al menos 8 caracteres");
            if (Rol == RolUsuario.Ninguno) throw new UsuarioException("Debe seleccionar un rol válido para el usuario");
        }

        public void Validar()
        {
            ValidarDatos(Nombre, Apellido, Contrasena);
        }
    }
}
