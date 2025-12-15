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
    // Service to generate JWT tokens.
    // Secrets and configuration are obtained from appsettings.json or environment variables.
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly string _securityKey;
        private readonly string _issuer;
        private readonly string _audience;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
            // Configuration read from 'Jwt' section
            _securityKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
            _issuer = _configuration["Jwt:Issuer"] ?? "TalentoPlus.Api";
            _audience = _configuration["Jwt:Audience"] ?? "TalentoPlus.Employees";
        }

        public string GenerateToken(Employee employee)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_securityKey);
            
            // Claims: Information included in the token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    // Main claim to identify the user
                    new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                    new Claim(ClaimTypes.Name, employee.Email),
                    new Claim(ClaimTypes.Role, "Employee"), // Role to differentiate from Admin
                    new Claim("DocumentNumber", employee.DocumentNumber)
                }),
                // The token expires in 7 days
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