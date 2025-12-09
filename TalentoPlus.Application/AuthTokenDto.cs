namespace TalentoPlus.Application.DTOs
{
    // Data Transfer Object para la respuesta del inicio de sesión.
    public class AuthTokenDto
    {
        public string Token { get; set; }
        public int ExpiresIn { get; set; } // Tiempo de expiración en segundos
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
    }
}