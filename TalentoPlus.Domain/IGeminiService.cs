namespace TalentoPlus.Domain;

public interface IGeminiService
{
    public record AiQueryInstruction(string Entity, string Condition, string Operation);

    Task<AiQueryInstruction> InterpretQueryAsync(string naturalLanguageQuery);
}