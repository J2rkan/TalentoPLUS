using Xunit;
using TalentoPlus.Infrastructure;
using System.IO;
using System.Text;
using NPOI.XSSF.UserModel;

namespace TalentoPlus.Tests;

public class ExcelServiceTests
{
    [Fact]
    public void ParseEmployees_ShouldReturnEmployees_WhenFileIsValid()
    {
        // Arrange
        var service = new ExcelService();
        using var stream = new MemoryStream();
        
        // Create a simple Excel file in memory
        var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet("Employees");
        var header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("Document");
        header.CreateCell(1).SetCellValue("First");
        header.CreateCell(2).SetCellValue("Last");
        header.CreateCell(3).SetCellValue("Email");

        var row1 = sheet.CreateRow(1);
        row1.CreateCell(0).SetCellValue("111");
        row1.CreateCell(1).SetCellValue("Alice");
        row1.CreateCell(2).SetCellValue("Smith");
        row1.CreateCell(3).SetCellValue("alice@example.com");

        workbook.Write(stream);
        stream.Position = 0;

        // Act
        var result = service.ParseEmployees(stream);

        // Assert
        Assert.Single(result);
        Assert.Equal("Alice", result.First().FirstName);
    }
}
