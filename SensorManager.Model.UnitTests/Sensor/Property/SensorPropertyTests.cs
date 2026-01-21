namespace SensorManager.Sensor.Property
{
    public class SensorPropertyTests
    {
        [Fact]
        public void Constructor_SetsTagCorrectly()
        {
            // Act
            var property = new SensorProperty(SensorPropertyType.Max);

            // Assert
            Assert.Equal(SensorPropertyType.Max, property.Tag);
        }

        [Theory]
        [InlineData(SensorPropertyType.PV)]
        [InlineData(SensorPropertyType.Max)]
        [InlineData(SensorPropertyType.Min)]
        public void Constructor_SetsCorrectTag_ForAllEnumValues(SensorPropertyType type)
        {
            // Act
            var property = new SensorProperty(type);

            // Assert
            Assert.Equal(type, property.Tag);
        }
    }
}
