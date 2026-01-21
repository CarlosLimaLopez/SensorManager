namespace SensorManager.Interface.DTOs.Request
{
    public class AddSensorRequest
    {
        public string Tag { get; set; } = string.Empty;
        public string? Description { get; set; } = "";
    }
}
