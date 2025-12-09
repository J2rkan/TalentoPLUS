namespace TalentoPlus.API;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            
            
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();


           
            services.AddScoped<CreateEmployeeCommandHandler>();

           
            services.AddScoped<GetEmployeeListQueryHandler>();
            
           
            services.AddTransient<IEmailService, SmtpEmailService>();

            // Los servicios de PDF y Gemini se registrarían aquí cuando estén implementados.
            // services.AddTransient<IPdfService, PdfService>();
            // services.AddTransient<IGeminiService, GeminiService>();


            // ----------------------------------------------------
            // 4. SERVICIOS DE CATÁLOGOS ÚTILES PARA LA UI/API (No Repositorios)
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