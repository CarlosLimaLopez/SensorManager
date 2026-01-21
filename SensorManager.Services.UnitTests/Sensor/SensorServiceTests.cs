using System.ComponentModel.DataAnnotations;

namespace SensorManager.Sensor
{
    using Repositories;
    using Context;

    public class SensorServiceTests
    {
        [Fact]
        public async Task GetSensors_ReturnsListFromRepository()
        {
            // Arrange
            var expectedSensors = new List<Sensor>
            {
                new AnalogSensor("A"),
                new DigitalSensor("D")
            };
            var sensorRepository = new Mock<ISensorRepository>();
            sensorRepository.Setup(r => r.GetSensors()).ReturnsAsync(expectedSensors);

            var sensorValidator = new SensorValidator(sensorRepository.Object);
            var unitOfWorkMock = new Mock<IUnitOfWork<SensorManagerContext>>();

            var service = new SensorService(sensorRepository.Object, sensorValidator, unitOfWorkMock.Object);

            // Act
            var result = await service.GetSensors();

            // Assert
            Assert.Equal(expectedSensors, result);
        }

        [Fact]
        public async Task TryInsertSensor_ReturnsErrors_WhenValidationFails()
        {
            // Arrange
            var duplicatedTag = "DUPLICATE";
            var sensor = new AnalogSensor(duplicatedTag);

            var sensorRepositoryMock = new Mock<ISensorRepository>();
            sensorRepositoryMock
                .Setup(r => r.GetSensorByTag(duplicatedTag))
                .ReturnsAsync(sensor);

            var sensorValidator = new SensorValidator(sensorRepositoryMock.Object);

            var unitOfWorkMock = new Mock<IUnitOfWork<SensorManagerContext>>();

            var service = new SensorService(sensorRepositoryMock.Object, sensorValidator, unitOfWorkMock.Object);

            // Act
            var (resultSensor, resultErrors) = await service.TryInsertSensor(sensor);

            // Assert
            Assert.Equal(sensor, resultSensor);
            Assert.Single(resultErrors);
            Assert.Equal($"A sensor with tag '{duplicatedTag}' already exists", resultErrors.First().ErrorMessage);
            sensorRepositoryMock.Verify(r => r.Add(It.IsAny<Sensor>()), Times.Never);
            unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never);
        }

        [Fact]
        public async Task TryInsertSensor_InsertsAndCommits_WhenValidationPasses()
        {
            // Arrange
            var sensor = new DigitalSensor("UNIQUE");

            var sensorRepositoryMock = new Mock<ISensorRepository>();

            sensorRepositoryMock
                .Setup(r => r.GetSensorByTag("UNIQUE"))
                .ReturnsAsync((Sensor?)null);

            var sensorValidator = new SensorValidator(sensorRepositoryMock.Object);

            var unitOfWorkMock = new Mock<IUnitOfWork<SensorManagerContext>>();
            unitOfWorkMock.Setup(u => u.CompleteAsync()).Returns(Task.CompletedTask);

            var service = new SensorService(sensorRepositoryMock.Object, sensorValidator, unitOfWorkMock.Object);

            // Act
            var (resultSensor, resultErrors) = await service.TryInsertSensor(sensor);

            // Assert
            Assert.Equal(sensor, resultSensor);
            Assert.Empty(resultErrors);
            sensorRepositoryMock.Verify(r => r.Add(sensor), Times.Once);
            unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

    }
}
