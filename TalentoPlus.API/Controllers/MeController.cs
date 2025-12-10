using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPdfService _pdfService;

    public MeController(IEmployeeRepository employeeRepository, IPdfService pdfService)
    {
        _employeeRepository = employeeRepository;
        _pdfService = pdfService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyInfo()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == "EmployeeEmail")?.Value;
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        // Assuming Email is unique and used to link IdentityUser to Employee
        // In a real app, we might store EmployeeId in claims
        var employees = await _employeeRepository.GetAllAsync(); // Inefficient, should add GetByEmail to Repo
        var employee = employees.FirstOrDefault(e => e.Email == email);

        if (employee == null) return NotFound("Employee profile not found.");

        return Ok(employee);
    }

    [HttpGet("resume")]
    public async Task<IActionResult> DownloadResume()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == "EmployeeEmail")?.Value;
        if (string.IsNullOrEmpty(email)) return Unauthorized();

        var employees = await _employeeRepository.GetAllAsync();
        var employee = employees.FirstOrDefault(e => e.Email == email);

        if (employee == null) return NotFound("Employee profile not found.");

        var pdfBytes = await _pdfService.GenerateResumePdfAsync(employee);
        return File(pdfBytes, "application/pdf", $"MyResume.pdf");
    }
}
