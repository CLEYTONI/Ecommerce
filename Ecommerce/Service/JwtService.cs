using Ecommerce.Models;
using Microsoft.IdentityModel.Tokens;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace Ecommerce.Service {
    public class JwtService {

        private readonly IConfiguration _configuration;


        public JwtService(IConfiguration configuration) {

            _configuration = configuration;

        }

        public string GerarToken(Usuario usuario) { // JWT é texto por isso o retorno é uma string

            var key = _configuration["Jwt:Key"]; // Essa linha ler o Key do json

            // Claim significa: Uma afirmação -> Uma informação confiável sobre o usuário.
            // E o ASP.NET Core vai olhar exatamente para essa Claim. Por isso mecionamos o Role que no caso é o perfil
            var claims = new List<Claim> {

                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.Id.ToString()
                    
                    ),

                new Claim(
                    ClaimTypes.Name,
                    usuario.Nome

                    ),

                new Claim(
                    ClaimTypes.Email,
                    usuario.Email
                    ),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Perfil
                    ),
            };

            // SymmetricSecurityKey é uma biibioteca a parte que criptografa a minha chave secreta
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

            // Use esta chave e assine usando HMAC SHA256
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(

                issuer: _configuration["Jwt:Issuer"],

                audience: _configuration["Twt:Audience"],

                claims: claims,

                expires: DateTime.Now.AddHours(Convert.ToDouble(_configuration["Jwt:ExpireHours"])),

                signingCredentials: credentials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }



    }
}
