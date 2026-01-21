using System.ComponentModel.DataAnnotations;

namespace SensorManager.Sensor
{
    using Repositories;
    using Context;

    public interface ISensorService
    {
        /// <summary>
        /// Attempts to insert a new sensor after validation.
        /// </summary>
        /// <param name="Sensor">The sensor entity to insert.</param>
        /// <returns>
        /// A tuple containing the sensor and a collection of validation errors, if any.
        /// If the insertion is successful, the errors collection will be empty.
        /// </returns>
        Task<(Sensor Sensor, IEnumerable<ValidationResult> errors)> TryInsertSensor(Sensor Sensor);

        /// <summary>
        /// Retrieves all sensors as a list asynchronously.
        /// </summary>
        /// <returns>The task result contains the list of sensors.</returns>
        Task<List<Sensor>> GetSensors();
    }

    /// <summary>
    /// Provides business logic for managing sensors, including validation.
    /// </summary>
    public class SensorService : ISensorService
    {
        private readonly ISensorRepository _sensorRepository;
        private readonly SensorValidator _sensorValidator;
        private readonly IUnitOfWork<SensorManagerContext> _unitOfWork;
        
        public SensorService(
            ISensorRepository sensorRepository,
            SensorValidator sensorValidator,
            IUnitOfWork<SensorManagerContext> unitOfWork
            )
        {
            _sensorRepository = sensorRepository;
            _sensorValidator = sensorValidator;
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public Task<List<Sensor>> GetSensors() => _sensorRepository.GetSensors();

        /// <inheritdoc/>
        public async Task<(Sensor Sensor, IEnumerable<ValidationResult> errors)> TryInsertSensor(Sensor sensor)
        {
            var errors = await _sensorValidator.ValidateInsertAsync(sensor);
            if (errors.Any())
                return (sensor, errors);

            _sensorRepository.Add(sensor);

            await _unitOfWork.CompleteAsync();

            return (sensor, []);
        }
    }
}
