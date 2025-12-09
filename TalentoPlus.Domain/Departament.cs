namespace TalentoPlus.Domain.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public virtual  ICollection<Employee> Employees { get; set; } = new List<Employee>();
    
    private Department() { }

    public Department (string name)
    {
        Name = name;
    }
}