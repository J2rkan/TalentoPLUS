using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class JobTitlesController : Controller
{
    private readonly IGenericRepository<JobTitle> _jobTitleRepository;

    public JobTitlesController(IGenericRepository<JobTitle> jobTitleRepository)
    {
        _jobTitleRepository = jobTitleRepository;
    }

    public async Task<IActionResult> Index()
    {
        var jobTitles = await _jobTitleRepository.GetAllAsync();
        return View(jobTitles);
    }
}
