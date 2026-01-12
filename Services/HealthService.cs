namespace HelloCloudApi.Services
{
    public class HealthService : IHealthService
    {
        public string GetStatus()
        {
            return "API is running successfully 🚀";
        }
    }
}
