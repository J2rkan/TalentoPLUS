namespace TalentoPlus.Domain.Entities;

public class JobTitle
{
    public int Id { get; set; }
    public string Name { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    
    private JobTitle() { }

    public JobTitle(string name)
    {
        Name = name;
    }
}