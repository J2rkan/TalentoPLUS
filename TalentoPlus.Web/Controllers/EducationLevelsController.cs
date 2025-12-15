using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class EducationLevelsController : Controller
{
    private readonly IGenericRepository<EducationLevel> _educationLevelRepository;

    public EducationLevelsController(IGenericRepository<EducationLevel> educationLevelRepository)
    {
        _educationLevelRepository = educationLevelRepository;
    }

    public async Task<IActionResult> Index()
    {
        var educationLevels = await _educationLevelRepository.GetAllAsync();
        return View(educationLevels);
    }
}
