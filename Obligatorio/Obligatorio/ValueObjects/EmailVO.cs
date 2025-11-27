using Microsoft.EntityFrameworkCore;
using Obligatorio.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obligatorio.ValueObjects
{
    [Owned]
    public class EmailVO
    {
        public string Email { get; set; }
        private static string Dominio = "@laEmpresa.com";

        public EmailVO() { }

        public EmailVO(string email)
        {
            this.Email = email;
        }

        public EmailVO(string nombre, string apellido)
        {
            this.GenerarEmail(nombre, apellido);
        }

        private void GenerarEmail(string nombre, string apellido)
        {
            string nombreAcortado;
            string apellidoAcortado;

            if (string.IsNullOrEmpty(nombre)) throw new UsuarioException("El nombre no puede estar vacío al generar el email.");
            if (string.IsNullOrEmpty(apellido)) throw new UsuarioException("El apellido no puede estar vacío al generar el email.");

            if (nombre.Length < 3)
            {
                nombreAcortado = nombre;
            }
            else
            {
                nombreAcortado = nombre.Substring(0, 3);
            }
            if (apellido.Length < 3)
            {
                apellidoAcortado = apellido;
            }
            else
            {
                apellidoAcortado = apellido.Substring(0, 3);
            }

            this.Email = nombreAcortado + apellidoAcortado;
            this.Email = this.Email.ToLower().Replace("ñ", "n")
                                                        .Replace("á", "a")
                                                        .Replace("é", "e")
                                                        .Replace("í", "i")
                                                        .Replace("ó", "o")
                                                        .Replace("ú", "u");
            this.Email += Dominio;
        }

        public void AgregarNumeroRandom()
        {
            Random seed = new Random();
            int numero = seed.Next(0, 1000);
            string[] emailDividido = this.Email.Split("@");
            this.Email = emailDividido[0] + numero + Dominio;
        }
    }
}
