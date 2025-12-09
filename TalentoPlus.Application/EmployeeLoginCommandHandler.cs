using System.Threading.Tasks;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Application.Commands;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Infrastructure.Exceptions;
using System;

namespace TalentoPlus.Application.Handlers
{
    // Handler para el inicio de sesión de los empleados y generación del JWT.
    public class EmployeeLoginCommandHandler
    {
        // En este prototipo, simulamos la validación de credenciales con el número de documento como contraseña.
        // En una aplicación real, se usaría un servicio de Identity con hashing de contraseñas.
        private const string SimulatedPassword = "12345"; // Contraseña de prueba para todos los empleados

        private readonly IEmployeeRepository _employeeRepository;
        private readonly IJwtService _jwtService;

        public EmployeeLoginCommandHandler(IEmployeeRepository employeeRepository, IJwtService jwtService)
        {
            _employeeRepository = employeeRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthTokenDto> Handle(EmployeeLoginCommand command)
        {
            // 1. Buscar al empleado por número de documento
            var employee = await _employeeRepository.GetByDocumentNumberAsync(command.DocumentNumber);

            if (employee == null)
            {
                throw new ApplicationException("Credenciales inválidas o empleado no encontrado.");
            }

            // 2. Simular validación de contraseña
            if (command.Password != SimulatedPassword)
            {
                throw new ApplicationException("Contraseña incorrecta.");
            }
            
            // 3. Generar el token JWT
            var token = _jwtService.GenerateToken(employee);

            // 4. Retornar el DTO con el token
            return new AuthTokenDto
            {
                Token = token,
                ExpiresIn = 604800, // 7 días en segundos
                EmployeeId = employee.Id,
                FullName = $"{employee.FirstName} {employee.LastName}"
            };
        }
    }
}. 