using RequestExecutionService.Models;
using RequestExecutionService.Executors;
using RequestExecutionService.Resilience;
using RequestExecutionService.Logging;
using RequestExecutionService.Metrics;
using Microsoft.Extensions.Logging;

namespace RequestExecutionService.Services
{
    public class RequestOrchestrator : IRequestOrchestrator
    {
        private readonly IExecutorFactory _executorFactory;
        private readonly IResiliencePolicy _resiliencePolicy;
        private readonly IStructuredLogger _logger;
        private readonly IMetricsAggregator _metricsAggregator;
        private readonly ILogger<RequestOrchestrator> _systemLogger;

        public RequestOrchestrator(
            IExecutorFactory executorFactory,
            IResiliencePolicy resiliencePolicy,
            IStructuredLogger logger,
            IMetricsAggregator metricsAggregator,
            ILogger<RequestOrchestrator> systemLogger)
        {
            _executorFactory = executorFactory;
            _resiliencePolicy = resiliencePolicy;
            _logger = logger;
            _metricsAggregator = metricsAggregator;
            _systemLogger = systemLogger;
        }

        public async Task<ExecutionResponse> ExecuteRequestAsync(ExecutionRequest request)
        {
            _logger.LogRequest(request);
            _metricsAggregator.RecordRequest();

            var executor = _executorFactory.CreateExecutor(request.ExecutorType);
            if (executor == null)
            {
                var errorResponse = CreateErrorResponse(
                    request,
                    "ExecutorNotFound",
                    "No executor found for type.");
                    
                _logger.LogResponse(errorResponse);
                _metricsAggregator.RecordFailure(0);
                return errorResponse;
            }

            var execResponse = await _resiliencePolicy.ExecuteAsync(
                () => executor.ExecuteAsync(request),
                request);

            _logger.LogResponse(execResponse);
            
            var latencyMs = (long)(execResponse.EndTimestampUtc - execResponse.StartTimestampUtc).TotalMilliseconds;
            if (execResponse.Status == "Success")
                _metricsAggregator.RecordSuccess(latencyMs);
            else
                _metricsAggregator.RecordFailure(latencyMs);

            if ((execResponse.Attempts?.Count ?? 1) > 1)
                _metricsAggregator.RecordRetry();

            return execResponse;
        }

        private ExecutionResponse CreateErrorResponse(ExecutionRequest request, string status, string errorMessage)
        {
            return new ExecutionResponse
            {
                RequestId = request.RequestId,
                CorrelationId = request.CorrelationId,
                ExecutorType = request.ExecutorType,
                StartTimestampUtc = DateTime.UtcNow,
                EndTimestampUtc = DateTime.UtcNow,
                Status = status,
                Attempts = new List<AttemptSummary>
                {
                    new AttemptSummary
                    {
                        AttemptNumber = 1,
                        Outcome = "PermanentFailure",
                        Duration = TimeSpan.Zero,
                        ErrorMessage = errorMessage
                    }
                },
                Result = null
            };
        }
    }
}
