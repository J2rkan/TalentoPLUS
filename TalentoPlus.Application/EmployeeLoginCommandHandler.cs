using System.Threading.Tasks;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Application.Commands;
using TalentoPlus.Application.DTOs;
using System;

namespace TalentoPlus.Application.Handlers
{
    // Handler for employee login and JWT generation.
    public class EmployeeLoginCommandHandler
    {
        // In this prototype, we simulate credential validation using the document number as the password.
        // In a real application, an Identity service with password hashing would be used.
        private const string SimulatedPassword = "12345"; // Test password for all employees

        private readonly IEmployeeRepository _employeeRepository;
        private readonly IJwtService _jwtService;

        public EmployeeLoginCommandHandler(IEmployeeRepository employeeRepository, IJwtService jwtService)
        {
            _employeeRepository = employeeRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthTokenDto> Handle(EmployeeLoginCommand command)
        {
            // 1. Find employee by document number
            var employee = await _employeeRepository.GetByDocumentNumberAsync(command.DocumentNumber);

            if (employee == null)
            {
                throw new ApplicationException("Credenciales inválidas o empleado no encontrado.");
            }

            // 2. Simulate password validation
            if (command.Password != SimulatedPassword)
            {
                throw new ApplicationException("Contraseña incorrecta.");
            }
            
            // 3. Generate JWT token
            var token = _jwtService.GenerateToken(employee);

            // 4. Return DTO with token
            return new AuthTokenDto
            {
                Token = token,
                ExpiresIn = 604800, // 7 days in seconds
                EmployeeId = employee.Id,
                FullName = $"{employee.FirstName} {employee.LastName}"
            };
        }
    }
}