using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Web.Controllers;

[Authorize(Roles = "Administrator")]
public class EmployeesController : Controller
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IExcelService _excelService;
    private readonly IPdfService _pdfService;
    private readonly AppDbContext _context;
    
    private readonly IReadOnlyList<Department> _departments;
    private readonly IReadOnlyList<JobTitle> _jobTitles;
    private readonly IReadOnlyList<EducationLevel> _educationLevels;

    public EmployeesController(
        IEmployeeRepository employeeRepository, 
        IExcelService excelService,
        IPdfService pdfService,
        AppDbContext context)
    {
        _employeeRepository = employeeRepository;
        _excelService = excelService;
        _pdfService = pdfService;
        _context = context;
        
        // Load catalogs from database
        Console.WriteLine("[DEBUG] EmployeesController constructor - Loading catalogs...");
        _departments = _context.Deparments.ToList();
        _jobTitles = _context.JobTitles.ToList();
        _educationLevels = _context.EducationLevels.ToList();
        
        Console.WriteLine($"[DEBUG] Loaded {_departments.Count} departments, {_jobTitles.Count} job titles, {_educationLevels.Count} education levels");
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return View(employees);
    }

    public IActionResult Create()
    {
        Console.WriteLine($"[DEBUG] Create GET - Departments count: {_departments.Count}");
        Console.WriteLine($"[DEBUG] Create GET - JobTitles count: {_jobTitles.Count}");
        Console.WriteLine($"[DEBUG] Create GET - EducationLevels count: {_educationLevels.Count}");
        
        ViewBag.Departments = new SelectList(_departments, "Id", "Name");
        ViewBag.JobTitles = new SelectList(_jobTitles, "Id", "Name");
        ViewBag.EducationLevels = new SelectList(_educationLevels, "Id", "Name");
        
        Console.WriteLine($"[DEBUG] Create GET - ViewBag populated");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
    {
        if (ModelState.IsValid)
        {
            // Set default status if not set
            if (employee.Status == 0) employee.Status = EmployeeStatus.Active;
            
            await _employeeRepository.AddAsync(employee);
            return RedirectToAction(nameof(Index));
        }
        
        ViewBag.Departments = new SelectList(_departments, "Id", "Name", employee.DepartmentId);
        ViewBag.JobTitles = new SelectList(_jobTitles, "Id", "Name", employee.JobTitleId);
        ViewBag.EducationLevels = new SelectList(_educationLevels, "Id", "Name", employee.EducationLevelId);
        return View(employee);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return NotFound();

        ViewBag.Departments = new SelectList(_departments, "Id", "Name", employee.DepartmentId);
        ViewBag.JobTitles = new SelectList(_jobTitles, "Id", "Name", employee.JobTitleId);
        ViewBag.EducationLevels = new SelectList(_educationLevels, "Id", "Name", employee.EducationLevelId);
        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Employee employee)
    {
        if (id != employee.Id) return NotFound();

        if (ModelState.IsValid)
        {
            await _employeeRepository.UpdateAsync(employee);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Departments = new SelectList(_departments, "Id", "Name", employee.DepartmentId);
        ViewBag.JobTitles = new SelectList(_jobTitles, "Id", "Name", employee.JobTitleId);
        ViewBag.EducationLevels = new SelectList(_educationLevels, "Id", "Name", employee.EducationLevelId);
        return View(employee);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _employeeRepository.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [AllowAnonymous] // Temporarily allow anonymous access for testing
    public async Task<IActionResult> Import(IFormFile file)
    {
        // Write to file for debugging
        System.IO.File.AppendAllText("/tmp/import_debug.log", 
            $"[{DateTime.Now}] IMPORT METHOD CALLED\n");
            
        Console.WriteLine("=== IMPORT STARTED ===");
        System.IO.File.AppendAllText("/tmp/import_debug.log", $"[{DateTime.Now}] IMPORT STARTED\n");
        
        if (file == null || file.Length == 0)
        {
            Console.WriteLine("ERROR: No file selected");
            System.IO.File.AppendAllText("/tmp/import_debug.log", 
                $"[{DateTime.Now}] ERROR: No file selected\n");
            TempData["Error"] = "Por favor selecciona un archivo Excel.";
            return RedirectToAction(nameof(Index));
        }

        System.IO.File.AppendAllText("/tmp/import_debug.log", 
            $"[{DateTime.Now}] File received: {file.FileName}, Size: {file.Length}\n");
        Console.WriteLine($"File received: {file.FileName}, Size: {file.Length} bytes");

        try
        {
            using (var stream = file.OpenReadStream())
            {
                Console.WriteLine("Parsing Excel file...");
                var employees = _excelService.ParseEmployees(stream);
                Console.WriteLine($"Parsed {employees.Count()} employees from Excel");
                
                int successCount = 0;
                int errorCount = 0;
                var errorMessages = new List<string>();

                foreach (var emp in employees)
                {
                    try
                    {
                        Console.WriteLine($"Processing employee: {emp.DocumentNumber} - {emp.FirstName} {emp.LastName}");
                        
                        // Resolve Department by name
                        if (!string.IsNullOrWhiteSpace(emp.DepartmentName))
                        {
                            var dept = _departments.FirstOrDefault(d => 
                                d.Name.Equals(emp.DepartmentName, StringComparison.OrdinalIgnoreCase));
                            if (dept != null)
                            {
                                emp.DepartmentId = dept.Id;
                                Console.WriteLine($"  - Department matched: {dept.Name}");
                            }
                            else
                            {
                                emp.DepartmentId = _departments.FirstOrDefault()?.Id ?? 1;
                                Console.WriteLine($"  - Department '{emp.DepartmentName}' not found, using default");
                            }
                        }
                        else
                        {
                            emp.DepartmentId = _departments.FirstOrDefault()?.Id ?? 1;
                        }

                        // Resolve JobTitle by name  
                        if (!string.IsNullOrWhiteSpace(emp.JobTitleName))
                        {
                            var jobTitle = _jobTitles.FirstOrDefault(j => 
                                j.Name.Equals(emp.JobTitleName, StringComparison.OrdinalIgnoreCase));
                            if (jobTitle != null)
                            {
                                emp.JobTitleId = jobTitle.Id;
                                Console.WriteLine($"  - JobTitle matched: {jobTitle.Name}");
                            }
                            else
                            {
                                emp.JobTitleId = _jobTitles.FirstOrDefault()?.Id ?? 1;
                                Console.WriteLine($"  - JobTitle '{emp.JobTitleName}' not found, using default");
                            }
                        }
                        else
                        {
                            emp.JobTitleId = _jobTitles.FirstOrDefault()?.Id ?? 1;
                        }

                        // Resolve EducationLevel by name
                        if (!string.IsNullOrWhiteSpace(emp.EducationLevelName))
                        {
                            var educationLevel = _educationLevels.FirstOrDefault(e => 
                                e.Name.Equals(emp.EducationLevelName, StringComparison.OrdinalIgnoreCase));
                            if (educationLevel != null)
                            {
                                emp.EducationLevelId = educationLevel.Id;
                                Console.WriteLine($"  - EducationLevel matched: {educationLevel.Name}");
                            }
                            else
                            {
                                emp.EducationLevelId = _educationLevels.FirstOrDefault()?.Id ?? 1;
                                Console.WriteLine($"  - EducationLevel '{emp.EducationLevelName}' not found, using default");
                            }
                        }
                        else
                        {
                            emp.EducationLevelId = _educationLevels.FirstOrDefault()?.Id ?? 1;
                        }

                        // Check if employee already exists by document number
                        var existingEmployees = await _employeeRepository.GetAllAsync();
                        var existing = existingEmployees.FirstOrDefault(e => e.DocumentNumber == emp.DocumentNumber);

                        if (existing != null)
                        {
                            Console.WriteLine($"  - Updating existing employee ID: {existing.Id}");
                            // Update existing employee
                            existing.FirstName = emp.FirstName;
                            existing.LastName = emp.LastName;
                            existing.Email = emp.Email;
                            existing.BirthDate = emp.BirthDate;
                            existing.Address = emp.Address;
                            existing.PhoneNumber = emp.PhoneNumber;
                            existing.Salary = emp.Salary;
                            existing.HireDate = emp.HireDate;
                            existing.Status = emp.Status;
                            existing.ProfessionalProfile = emp.ProfessionalProfile;
                            existing.DepartmentId = emp.DepartmentId;
                            existing.JobTitleId = emp.JobTitleId;
                            existing.EducationLevelId = emp.EducationLevelId;

                            await _employeeRepository.UpdateAsync(existing);
                        }
                        else
                        {
                            Console.WriteLine($"  - Adding new employee");
                            // Add new employee
                            await _employeeRepository.AddAsync(emp);
                        }

                        successCount++;
                        Console.WriteLine($"  ✓ Success");
                    }
                    catch (Exception ex)
                    {
                        var errorMsg = $"Error en empleado {emp.DocumentNumber}: {ex.Message}";
                        Console.WriteLine($"  ✗ {errorMsg}");
                        Console.WriteLine($"  Stack: {ex.StackTrace}");
                        errorMessages.Add(errorMsg);
                        errorCount++;
                    }
                }

                Console.WriteLine($"=== IMPORT COMPLETED ===");
                Console.WriteLine($"Success: {successCount}, Errors: {errorCount}");

                if (successCount > 0)
                {
                    TempData["Success"] = $"✓ Importación exitosa: {successCount} empleado(s) procesado(s). {errorCount} error(es).";
                    if (errorMessages.Any())
                    {
                        TempData["Error"] = $"Algunos errores: {string.Join(", ", errorMessages.Take(3))}";
                    }
                }
                else
                {
                    TempData["Error"] = $"✗ Importación fallida. {errorCount} error(es). Revisa la consola para más detalles.";
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"=== IMPORT FAILED ===");
            Console.WriteLine($"Exception: {ex.Message}");
            Console.WriteLine($"Stack: {ex.StackTrace}");
            TempData["Error"] = $"Error al importar: {ex.Message}";
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadResume(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return NotFound();

        var pdfBytes = await _pdfService.GenerateResumePdfAsync(employee);
        return File(pdfBytes, "application/pdf", $"Resume_{employee.DocumentNumber}.pdf");
    }
}
