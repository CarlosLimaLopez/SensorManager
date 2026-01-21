using Microsoft.Extensions.DependencyInjection;

namespace SensorManager.Services
{
    using Sensor;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ISensorService, SensorService>();
            services.AddScoped<SensorValidator>();
            return services;
        }
    }
}
