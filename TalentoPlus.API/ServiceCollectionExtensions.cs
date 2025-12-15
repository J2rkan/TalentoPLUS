using TalentoPlus.Application;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Infrastructure;

namespace TalentoPlus.API;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        
        // Register Application Handlers
        services.AddScoped<CreateEmployeeCommandHandler>();
        services.AddScoped<GetEmployeeListQueryHandler>();
        services.AddScoped<EmployeeLoginCommandHandler>();
        services.AddScoped<AiQueryHandler>();
        
        return services;
    }
}