using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Application.Queries;
using TalentoPlus.Domain.Entities;
using System.Linq.Dynamic.Core; // Librería para consultas dinámicas

namespace TalentoPlus.Application.Handlers
{
    // Handler para ejecutar consultas de datos interpretadas por la IA.
    public class AiQueryHandler
    {
        private readonly IGeminiService _geminiService;
        private readonly IEmployeeRepository _employeeRepository;

        public AiQueryHandler(IGeminiService geminiService, IEmployeeRepository employeeRepository)
        {
            _geminiService = geminiService;
            _employeeRepository = employeeRepository;
        }

        public async Task<AiQueryResultDto> Handle(AiQuery query)
        {
            // 1. Pedir a la IA que interprete la pregunta
            IGeminiService.AiQueryInstruction instruction;
            try
            {
                instruction = await _geminiService.InterpretQueryAsync(query.Query);
            }
            catch (Exception ex)
            {
                // Manejo de Error de la IA
                throw new ApplicationException("AI interpretation failed. Please try a different query format.", ex);
            }

            // 2. Ejecutar la consulta en la base de datos usando la instrucción de la IA
            if (instruction.Entity != "Employee" || instruction.Operation != "Count")
            {
                return new AiQueryResultDto { Result = "Lo siento, solo puedo realizar operaciones de conteo ('Count') sobre la entidad 'Employee'." };
            }
            
            try
            {
                // Construir la consulta IQueryable, incluyendo las entidades relacionadas
                var employeesQuery = _employeeRepository.Query()
                    .Include(e => e.Department)
                    .Include(e => e.JobTitle)
                    .Include(e => e.EducationLevel);

                // Aplicar la condición dinámica (el WHERE) generado por Gemini
                // ¡Aquí es donde la magia de System.Linq.Dynamic.Core ocurre!
                var filteredEmployees = employeesQuery.Where(instruction.Condition);

                // Ejecutar la operación (Count)
                int count = await filteredEmployees.CountAsync();
                
                return new AiQueryResultDto
                {
                    Result = $"Según tu consulta: el número de empleados que cumplen la condición es **{count}**."
                };
            }
            catch (Exception ex)
            {
                // Manejo de Error: Fallo en la ejecución del query (la condición de la IA no fue válida)
                Console.WriteLine($"[ERROR] Dynamic query execution failed with condition '{instruction.Condition}': {ex.Message}");
                throw new ApplicationException("AI condition resulted in an invalid database query. Please refine your question.", ex);
            }
        }
    }
}