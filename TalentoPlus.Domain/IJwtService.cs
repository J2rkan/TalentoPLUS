using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces
{
    // Abstracción para el servicio de generación de JSON Web Tokens (JWT).
    public interface IJwtService
    {
        // Genera un token JWT para un empleado autenticado.
        string GenerateToken(Employee employee);
    }
}