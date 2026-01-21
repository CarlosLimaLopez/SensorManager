using Microsoft.AspNetCore.Mvc;

namespace SensorManager.Sensor
{
    using Shared;

    [Route("api/[controller]")]
    [ApiController]
    public class SensorsController : ControllerBase
    {
        private readonly ISensorService _sensorService;

        public SensorsController(ISensorService sensorService)
        {
            _sensorService = sensorService;
        }

        [HttpPost("analog")]
        public Task<ActionResult<AnalogSensor>> PostAnalogSensor(AnalogSensor analogSensor)
            => InsertSensor(analogSensor);
        
        [HttpPost("digital")]
        public Task<ActionResult<DigitalSensor>> PostDigitalSensor(DigitalSensor digitalSensor)
            => InsertSensor(digitalSensor);
        
        private async Task<ActionResult<TSensor>> InsertSensor<TSensor>(TSensor sensor) where TSensor : Sensor
        {
            var result = await _sensorService.TryInsertSensor(sensor);

            if (result.errors.Any())
                return UnprocessableEntity(result.errors);

            return Created(nameof(GetSensors), result.Sensor);
        }


        [HttpGet]
        public async Task<ActionResult<List<Sensor>>> GetSensors()
        {
            var sensors = await _sensorService.GetSensors();

            return Ok(sensors);
        }
    }
}
