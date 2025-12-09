using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TalentoPlus.Domain.Enums;
using TalentoPlus.Domain.Interfaces;
using System.Threading.Tasks;

namespace TalentoPlus.Web.Pages
{
    // Solo accesible por el rol de Administrador.
    [Authorize(Roles = "Administrator")]
    public class IndexModel : PageModel
    {
        private readonly IEmployeeRepository _employeeRepository;

        // Propiedades del Dashboard (Las 3 tarjetas)
        public int TotalEmployees { get; set; }
        public int EmployeesOnVacation { get; set; }
        public int ActiveEmployees { get; set; }
        
        // El servicio de IA se inyectará en otro Handler para las consultas en lenguaje natural.

        public IndexModel(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // Método que se ejecuta al cargar la página
        public async Task OnGetAsync()
        {
            // Manejo de Errores: try-catch para la lectura de datos del dashboard
            try
            {
                // Tarjeta 1: Número total de empleados registrados
                this.TotalEmployees = await _employeeRepository.Query().CountAsync();
                
                // Tarjeta 2: Cantidad de empleados en vacaciones
                this.EmployeesOnVacation = await _employeeRepository.CountByStatusAsync(EmployeeStatus.Vacation);
                
                // Tarjeta 3: Empleados Activos
                this.ActiveEmployees = await _employeeRepository.CountByStatusAsync(EmployeeStatus.Active);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to load dashboard data: {ex.Message}");
                // En un entorno real, aquí se podría mostrar un mensaje de error en la UI.
            }
        }
    }
}