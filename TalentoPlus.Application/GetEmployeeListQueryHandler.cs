using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application;

public class GetEmployeeListQueryHandler
{
    private readonly IEmployeeRepository _employeeRepository;
    
    public GetEmployeeListQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeDto>> Handle(GetEmployeeListQuery query)
    {
        try
        {
            var employees = await _employeeRepository.Query()
                .Include(e => e.Department)
                .Include(e => e.JobTitle)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    DocumentNumber = e.DocumentNumber,
                    FullName = $"{e.FirstName} {e.LastName}",
                    Email = e.Email,
                    DepartmentName = e.Department.Name,
                    JobTitleName = e.JobTitle.Name,
                    Status = e.Status,
                    HireDate = e.HireDate
                })
                .ToListAsync();
            return employees;
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"[ERROR] Failed to retrieve employee list: {ex.Message}");
            throw new ApplicationException("Error fetching employee list from database.", ex);
        }   
    }
}