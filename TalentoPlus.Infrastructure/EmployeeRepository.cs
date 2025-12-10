using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Infrastructure.Exceptions;

namespace TalentoPlus.Infrastructure;

public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Employee> GetByDocumentNumberAsync(string documentNumber)
    {
        try
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.DocumentNumber == documentNumber);
        }
        catch (Exception ex)
        {
            throw new RepositoryException("Error finding employee by document number.", ex);
        }
    }
    
    public async Task<Employee> GetDocumentAndEmailAsync(string document, string email)
    {
        try
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.DocumentNumber == document && e.Email == email);
        }
        catch (Exception ex)
        {
            
            throw new RepositoryException("Error finding employee by document and email.", ex);
        }
    }

    
    public async Task<int> CountByStatusAsync(EmployeeStatus status)
    {
        try
        {
            return await _context.Employees
                .CountAsync(e => e.Status == status);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error counting employees with status {status}.", ex);
        }
    }
}