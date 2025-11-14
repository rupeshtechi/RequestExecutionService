using Microsoft.AspNetCore.Mvc;

namespace RequestExecutionService.Controllers
{
    [ApiController]
    [Route("ping")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Ping() => Ok("pong");
    }
}
