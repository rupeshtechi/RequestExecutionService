using Microsoft.AspNetCore.Mvc;
using RequestExecutionService.Metrics;

namespace RequestExecutionService.Controllers
{
    [ApiController]
    [Route("metrics")]
    public class MetricsController : ControllerBase
    {
        private readonly IMetricsAggregator _metrics;

        public MetricsController(IMetricsAggregator metrics)
        {
            _metrics = metrics;
        }

        [HttpGet]
        public IActionResult GetMetrics()
        {
            var metrics = _metrics.GetMetrics();
            return Ok(metrics);
        }
    }
}
