using Microsoft.Extensions.DependencyInjection;

namespace SensorManager.Context
{
    using Sensor;

    public static class SensorManagerSeeder
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<SensorManagerContext>();

            context.Database.Migrate();

            if (context.Sensors.Any())
                return;   // Sensors was already seeded
            
            var analog = new AnalogSensor("Analog-0001", "Default analog sensor");
            var digital = new DigitalSensor("Digital-0001", "Default digital sensor");

            context.Sensors.AddRange(analog, digital);
            context.SaveChanges();
        }
    }
}
