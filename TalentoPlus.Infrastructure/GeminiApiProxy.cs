using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services
{
    // Implementación del contrato IGeminiService usando la API de Gemini (Proxy).
    public class GeminiApiProxy : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string ApiUrlBase = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-preview-09-2025:generateContent";

        // Esquema JSON que esperamos que Gemini retorne.
        private const string ExpectedJsonSchema = @"
{
    ""type"": ""object"",
    ""properties"": {
        ""Entity"": { ""type"": ""string"", ""description"": ""The main database entity to query, must be 'Employee'"" },
        ""Condition"": { ""type"": ""string"", ""description"": ""A string that can be used in a LINQ Where clause (e.g., 'JobTitle.Name == \"Auxiliar\" && Department.Name == \"Tecnología\"')"". The Condition must be in C# syntax and use property names from the Employee entity (e.g. Status, Department.Name). Use 'EmployeeStatus.Vacation' for status checks.""},
        ""Operation"": { ""type"": ""string"", ""description"": ""The operation to perform, must be 'Count' or 'Sum'"". Use 'Count' for most cases."" }
    },
    ""required"": [""Entity"", ""Condition"", ""Operation""]
}";

        // Prompt de Ingeniería: Le da el rol a Gemini y le proporciona el esquema de la BD.
        private string GetSystemPrompt(string userQuery) => $@"
Actúa como un intérprete de consultas de base de datos. Tu tarea es convertir la siguiente pregunta en lenguaje natural del usuario a una estructura JSON ejecutable para una base de datos de gestión de empleados.
El esquema de la base de datos es:
- Employee (Propiedades: Id, DocumentNumber, FirstName, LastName, Email, Salary, HireDate, Status (Enum: Active, Inactive, Vacation), Department, JobTitle, EducationLevel)
- Department (Propiedades: Name)
- JobTitle (Propiedades: Name)
- EducationLevel (Propiedades: Name)

El usuario quiere saber: ""{userQuery}"".

Basado en la pregunta, genera SOLO el objeto JSON que cumple estrictamente con el siguiente esquema para que el sistema lo ejecute:
{ExpectedJsonSchema}
Asegúrate de que el valor de 'Condition' sea una expresión válida de LINQ/C# que pueda ser interpretada por el sistema. Usa nombres de propiedades del modelo C#.
Ejemplo de salida para ""¿Cuántos empleados hay en el departamento de Ventas?"":
{{ ""Entity"": ""Employee"", ""Condition"": ""Department.Name == \""Ventas\"""", ""Operation"": ""Count"" }}
";

        public GeminiApiProxy(IConfiguration configuration, HttpClient httpClient)
        {
            _apiKey = configuration["GEMINI_API_KEY"];
            _httpClient = httpClient;
        }

        public async Task<IGeminiService.AiQueryInstruction> InterpretQueryAsync(string naturalLanguageQuery)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException("GEMINI_API_KEY is not configured in environment variables.");
            }

            var fullUrl = $"{ApiUrlBase}?key={_apiKey}";
            var systemInstruction = GetSystemPrompt(naturalLanguageQuery);

            var payload = new 
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = naturalLanguageQuery } } }
                },
                systemInstruction = new { parts = new[] { new { text = systemInstruction } } },
                generationConfig = new 
                {
                    responseMimeType = "application/json",
                    responseSchema = new 
                    {
                        type = "object",
                        properties = new 
                        {
                            Entity = new { type = "string" },
                            Condition = new { type = "string" },
                            Operation = new { type = "string" }
                        },
                        required = new[] { "Entity", "Condition", "Operation" }
                    }
                }
            };
            
            var jsonPayload = JsonSerializer.Serialize(payload);
            
            try
            {
                var response = await _httpClient.PostAsync(fullUrl, new StringContent(jsonPayload, Encoding.UTF8, "application/json"));
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                
                // Extraer el texto JSON dentro del objeto parts[0].text
                using (var doc = JsonDocument.Parse(responseJson))
                {
                    var partText = doc.RootElement.GetProperty("candidates")[0]
                                                  .GetProperty("content")
                                                  .GetProperty("parts")[0]
                                                  .GetProperty("text").GetString();

                    // El texto devuelto por Gemini es la instrucción JSON que necesitamos.
                    var instruction = JsonSerializer.Deserialize<IGeminiService.AiQueryInstruction>(partText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return instruction;
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"[ERROR] Gemini API HTTP Request Failed: {ex.Message}");
                throw new InvalidOperationException("Failed to connect to the Gemini AI service. Check API Key and network.", ex);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"[ERROR] Failed to parse Gemini response: {ex.Message}");
                throw new InvalidOperationException("AI response format was incorrect. Please try rephrasing the query.", ex);
            }
        }
    }
}