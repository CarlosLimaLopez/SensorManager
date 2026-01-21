namespace SensorManager.Interface.DTOs.Response
{
    public class SensorResponse
    {
        public Guid Id { get; set; }
        public string Tag { get; set; } = string.Empty;
        public string? Description { get; set; } = "";
        public string Type { get; set; } = "";
        public List<SensorPropertyResponse> Properties { get; set; } = new();
    }
}
