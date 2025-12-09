using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Application.Commands
{
    // Command para el inicio de sesión del empleado
    public class EmployeeLoginCommand
    {
        [Required(ErrorMessage = "El número de documento es requerido.")]
        public string DocumentNumber { get; set; }
        
        [Required(ErrorMessage = "La contraseña es requerida.")]
        public string Password { get; set; } // En un sistema real, la contraseña no se pasaría en texto plano.
    }
}