using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.DTO;
using MyApp.Application.Interfaces.Common;
using MyApp.Application.Interfaces.IRepositories;
using MyApp.Application.Repositories;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Repositories.Common;

namespace MyApp.Infrastructure
{
    public static class DIConfiguration
    {
        public static IServiceCollection AddDIInfrastructure(this IServiceCollection services, AppSettings configuration)
        {
            services.AddDbContext<AppDBContext>(options =>
                options.UseNpgsql(configuration.ConnectionStrings.DefaultConnection));

            services.AddScoped<IMedicineRepository, MedicineRepository>();
            
            
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<AppDbContextInitializer>();
            // Add service configurations here
            return services;
        }
    }
}