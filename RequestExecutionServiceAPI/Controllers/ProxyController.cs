using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using RequestExecutionService.Services;
using RequestExecutionService.Models;
using FluentValidation;
using RequestExecutionService.Logging;
using RequestExecutionService.Metrics;

namespace RequestExecutionService.Controllers
{
    [ApiController]
    [Route("api/{**path}")]
    public class ProxyController : ControllerBase
    {
        private readonly IRequestOrchestrator _orchestrator;
        private readonly IValidator<ExecutionRequest> _validator;
        private readonly IStructuredLogger _logger;
        private readonly IMetricsAggregator _metricsAggregator;
        private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

        public ProxyController(
            IRequestOrchestrator orchestrator,
            IValidator<ExecutionRequest> validator,
            IStructuredLogger logger,
            IMetricsAggregator metricsAggregator,
            Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            _orchestrator = orchestrator;
            _validator = validator;
            _logger = logger;
            _metricsAggregator = metricsAggregator;
            _configuration = configuration;
        }

        [HttpGet, HttpPost, HttpPut, HttpPatch, HttpDelete]
        public async Task<IActionResult> CatchAll()
        {
            // Normalize incoming request
            _metricsAggregator.RecordRequest();
            
            var executorType = Request.Headers["X-Executor-Type"].ToString();
            var method = Request.Method;
            var path = Request.Path.Value;
            if (!string.IsNullOrEmpty(path) && path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring(5);
            }

            if (!string.IsNullOrEmpty(path))
            {
                path = Uri.UnescapeDataString(path);
            }
            var query = new Dictionary<string, string>();
            foreach (var kvp in Request.Query)
            {
                if (!query.ContainsKey(kvp.Key))
                    query[kvp.Key] = kvp.Value.ToString();
            }
            
            var headers = new Dictionary<string, string>();
            foreach (var kvp in Request.Headers)
                headers[kvp.Key] = kvp.Value.ToString();
            
            // Mask sensitive headers
            var maskedHeaders = SecretMasker.MaskHeaders(headers);
            
            object body = null;
            if (method != "GET" && method != "DELETE")
            {
                using var reader = new StreamReader(Request.Body);
                var bodyStr = reader.ReadToEndAsync().Result;
                
                // Enforce input size limit
                int maxKb = _configuration.GetSection("Limits").GetValue<int>("MaxBodySizeKb", 256);
                
                if (bodyStr.Length > maxKb * 1024)
                {
                    var errorResponse = new Models.ExecutionResponse
                    {
                        RequestId = headers.ContainsKey("X-Request-Id") ? headers["X-Request-Id"] : Guid.NewGuid().ToString(),
                        CorrelationId = headers.ContainsKey("X-Correlation-Id") ? headers["X-Correlation-Id"] : null,
                        ExecutorType = Models.ExecutorType.Http,
                        StartTimestampUtc = DateTime.UtcNow,
                        EndTimestampUtc = DateTime.UtcNow,
                        Status = "InputTooLarge",
                        Attempts = new List<Models.AttemptSummary>
                        {
                            new Models.AttemptSummary
                            {
                                AttemptNumber = 1,
                                Outcome = "PermanentFailure",
                                Duration = TimeSpan.Zero,
                                ErrorMessage = $"Request body exceeds {maxKb} KB limit."
                            }
                        },
                        Result = null
                    };
                    _logger.LogResponse(errorResponse);
                    _metricsAggregator.RecordFailure(0);
                    Response.Headers["X-Request-Id"] = errorResponse.RequestId;
                    Response.Headers["X-Correlation-Id"] = errorResponse.CorrelationId ?? "";
                    return BadRequest(errorResponse);
                }
                
                if (!string.IsNullOrWhiteSpace(bodyStr))
                    body = JsonSerializer.Deserialize<object>(bodyStr);
            }
            
            var req = new Models.ExecutionRequest
            {
                ExecutorType = Enum.TryParse<Models.ExecutorType>(executorType, true, out var et) ? et : Models.ExecutorType.Http,
                Method = method,
                Path = path,
                Query = query,
                Headers = maskedHeaders,
                Body = body,
                RequestId = headers.ContainsKey("X-Request-Id") ? headers["X-Request-Id"] : Guid.NewGuid().ToString(),
                CorrelationId = headers.ContainsKey("X-Correlation-Id") ? headers["X-Correlation-Id"] : null
            };

            // Validate request using FluentValidation
            var validationResult = await _validator.ValidateAsync(req);
            if (!validationResult.IsValid)
            {
                var firstError = validationResult.Errors.First();
                var errorResponse = new Models.ExecutionResponse
                {
                    RequestId = req.RequestId,
                    CorrelationId = req.CorrelationId,
                    ExecutorType = req.ExecutorType,
                    StartTimestampUtc = DateTime.UtcNow,
                    EndTimestampUtc = DateTime.UtcNow,
                    Status = "ValidationFailed",
                    Attempts = new List<Models.AttemptSummary>
                    {
                        new Models.AttemptSummary
                        {
                            AttemptNumber = 1,
                            Outcome = "PermanentFailure",
                            Duration = TimeSpan.Zero,
                            ErrorMessage = $"{firstError.ErrorCode}: {firstError.ErrorMessage}"
                        }
                    },
                    Result = null
                };
                _logger.LogResponse(errorResponse);
                _metricsAggregator.RecordFailure(0);
                Response.Headers["X-Request-Id"] = errorResponse.RequestId;
                Response.Headers["X-Correlation-Id"] = errorResponse.CorrelationId ?? "";
                return BadRequest(errorResponse);
            }

            // Execute request via orchestrator
            var execResponse = await _orchestrator.ExecuteRequestAsync(req);
                
            Response.Headers["X-Request-Id"] = execResponse.RequestId;
            Response.Headers["X-Correlation-Id"] = execResponse.CorrelationId ?? "";
            Response.Headers["X-Executor-Type"] = execResponse.ExecutorType.ToString();
            Response.Headers["X-Attempt-Count"] = execResponse.Attempts?.Count.ToString() ?? "1";
            
            return Ok(execResponse);
        }
    }
}
