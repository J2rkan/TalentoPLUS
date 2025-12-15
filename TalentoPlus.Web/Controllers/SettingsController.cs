using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class SettingsController : Controller
{
    private readonly IConfiguration _configuration;

    public SettingsController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        ViewBag.Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        ViewBag.AppName = "TalentoPlus";
        ViewBag.Version = "1.0.0";
        return View();
    }
}
