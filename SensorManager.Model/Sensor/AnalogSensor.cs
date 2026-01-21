namespace SensorManager.Sensor
{
    using Property;

    /// <summary>
    /// Represents an analog sensor.
    /// When instantiated, it automatically includes the PV, Max, and Min properties.
    /// </summary>
    public record AnalogSensor : Sensor
    {
        // Private constructor for EF Core
        private AnalogSensor() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalogSensor"/> class.
        /// Sets the sensor type to Analog and adds the default properties: PV, Max, and Min.
        /// </summary>
        /// <param name="tag">The unique tag identifying the sensor. This value is required.</param>
        /// <param name="description">An optional description for the sensor.</param>
        public AnalogSensor(string tag, string? description = null)
        {
            Tag = tag;
            Description = description;
            Type = SensorType.Analog;

            Properties =
            [
                new SensorProperty(SensorPropertyType.PV),
                new SensorProperty(SensorPropertyType.Max),
                new SensorProperty(SensorPropertyType.Min),
            ];
        }
    }
}
