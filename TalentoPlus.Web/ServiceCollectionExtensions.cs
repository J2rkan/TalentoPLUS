using Microsoft.Extensions.DependencyInjection;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure;
using TalentoPlus.Application.Handlers;
using TalentoPlus.Domain.Entities;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Web.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Use the Infrastructure DI registration (which now includes handlers)
            services.AddInfrastructure(configuration);
            
            return services;
        }
    }
}