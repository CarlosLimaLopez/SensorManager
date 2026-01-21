namespace SensorManager.Sensor
{
    using Repositories;

    public class SensorValidatorTests
    {
        [Fact]
        public async Task ValidateInsertAsync_ReturnsError_WhenSensorTagExists()
        {
            // Arrange
            var tag = "ABC123";

            var sensorRepositoryMock = new Mock<ISensorRepository>();

            var existingSensor = new AnalogSensor(tag);

            sensorRepositoryMock.Setup(r => r.GetSensorByTag(tag)).ReturnsAsync(existingSensor);

            var sensorValidator = new SensorValidator(sensorRepositoryMock.Object);

            var newSensor = new AnalogSensor(tag);

            // Act
            var results = await sensorValidator.ValidateInsertAsync(newSensor);

            // Assert
            var error = Assert.Single(results);
            Assert.Equal($"A sensor with tag '{tag}' already exists", error.ErrorMessage);
            Assert.Contains(nameof(Sensor.Tag), error.MemberNames);
        }

        [Fact]
        public async Task ValidateInsertAsync_ReturnsNoError_WhenSensorTagIsUnique()
        {
            // Arrange
            var sensorRepositoryMock = new Mock<ISensorRepository>();
            sensorRepositoryMock.Setup(r => r.GetSensorByTag("UNIQUE"))
                .ReturnsAsync((AnalogSensor)null);

            var sensorValidator = new SensorValidator(sensorRepositoryMock.Object);
            var newSensor = new AnalogSensor("UNIQUE");

            // Act
            var results = await sensorValidator.ValidateInsertAsync(newSensor);

            // Assert
            Assert.Empty(results);
        }
    }
}