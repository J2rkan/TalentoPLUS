using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Register Repository Pattern
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        // Register Services
        services.AddScoped<IEmailService>(provider =>
        {
            var host = configuration["Email:Host"] ?? "smtp.example.com";
            var port = int.TryParse(configuration["Email:Port"], out var p) ? p : 587;
            var username = configuration["Email:Username"] ?? "user";
            var password = configuration["Email:Password"] ?? "pass";
            return new SmtpEmailService(host, port, username, password);
        });
        services.AddScoped<IExcelService, ExcelService>();
        services.AddScoped<IPdfService, PdfSharpService>();
        services.AddScoped<IGeminiService>(provider =>
        {
            var apiKey = configuration["Gemini:ApiKey"];
            return new GeminiApiProxy(apiKey);
        });

        // Register Application Handlers
        services.AddScoped<TalentoPlus.Application.Handlers.AiQueryHandler>();
        
        // Register JWT Service
        services.AddScoped<IJwtService, Services.JwtService>();

        // Configure PDFSharp Font Resolver
        PdfSharp.Fonts.GlobalFontSettings.FontResolver = new CustomFontResolver();

        return services;
    }
}
