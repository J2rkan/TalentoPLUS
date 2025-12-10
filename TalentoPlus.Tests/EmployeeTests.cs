using Xunit;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Tests;

public class EmployeeTests
{
    [Fact]
    public void Create_ShouldReturnEmployee_WhenValidDataProvided()
    {
        // Arrange
        var doc = "123456";
        var first = "John";
        var last = "Doe";
        var email = "john@example.com";

        // Act
        var employee = Employee.Create(doc, first, last, email);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal(doc, employee.DocumentNumber);
        Assert.Equal(EmployeeStatus.Active, employee.Status);
    }

    [Fact]
    public void Create_ShouldThrowException_WhenDocumentIsMissing()
    {
        // Arrange
        var doc = "";
        var first = "John";
        var last = "Doe";
        var email = "john@example.com";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Employee.Create(doc, first, last, email));
    }
}
