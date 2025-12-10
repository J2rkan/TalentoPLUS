using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.Queries;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class DashboardController : Controller
{
    private readonly AiQueryHandler _aiQueryHandler;
    private readonly IEmployeeRepository _employeeRepository;

    public DashboardController(AiQueryHandler aiQueryHandler, IEmployeeRepository employeeRepository)
    {
        _aiQueryHandler = aiQueryHandler;
        _employeeRepository = employeeRepository;
    }

    public async Task<IActionResult> Index()
    {
        // Gather stats
        var employees = await _employeeRepository.GetAllAsync();
        var totalEmployees = employees.Count();
        var onLeave = employees.Count(e => e.Status == Domain.Entities.EmployeeStatus.Inactive);
        var active = employees.Count(e => e.Status == Domain.Entities.EmployeeStatus.Active);

        ViewBag.TotalEmployees = totalEmployees;
        ViewBag.OnLeave = onLeave;
        ViewBag.Active = active;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AskAi([FromBody] AiQueryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return BadRequest(new { Message = "Query cannot be empty." });
        }

        var query = new AiQuery { Query = request.Query };
        try
        {
            var result = await _aiQueryHandler.Handle(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    public record AiQueryRequest(string Query);
}