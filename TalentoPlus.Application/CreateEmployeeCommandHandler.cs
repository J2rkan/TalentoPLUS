using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application;

public class CreateEmployeeCommandHandler
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmailService _emailService;

    public CreateEmployeeCommandHandler(IEmployeeRepository employeeRepository, IEmailService emailService)
    {
        _emailService = emailService;
        _employeeRepository = employeeRepository;
    }

    public async Task<int> Handle(CreateEmployeeCommand command)
    {
        var employee = new Employee
        {
            DocumentNumber = command.DocumentNumber,
            FirstName = command.FirstName,
            LastName = command.LastName,
            Email = command.Email,
            ProfessionalProfile = command.ProfessionalProfile,
            Salary = command.Salary,
            HireDate = command.HireDate,
            DepartmentId = command.DepartmentId,
            JobTitleId = command.JobTitleId,
            EducationLevelId = command.EducationLevelId,
            Status = command.Status
        };
        try
        {
            await _employeeRepository.AddAsync(employee);

            string subject = "¡Bienvenido a TalentoPlus S.A.S.!";
            string body =
                "Hola {employee.FirstName}, tu registro en la plataforma de gestión de TalentoPlus fue exitoso. Ya puedes iniciar sesión cuando tu cuenta esté habilitada.";

            try
            {
                await _emailService.SendEmailAsync(employee.Email, subject, body);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to send welcome email to {employee.Email}. Error: {ex.Message}");
            }

            return employee.Id;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] An error occurred during employee creation: {ex.Message}");
            throw new ApplicationException("Error registering employee. Check if document or email already exists.",
                ex);
        }
    }
}