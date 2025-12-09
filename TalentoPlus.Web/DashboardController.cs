using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Application.Queries;

namespace TalentoPlus.Web.Controllers
{
    // Controlador para funcionalidades exclusivas del Dashboard de Administrador
    [Authorize(Roles = "Administrator")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AiQueryHandler _aiQueryHandler;

        public DashboardController(AiQueryHandler aiQueryHandler)
        {
            _aiQueryHandler = aiQueryHandler;
        }

        public record AiQueryRequest(string Query);

        // POST api/dashboard/ai-query
        // Endpoint que recibe la pregunta en lenguaje natural y la procesa con la IA.
        [HttpPost("ai-query")]
        [ProducesResponseType(typeof(AiQueryResultDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AiQuery([FromBody] AiQueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest(new { Message = "La consulta de la IA no puede estar vacía." });
            }

            var query = new AiQuery { Query = request.Query };

            try
            {
                // El controlador llama al Handler, que orquesta la llamada a Gemini y la ejecución en la BD.
                var result = await _aiQueryHandler.Handle(query);
                
                // Retorna el resultado real de la base de datos
                return Ok(result);
            }
            catch (ApplicationException ex)
            {
                // Manejo de Error: Fallos de lógica de negocio o de la AI (query mal formada, etc.)
                return BadRequest(new { Message = ex.Message, Details = ex.InnerException?.Message });
            }
            catch (Exception ex)
            {
                // Manejo de Error: Fallos inesperados (conexión, infraestructura)
                Console.WriteLine($"[FATAL ERROR] AI Query failed: {ex.Message}");
                return StatusCode(500, new { Message = "Error interno del servidor al procesar la consulta de IA." });
            }
        }
    }
}