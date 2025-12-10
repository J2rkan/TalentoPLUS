using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Deparments { get; set; }
    public DbSet<JobTitle> JobTitles { get; set; }
    public DbSet<EducationLevel> EducationLevels { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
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
                new { Id = 1, Name = "Tecnología" },
                new { Id = 2, Name = "Recursos Humanos" },
                new { Id = 3, Name = "Ventas" }
            );
            modelBuilder.Entity<JobTitle>().HasData(
                new { Id = 1, Name = "Auxiliar" },
                new { Id = 2, Name = "Analista Senior" },
                new { Id = 3, Name = "Gerente" }
            );
            modelBuilder.Entity<EducationLevel>().HasData(
                new { Id = 1, Name = "Bachiller" },
                new { Id = 2, Name = "Profesional" },
                new { Id = 3, Name = "Maestría" }
            );
        });

    }
}
