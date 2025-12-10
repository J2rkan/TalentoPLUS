using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.API;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
        
        private readonly CreateEmployeeCommandHandler _createHandler;
        private readonly GetEmployeeListQueryHandler _listHandler;
        
        
        private readonly IReadOnlyList<Department> _departments;
        private readonly IReadOnlyList<JobTitle> _jobTitles;
        private readonly IReadOnlyList<EducationLevel> _educationLevels;

        public EmployeesController(
            CreateEmployeeCommandHandler createHandler, 
            GetEmployeeListQueryHandler listHandler,
            IReadOnlyList<Department> departments,
            IReadOnlyList<JobTitle> jobTitles,
            IReadOnlyList<EducationLevel> educationLevels)
        {
            _createHandler = createHandler;
            _listHandler = listHandler;
            _departments = departments;
            _jobTitles = jobTitles;
            _educationLevels = educationLevels;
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
        public IActionResult GetDepartments()
        {
            
            return Ok(_departments);
        }
        
        
        [HttpGet("catalogs/jobtitles")]
        [ProducesResponseType(typeof(IReadOnlyList<JobTitle>), 200)]
        public IActionResult GetJobTitles()
        {
            return Ok(_jobTitles);
        }
        
        
        [HttpGet("catalogs/educationlevels")]
        [ProducesResponseType(typeof(IReadOnlyList<EducationLevel>), 200)]
        public IActionResult GetEducationLevels()
        {
            return Ok(_educationLevels);
        }
        
        
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            
            return Ok(new { Message = $"Placeholder for employee ID {id}" });
        }
}