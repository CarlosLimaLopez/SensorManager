namespace SensorManager.Sensor
{
    using Property;

    /// <summary>
    /// Represents a digital sensor.
    /// When instantiated, it automatically includes only the PV property.
    /// </summary>
    public record DigitalSensor : Sensor
    {
        // Private constructor for EF Core
        private DigitalSensor() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="DigitalSensor"/> class.
        /// Sets the sensor type to Digital and adds the default property: PV.
        /// </summary>
        /// <param name="tag">The unique tag identifying the sensor. This value is required.</param>
        /// <param name="description">An optional description for the sensor.</param>
        public DigitalSensor(string tag, string? description = null)
        {
            Tag = tag;
            Description = description;
            Type = SensorType.Digital;
            Properties =
            [
                new SensorProperty(SensorPropertyType.PV)
            ];
        }
    }
}