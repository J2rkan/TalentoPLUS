using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services
{
    // Servicio para generar tokens JWT.
    // Los secretos y la configuración se obtienen de appsettings.json o variables de entorno.
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _securityKey;
        private readonly string _issuer;
        private readonly string _audience;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
            // Configuración leída de la sección 'JwtSettings'
            _securityKey = _configuration["JwtSettings:Key"] ?? throw new InvalidOperationException("JwtSettings:Key is missing.");
            _issuer = _configuration["JwtSettings:Issuer"] ?? "TalentoPlus.Api";
            _audience = _configuration["JwtSettings:Audience"] ?? "TalentoPlus.Employees";
        }

        public string GenerateToken(Employee employee)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_securityKey);
            
            // Claims: Información que se incluye en el token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    // Claim principal para identificar al usuario
                    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                    new Claim(ClaimTypes.Name, employee.Email),
                    new Claim(ClaimTypes.Role, "Employee"), // Rol para diferenciar del Admin
                    new Claim("DocumentNumber", employee.DocumentNumber)
                }),
                // El token expira en 7 días
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _issuer,
                Audience = _audience
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}