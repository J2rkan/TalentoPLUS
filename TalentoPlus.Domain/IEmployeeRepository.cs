namespace TalentoPlus.Domain.Entities;

public interface IEmployeeRepository : IGenericRepository<Employee>
{
    Task<Employee> GetDocumentAndEmailAsync(string document , string email);
    
    Task<int> CountByStatusAsync (EmployeeStatus status);
}