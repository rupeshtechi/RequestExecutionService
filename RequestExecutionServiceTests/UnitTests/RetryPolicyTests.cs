using RequestExecutionService.Models;
using RequestExecutionService.Resilience;
using System.Threading;

namespace RequestExecutionService.Tests.UnitTests
{
    public class RetryPolicyTests
    {
        private IConfiguration CreateTestConfiguration(int maxAttempts, int baseDelayMs, int timeoutSeconds)
        {
            var configData = new Dictionary<string, string>
             {
                 {"RetryPolicy:MaxAttempts", maxAttempts.ToString()},
                 {"RetryPolicy:BaseDelayMs", baseDelayMs.ToString()},
                 {"RetryPolicy:TimeoutSeconds", timeoutSeconds.ToString()}
             };
            return new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();
        }

        [Fact]
        public async Task SuccessAfterFailure_ShouldRetryAndSucceed()
        {
            // Arrange
            int callCount = 0;
            var config = CreateTestConfiguration(maxAttempts: 2, baseDelayMs: 10, timeoutSeconds: 1);
            var policy = new RetryPolicy(config);
            var req = new ExecutionRequest { ExecutorType = ExecutorType.Http, Method = "GET", Path = "/" };

            // Act
            var result = await policy.ExecuteAsync(async () => {
                callCount++;
                if (callCount < 2)
                    throw new Exception("Transient error");
                return new ExecutionResponse { Status = "Success", Attempts = new() };
            }, req);

            // Assert
            Assert.Equal("Success", result.Status);
            Assert.Equal(2, result.Attempts.Count);
        }

        [Fact]
        public async Task PermanentFailure_ShouldNotSucceed()
        {
            // Arrange
            var config = CreateTestConfiguration(maxAttempts: 3, baseDelayMs: 10, timeoutSeconds: 1);
            var policy = new RetryPolicy(config);
            var req = new ExecutionRequest { ExecutorType = ExecutorType.Http, Method = "GET", Path = "/" };

            // Act
            var result = await policy.ExecuteAsync(async () => {
                throw new Exception("Always fails");
            }, req);

            // Assert
            Assert.Equal("Failed", result.Status);
            Assert.Equal(3, result.Attempts.Count);
        }
    }
}
