using System.ComponentModel.DataAnnotations;

namespace SensorManager.Sensor.Property
{
    /// <summary>
    /// Enumerates the possible types of sensor properties.
    /// </summary>
    public enum SensorPropertyType
    {
        PV,
        Max,
        Min
    }

    /// <summary>
    /// Represents a property associated with a sensor.
    /// </summary>
    public class SensorProperty
    {
        /// <summary>
        /// Initializes a new instance of the SensorProperty class with the specified property type.
        /// </summary>
        /// <param name="tag">The type of the sensor property (e.g., PV, Max, Min).</param>
        public SensorProperty(SensorPropertyType tag)
        {
            Tag = tag;
        }

        /// <summary>
        /// Gets the unique identifier for the sensor property.
        /// </summary>
        [Key]
        public Guid Id { get; init; }

        /// <summary>
        /// Gets the type of the sensor property.
        /// </summary>
        [Required]
        public SensorPropertyType Tag { get; init; }

        // This property has been implicitly declared in the OnModelCreating method
        // of the dbContext, as its use is not required for the requested functionality in the application.
        //public Guid SensorId { get; init; }
    }
}
