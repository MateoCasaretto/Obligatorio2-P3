using Microsoft.IdentityModel.Tokens;
using Obligatorio.LogicaAplicacion.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Obligatorio.WebApi
{
    public class TokenHandler
    {
        public static string GenerarToken(UsuarioDTO dto)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var claveSecreta = Encoding.ASCII.GetBytes("b9F2kQ7pX3mA1sZ8uE4wT6rC0hV9yN5JqL2dH7fP3tK8bM4xG6cR1vW0aS5oU7");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(
                    new Claim[]
                    {
                        new Claim(ClaimTypes.Email, dto.email.Email),
                        new Claim(ClaimTypes.Name, dto.Nombre)
                    }
                ),
                Expires = DateTime.UtcNow.AddMonths(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(claveSecreta),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
