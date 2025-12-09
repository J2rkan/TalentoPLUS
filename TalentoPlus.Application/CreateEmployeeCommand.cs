using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application;

public class CreateEmployeeCommand
{
    public string DocumentNumber { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string ProfessionalProfile { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    
    public int DepartmentId { get; set; }
    public int JobTitleId { get; set; }
    public int EducationLevelId { get; set; }

    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
}