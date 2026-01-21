namespace SensorManager.Repositories
{
    using Context;
    using Sensor;

    public interface ISensorRepository
    {
        /// <summary>
        /// Adds a new sensor to the context.
        /// </summary>
        /// <param name="sensor">The sensor entity to add.</param>
        void Add(Sensor sensor);

        /// <summary>
        /// Retrieves all sensors as a list asynchronously.
        /// </summary>
        /// <returns>The task result contains the list of sensors.</returns>
        Task<List<Sensor>> GetSensors();

        /// <summary>
        /// Retrieves a sensor by its unique tag asynchronously.
        /// </summary>
        /// <param name="tag">The unique tag identifying the sensor.</param>
        /// <returns>
        /// The task result contains the sensor entity if found; otherwise, <c>null</c>.
        /// </returns>
        Task<Sensor?> GetSensorByTag(string tag);
    }

    /// <summary>
    /// Provides methods to interact with the sensor data in the database.
    /// </summary>
    public class SensorRepository : ISensorRepository
    {
        private readonly SensorManagerContext _sensorManagerContext;

        public SensorRepository(SensorManagerContext sensorManagerContext)
        {
            _sensorManagerContext = sensorManagerContext;
        }

        /// <inheritdoc/>
        public void Add(Sensor sensor) => _sensorManagerContext.Sensors.Add(sensor);

        /// <inheritdoc/>
        public Task<List<Sensor>> GetSensors() => _sensorManagerContext.Sensors.Include(s => s.Properties).ToListAsync();

        /// <inheritdoc/>
        public Task<Sensor?> GetSensorByTag(string tag) => _sensorManagerContext.Sensors.FirstOrDefaultAsync(s => s.Tag == tag);
    }
}
