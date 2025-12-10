using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain;

public interface IPdfService
{
    Task<byte[]> GenerateResumePdfAsync (Employee employee);
}