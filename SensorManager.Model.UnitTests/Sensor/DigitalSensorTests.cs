namespace SensorManager.Sensor
{
    using Property;

    public class DigitalSensorTests
    {
        [Fact]
        public void DigitalSensor_InitializesWithCorrectProperties()
        {
            // Arrange
            var tag = "DIGITAL-001";
            var description = "digital sensor description";

            // Act
            var sensor = new DigitalSensor(tag, description);

            // Assert
            Assert.Equal(tag, sensor.Tag);
            Assert.Equal(description, sensor.Description);
            Assert.Equal(SensorType.Digital, sensor.Type);

            var propertyTypes = sensor.Properties.Select(p => p.Tag).ToList();
            Assert.Contains(SensorPropertyType.PV, propertyTypes);
            Assert.Single(propertyTypes);
        }

        [Fact]
        public void DigitalSensor_DescriptionIsOptional()
        {
            // Act
            var sensor = new DigitalSensor("DIGITAL-002");

            // Assert
            Assert.Null(sensor.Description);
        }
    }
}
