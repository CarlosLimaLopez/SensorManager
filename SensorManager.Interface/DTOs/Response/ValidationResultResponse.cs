namespace SensorManager.Interface.DTOs.Response
{
    public class ValidationResultResponse
    {
        public string ErrorMessage { get; set; } = string.Empty;
        public List<string> MemberNames { get; set; } = new();
    }
}
