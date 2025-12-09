namespace TalentoPlus.Application.Queries
{
    // DTO para enviar la pregunta del usuario al Handler.
    public class AiQuery
    {
        public string Query { get; set; }
    }

    // DTO de respuesta.
    public class AiQueryResultDto
    {
        public string Result { get; set; }
    }
}