using System.ComponentModel.DataAnnotations;

namespace SensorManager.Sensor
{
    using Repositories;

    public class SensorValidator
    {
        private readonly ISensorRepository _sensorRepository;

        public SensorValidator(ISensorRepository sensorRepository)
        {
            _sensorRepository = sensorRepository;
        }

        public async Task<IEnumerable<ValidationResult>> ValidateInsertAsync(Sensor Sensor)
        {
            var errors = new List<ValidationResult>();

            var existing = await _sensorRepository.GetSensorByTag(Sensor.Tag);
            if (existing != null)
            {
                errors.Add(new ValidationResult(
                    $"A sensor with tag '{Sensor.Tag}' already exists",
                    [nameof(Sensor.Tag)]
                ));
            }

            return errors;
        }
    }
}
