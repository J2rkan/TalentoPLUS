namespace TalentoPlus.Domain.Entities;

public class EducationLevel
{
    public int Id { get; set; }
    public string Name { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    private  EducationLevel() {}
    
    public EducationLevel(string name)
    {
        Name = name;
    }

}