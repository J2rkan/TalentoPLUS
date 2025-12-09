using Microsoft.Extensions.DependencyInjection;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Services;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace TalentoPlus.Web.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            // ----------------------------------------------------
            // 1. REGISTRO DE REPOSITORIOS (Domain -> Infrastructure)
            // ----------------------------------------------------
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // ----------------------------------------------------
            // 2. REGISTRO DE HANDLERS (Casos de Uso)
            // ----------------------------------------------------
            services.AddScoped<CreateEmployeeCommandHandler>();
            services.AddScoped<GetEmployeeListQueryHandler>();
            // Más Handlers para CRUD completo, Importación y Dashboard irían aquí.

            // ----------------------------------------------------
            // 3. REGISTRO DE SERVICIOS EXTERNOS (Domain -> Infrastructure)
            // ----------------------------------------------------
            
            // Servicio de Correo (aunque la web app no lo usa directamente, el Handler sí)
            services.AddTransient<IEmailService, SmtpEmailService>();

            // NUEVOS SERVICIOS DE INFRAESTRUCTURA PARA LA WEB APP:
            services.AddTransient<IExcelService, ExcelImportService>(); // Servicio para importar Excel (Lo crearemos luego)
            services.AddTransient<IPdfService, PdfSharpService>();     // Servicio para generar PDF (Lo crearemos luego)
            services.AddTransient<IGeminiService, GeminiApiProxy>();   // Servicio para la AI (Lo crearemos luego)

            // ----------------------------------------------------
            // 4. SERVICIOS DE CATÁLOGOS
            // ----------------------------------------------------
            services.AddScoped<IReadOnlyList<Department>>(sp => 
                sp.GetRequiredService<AppDbContext>().Departments.ToList());
            services.AddScoped<IReadOnlyList<JobTitle>>(sp => 
                sp.GetRequiredService<AppDbContext>().JobTitles.ToList());
            services.AddScoped<IReadOnlyList<EducationLevel>>(sp => 
                sp.GetRequiredService<AppDbContext>().EducationLevels.ToList());
            
            return services;
        }
    }
}