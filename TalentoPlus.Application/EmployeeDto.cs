using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application;

public class EmployeeDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string DepartmentName { get; set; }
    public string JobTitleName { get; set; }
    public EmployeeStatus Status { get; set; }
    public DateTime HireDate { get; set; }
}