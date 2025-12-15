using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.API;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
        
        private readonly CreateEmployeeCommandHandler _createHandler;
        private readonly GetEmployeeListQueryHandler _listHandler;
        
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IGenericRepository<JobTitle> _jobTitleRepository;
        private readonly IGenericRepository<EducationLevel> _educationLevelRepository;

        public EmployeesController(
            CreateEmployeeCommandHandler createHandler, 
            GetEmployeeListQueryHandler listHandler,
            IGenericRepository<Department> departmentRepository,
            IGenericRepository<JobTitle> jobTitleRepository,
            IGenericRepository<EducationLevel> educationLevelRepository)
        {
            _createHandler = createHandler;
            _listHandler = listHandler;
            _departmentRepository = departmentRepository;
            _jobTitleRepository = jobTitleRepository;
            _educationLevelRepository = educationLevelRepository;
        }

        
        [HttpPost("register")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Register([FromBody] CreateEmployeeCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                
                int newEmployeeId = await _createHandler.Handle(command);
                
                // Return created employee ID
                return CreatedAtAction(nameof(GetById), new { id = newEmployeeId }, newEmployeeId);
            }
            catch (ApplicationException ex)
            {
                
                return BadRequest(new { Message = ex.Message, Details = ex.InnerException?.Message });
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"[FATAL ERROR] {ex.Message}");
                return StatusCode(500, "An internal error occurred during registration.");
            }
        }

        
        [HttpGet]
        [ProducesResponseType(typeof(List<EmployeeDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            
            var employees = await _listHandler.Handle(new GetEmployeeListQuery());
            return Ok(employees);
        }
        
        
        [HttpGet("catalogs/departments")]
        [ProducesResponseType(typeof(IReadOnlyList<Department>), 200)]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _departmentRepository.GetAllAsync();
            return Ok(departments);
        }
        
        
        [HttpGet("catalogs/jobtitles")]
        [ProducesResponseType(typeof(IReadOnlyList<JobTitle>), 200)]
        public async Task<IActionResult> GetJobTitles()
        {
            var jobTitles = await _jobTitleRepository.GetAllAsync();
            return Ok(jobTitles);
        }
        
        
        [HttpGet("catalogs/educationlevels")]
        [ProducesResponseType(typeof(IReadOnlyList<EducationLevel>), 200)]
        public async Task<IActionResult> GetEducationLevels()
        {
            var educationLevels = await _educationLevelRepository.GetAllAsync();
            return Ok(educationLevels);
        }
        
        
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            
            return Ok(new { Message = $"Placeholder for employee ID {id}" });
        }
}