using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public DepartmentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetDepartments()
    {
        // Public endpoint
        return Ok(_context.Deparments.ToList()); // Typo in DbContext 'Deparments'
    }
}
