using System.ComponentModel.DataAnnotations;

namespace SensorManager.Sensor
{
    using Property;

    /// <summary>
    /// Specifies the type of a sensor.
    /// </summary>
    public enum SensorType
    {
        Analog,
        Digital
    }

    /// <summary>
    /// Represents the abstract base class for all sensors.
    /// Contains common properties such as Id, Tag, Description, Type, and Properties.
    /// </summary>
    public abstract record Sensor
    {
        /// <summary>
        /// Gets the unique identifier for the sensor.
        /// </summary>
        [Key]
        public Guid Id { get; init; }

        /// <summary>
        /// Gets the unique tag identifying the sensor.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Tag { get; init; } = string.Empty;

        /// <summary>
        /// Gets an optional description for the sensor.
        /// </summary>
        [MaxLength(250)]
        public string? Description { get; init; }

        /// <summary>
        /// Gets the type of the sensor (Analog or Digital).
        /// </summary>
        [Required]
        public SensorType Type { get; init; }

        /// <summary>
        /// Gets the collection of properties associated with the sensor.
        /// </summary>
        public ICollection<SensorProperty> Properties { get; init; } = [];
    }
}
