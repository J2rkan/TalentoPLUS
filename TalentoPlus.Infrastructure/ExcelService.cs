using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure;

public class ExcelService : IExcelService
{
    public IEnumerable<Employee> ParseEmployees(Stream excelStream)
    {
        var employees = new List<Employee>();
        
        using (var workbook = new XSSFWorkbook(excelStream))
        {
            var sheet = workbook.GetSheetAt(0);
            if (sheet.LastRowNum < 1) return employees;

            for (int i = 1; i <= sheet.LastRowNum; i++) // Skip header row (row 0)
            {
                var row = sheet.GetRow(i);
                if (row == null) continue;

                try 
                {
                    // Excel columns: Documento, Nombres, Apellidos, FechaNacimiento, Direccion, Telefono, Email, Cargo, Salario, FechaIngreso, Estado, NivelEducativo, PerfilProfesional, Departamento
                    var documento = GetCellValue(row.GetCell(0));
                    var nombres = GetCellValue(row.GetCell(1));
                    var apellidos = GetCellValue(row.GetCell(2));
                    var fechaNacimiento = GetCellValue(row.GetCell(3));
                    var direccion = GetCellValue(row.GetCell(4));
                    var telefono = GetCellValue(row.GetCell(5));
                    var email = GetCellValue(row.GetCell(6));
                    var cargo = GetCellValue(row.GetCell(7));          // JobTitle name
                    var salario = GetCellValue(row.GetCell(8));
                    var fechaIngreso = GetCellValue(row.GetCell(9));
                    var estado = GetCellValue(row.GetCell(10));
                    var nivelEducativo = GetCellValue(row.GetCell(11)); // EducationLevel name
                    var perfilProfesional = GetCellValue(row.GetCell(12));
                    var departamento = GetCellValue(row.GetCell(13));   // Department name
                    
                    // Basic validation - skip if essential fields are missing
                    if (string.IsNullOrWhiteSpace(documento) || string.IsNullOrWhiteSpace(email)) 
                        continue;

                    // Create employee entity
                    var employee = Employee.Create(documento, nombres, apellidos, email);
                    
                    // Parse and set birth date
                    if (DateTime.TryParse(fechaNacimiento, out var birthDate))
                    {
                        employee.BirthDate = birthDate.ToUniversalTime();
                    }

                    // Set address and phone
                    employee.Address = direccion;
                    employee.PhoneNumber = telefono;

                    // Parse and set salary
                    if (decimal.TryParse(salario, out var parsedSalary))
                    {
                        employee.Salary = parsedSalary;
                    }

                    // Parse and set hire date
                    if (DateTime.TryParse(fechaIngreso, out var hireDate))
                    {
                        employee.HireDate = hireDate.ToUniversalTime();
                    }
                    else
                    {
                        employee.HireDate = DateTime.UtcNow;
                    }

                    // Parse and set employee status
                    if (!string.IsNullOrWhiteSpace(estado))
                    {
                        // Map various status values to EmployeeStatus enum
                        var statusLower = estado.Trim().ToLower();
                        if (statusLower == "active" || statusLower == "activo" || statusLower == "activo")
                        {
                            employee.Status = EmployeeStatus.Active;
                        }
                        else if (statusLower == "inactive" || statusLower == "inactivo")
                        {
                            employee.Status = EmployeeStatus.Inactive;
                        }
                        else if (statusLower == "vacaciones" || statusLower == "vacation" || statusLower == "leave")
                        {
                            // Map Vacaciones to Inactive for now
                            employee.Status = EmployeeStatus.Inactive;
                        }
                        else
                        {
                            // Try to parse as enum, default to Active if fails
                            if (Enum.TryParse<EmployeeStatus>(estado, true, out var parsedStatus))
                            {
                                employee.Status = parsedStatus;
                            }
                            else
                            {
                                employee.Status = EmployeeStatus.Active; // Default
                            }
                        }
                    }
                    else
                    {
                        employee.Status = EmployeeStatus.Active;
                    }

                    // Set professional profile
                    employee.ProfessionalProfile = perfilProfesional;

                    // Store names temporarily in placeholder properties to be resolved later by the controller
                    // We'll use a custom property approach or pass this via a DTO
                    // For now, I'll add properties to track the names
                    employee.DepartmentName = departamento;
                    employee.JobTitleName = cargo;
                    employee.EducationLevelName = nivelEducativo;

                    employees.Add(employee);
                }
                catch (Exception ex)
                {
                    // Log error or skip row - in production, you'd want to log this
                    Console.WriteLine($"Error parsing row {i}: {ex.Message}");
                }
            }
        }

        return employees;
    }

    private string GetCellValue(ICell? cell)
    {
        if (cell == null) return string.Empty;
        
        // Handle different cell types
        switch (cell.CellType)
        {
            case CellType.Numeric:
                if (DateUtil.IsCellDateFormatted(cell))
                {
                    var date = cell.DateCellValue.Value;
                    return $"{date.Year:0000}-{date.Month:00}-{date.Day:00}";
                }
                return cell.NumericCellValue.ToString();
            case CellType.String:
                return cell.StringCellValue;
            case CellType.Boolean:
                return cell.BooleanCellValue.ToString();
            case CellType.Formula:
                return cell.ToString() ?? string.Empty;
            default:
                return string.Empty;
        }
    }
}
