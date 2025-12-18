using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace MyApp.Infrastructure
{
    public static class DIConfiguration
    {
        public static IServiceCollection AddDIInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            // Add service configurations here
            return services;
        }
    }
}