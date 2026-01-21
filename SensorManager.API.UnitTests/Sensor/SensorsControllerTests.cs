using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace SensorManager.Sensor
{
    public class SensorsControllerTests
    {
        #region PostAnalogSensor
        [Fact]
        public async Task PostAnalogSensor_ReturnsCreated_WhenValid()
        {
            // Arrange
            var analogSensor = new AnalogSensor("A1");
            var sensorServiceMock = new Mock<ISensorService>();
            sensorServiceMock
                .Setup(s => s.TryInsertSensor(analogSensor))
                .ReturnsAsync((analogSensor, Enumerable.Empty<ValidationResult>()));

            var controller = new SensorsController(sensorServiceMock.Object);

            // Act
            var result = await controller.PostAnalogSensor(analogSensor);

            // Assert
            var createdResult = Assert.IsType<CreatedResult>(result.Result);
            Assert.Equal(analogSensor, createdResult.Value);
        }

        [Fact]
        public async Task PostAnalogSensor_ReturnsUnprocessableEntity_WhenInvalid()
        {
            // Arrange
            var analogSensor = new AnalogSensor("DUPLICATE");
            var errors = new List<ValidationResult> { new ValidationResult("Duplicate tag") };
            var sensorServiceMock = new Mock<ISensorService>();
            sensorServiceMock
                .Setup(s => s.TryInsertSensor(analogSensor))
                .ReturnsAsync((analogSensor, errors));

            var controller = new SensorsController(sensorServiceMock.Object);

            // Act
            var result = await controller.PostAnalogSensor(analogSensor);

            // Assert
            var unprocessable = Assert.IsType<UnprocessableEntityObjectResult>(result.Result);
            Assert.Equal(errors, unprocessable.Value);
        }
        #endregion

        #region PostDigitalSensor
        [Fact]
        public async Task PostDigitalSensor_ReturnsCreated_WhenValid()
        {
            // Arrange
            var digitalSensor = new DigitalSensor("D1");
            var sensorServiceMock = new Mock<ISensorService>();
            sensorServiceMock
                .Setup(s => s.TryInsertSensor(digitalSensor))
                .ReturnsAsync((digitalSensor, Enumerable.Empty<ValidationResult>()));

            var controller = new SensorsController(sensorServiceMock.Object);

            // Act
            var result = await controller.PostDigitalSensor(digitalSensor);

            // Assert
            var createdResult = Assert.IsType<CreatedResult>(result.Result);
            Assert.Equal(digitalSensor, createdResult.Value);
        }

        [Fact]
        public async Task PostDigitalSensor_ReturnsUnprocessableEntity_WhenInvalid()
        {
            // Arrange
            var digitalSensor = new DigitalSensor("DUPLICATE");
            var errors = new List<ValidationResult> { new ValidationResult("Duplicate tag") };
            var sensorServiceMock = new Mock<ISensorService>();
            sensorServiceMock
                .Setup(s => s.TryInsertSensor(digitalSensor))
                .ReturnsAsync((digitalSensor, errors));

            var controller = new SensorsController(sensorServiceMock.Object);

            // Act
            var result = await controller.PostDigitalSensor(digitalSensor);

            // Assert
            var unprocessable = Assert.IsType<UnprocessableEntityObjectResult>(result.Result);
            Assert.Equal(errors, unprocessable.Value);
        }
        #endregion

        #region GetSensors
        [Fact]
        public async Task GetSensors_ReturnsOkWithSensors()
        {
            // Arrange
            var sensors = new List<Sensor>
            {
                new AnalogSensor("A1"),
                new DigitalSensor("D1")
            };
            var sensorServiceMock = new Mock<ISensorService>();
            sensorServiceMock.Setup(s => s.GetSensors()).ReturnsAsync(sensors);

            var controller = new SensorsController(sensorServiceMock.Object);

            // Act
            var result = await controller.GetSensors();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(sensors, okResult.Value);
        }
        #endregion
    }
}
