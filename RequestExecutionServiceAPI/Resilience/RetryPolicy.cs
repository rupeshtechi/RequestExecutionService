using System;
using System.Threading.Tasks;
using RequestExecutionService.Models;

namespace RequestExecutionService.Resilience
{
    public interface IResiliencePolicy
    {
        Task<ExecutionResponse> ExecuteAsync(Func<Task<ExecutionResponse>> action, ExecutionRequest request);
    }

    public class RetryPolicy : IResiliencePolicy
    {
        private readonly int _maxAttempts;
        private readonly TimeSpan _baseDelay;
        private readonly TimeSpan _timeout;
        private readonly Random _jitter = new();


        public RetryPolicy(IConfiguration configuration)
        {
            _maxAttempts = configuration.GetSection("RetryPolicy").GetValue<int>("MaxAttempts", 3);
            var baseDelayMs = configuration.GetSection("RetryPolicy").GetValue<int>("BaseDelayMs", 1000);
            var timeoutSeconds = configuration.GetSection("RetryPolicy").GetValue<int>("TimeoutSeconds", 30);

            _baseDelay = TimeSpan.FromMilliseconds(baseDelayMs);
            _timeout = TimeSpan.FromSeconds(timeoutSeconds);
        }

        public async Task<ExecutionResponse> ExecuteAsync(Func<Task<ExecutionResponse>> action, ExecutionRequest request)
        {
            var attempts = new System.Collections.Generic.List<AttemptSummary>();
            DateTime start = DateTime.UtcNow;
            for (int attempt = 1; attempt <= _maxAttempts; attempt++)
            {
                var attemptStart = DateTime.UtcNow;
                try
                {
                    var execTask = action();
                    if (await Task.WhenAny(execTask, Task.Delay(_timeout)) == execTask)
                    {
                        var result = await execTask;
                        attempts.Add(new AttemptSummary
                        {
                            AttemptNumber = attempt,
                            Outcome = result.Status == "Success" ? "Success" : "TransientFailure",
                            Duration = DateTime.UtcNow - attemptStart,
                            ErrorMessage = result.Status == "Success" ? null : result.Attempts?[0]?.ErrorMessage
                        });
                        if (result.Status == "Success")
                        {
                            result.Attempts = attempts;
                            result.StartTimestampUtc = start;
                            result.EndTimestampUtc = DateTime.UtcNow;
                            return result;
                        }
                    }
                    else
                    {
                        attempts.Add(new AttemptSummary
                        {
                            AttemptNumber = attempt,
                            Outcome = "TransientFailure",
                            Duration = _timeout,
                            ErrorMessage = "Timeout"
                        });
                    }
                }
                catch (Exception ex)
                {
                    attempts.Add(new AttemptSummary
                    {
                        AttemptNumber = attempt,
                        Outcome = "TransientFailure",
                        Duration = DateTime.UtcNow - attemptStart,
                        ErrorMessage = ex.Message
                    });
                }
                // Exponential backoff with jitter
                var delay = TimeSpan.FromMilliseconds(_baseDelay.TotalMilliseconds * Math.Pow(2, attempt - 1))
                    + TimeSpan.FromMilliseconds(_jitter.Next(0, 100));
                await Task.Delay(delay);
            }
            // Permanent failure after retries
            return new ExecutionResponse
            {
                RequestId = request.RequestId,
                CorrelationId = request.CorrelationId,
                ExecutorType = request.ExecutorType,
                StartTimestampUtc = start,
                EndTimestampUtc = DateTime.UtcNow,
                Status = "Failed",
                Attempts = attempts,
                Result = null
            };
        }
    }
}
