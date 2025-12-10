using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Infrastructure;
using TalentoPlus.Application.Handlers;

namespace TalentoPlus.API;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        
        return services;
    }
}