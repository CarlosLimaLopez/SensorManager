namespace SensorManager.Sensor
{
    using Property;

    public class AnalogSensorTests
    {
        [Fact]
        public void AnalogSensor_InitializesWithCorrectProperties()
        {
            // Arrange
            var tag = "ANALOG-001";
            var description = "analog sensor description";

            // Act
            var sensor = new AnalogSensor(tag, description);

            // Assert
            Assert.Equal(tag, sensor.Tag);
            Assert.Equal(description, sensor.Description);
            Assert.Equal(SensorType.Analog, sensor.Type);

            var propertyTypes = sensor.Properties.Select(p => p.Tag).ToList();
            Assert.Contains(SensorPropertyType.PV, propertyTypes);
            Assert.Contains(SensorPropertyType.Max, propertyTypes);
            Assert.Contains(SensorPropertyType.Min, propertyTypes);
            Assert.Equal(3, propertyTypes.Count);
        }

        [Fact]
        public void AnalogSensor_DescriptionIsOptional()
        {
            // Act
            var sensor = new AnalogSensor("ANALOG-002");

            // Assert
            Assert.Null(sensor.Description);
        }
    }
}