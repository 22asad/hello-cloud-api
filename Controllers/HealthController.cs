using Microsoft.AspNetCore.Mvc;
using HelloCloudApi.Services;

namespace HelloCloudApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IHealthService _healthService;

        public HealthController(IHealthService healthService)
        {
            _healthService = healthService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_healthService.GetStatus());
        }
    }
}
