namespace TalentoPlus.Domain;

public interface IGeminiService
{
    public record AiQueryIntruction(string Entity, string Condition, string Operation);

    Task<AiQueryIntruction> InterpretQueryAsync(string naturalLanguageQuery);
}