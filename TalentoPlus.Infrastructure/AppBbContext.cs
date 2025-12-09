namespace TalentoPlus.Infrastructure;

public class AppBbContext : IdentityDbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Deparments { get; set; }
    public DbSet<JobTitle> JobTitles { get; set; }
    public DbSet<EducationLevel> EducationLevels { get; set; }

    public AppBbContext(DbContextOptions<AppBbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.DocumentNumber).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
            entity.HasOne(e => e.JobTitle)
                .WithMany(j => j.Employees)
                .HasForeignKey(e => e.JobTitleId)
                .IsRequired();
            entity.HasOne(e => e.EducationLevel)
                .WithMany(l => l.Employees)
                .HasForeignKey(e => e.EducationLevelId)
                .IsRequired();
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Tecnología" },
                new Department { Id = 2, Name = "Recursos Humanos" },
                new Department { Id = 3, Name = "Ventas" }
            );
            modelBuilder.Entity<JobTitle>().HasData(
                new JobTitle { Id = 1, Name = "Auxiliar" },
                new JobTitle { Id = 2, Name = "Analista Senior" },
                new JobTitle { Id = 3, Name = "Gerente" }
            );
            modelBuilder.Entity<EducationLevel>().HasData(
                new EducationLevel { Id = 1, Name = "Bachiller" },
                new EducationLevel { Id = 2, Name = "Profesional" },
                new EducationLevel { Id = 3, Name = "Maestría" }
            );
        });

    }

    public void SaveChanges()
    {
        throw new NotImplementedException();
    }

    public object Set<T>() where T : class
    {
        throw new NotImplementedException();
    }
}


