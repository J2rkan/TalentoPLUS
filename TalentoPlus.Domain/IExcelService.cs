using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain;

public interface IExcelService
{
    IEnumerable<Employee> ParseEmployees(Stream excelStream);
}
