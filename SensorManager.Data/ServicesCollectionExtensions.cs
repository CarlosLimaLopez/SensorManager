using Microsoft.Extensions.DependencyInjection;

namespace SensorManager.Data
{
    using Repositories;
    using Context;
    using Microsoft.Extensions.Configuration;

    public static class ServicesCollectionExtensions
    {
        public static IServiceCollection AddSensorManagerContext( 
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            services.AddDbContext<SensorManagerContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("Database")));
            return services;
        }
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<ISensorRepository, SensorRepository>();

            return services;
        }

        public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork<SensorManagerContext>, UnitOfWork<SensorManagerContext>>();

            return services;
        }
    }
}
