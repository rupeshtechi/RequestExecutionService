using RequestExecutionService.Models;

namespace RequestExecutionService.Logging
{
    public class StructuredLogger : IStructuredLogger
    {
        private readonly Microsoft.Extensions.Logging.ILogger<StructuredLogger> _logger;

        public StructuredLogger(Microsoft.Extensions.Logging.ILogger<StructuredLogger> logger)
        {
            _logger = logger;
        }

        public void LogRequest(ExecutionRequest req)
        {
            var log = new
            {
                TimestampUtc = DateTime.UtcNow,
                Type = "Request",
                RequestId = req.RequestId,
                CorrelationId = req.CorrelationId,
                ExecutorType = req.ExecutorType.ToString(),
                Method = req.Method,
                Path = req.Path,
                Headers = req.Headers,
                Query = req.Query
            };
            _logger.LogInformation("Request: {@Log}", log);
        }

        public void LogResponse(ExecutionResponse resp)
        {
            var log = new
            {
                TimestampUtc = DateTime.UtcNow,
                Type = "Response",
                RequestId = resp.RequestId,
                CorrelationId = resp.CorrelationId,
                ExecutorType = resp.ExecutorType.ToString(),
                Status = resp.Status,
                Attempts = resp.Attempts?.Count ?? 0
            };
            _logger.LogInformation("Response: {@Log}", log);
        }
    }
}
