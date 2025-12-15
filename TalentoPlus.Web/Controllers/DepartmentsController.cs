using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class DepartmentsController : Controller
{
    private readonly IGenericRepository<Department> _departmentRepository;

    public DepartmentsController(IGenericRepository<Department> departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IActionResult> Index()
    {
        var departments = await _departmentRepository.GetAllAsync();
        return View(departments);
    }
}
