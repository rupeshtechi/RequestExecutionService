using Microsoft.VisualStudio.TestPlatform.ObjectModel.DataCollection;
using RequestExecutionService.Executors;
using RequestExecutionService.Models;
using System.Threading.Tasks;
using Xunit;

namespace RequestExecutionService.Tests.UnitTests
{
    public class HttpExecutorTests
    {
        [Fact]
        public async Task HttpExecutor_ShouldReturnResponse()
        {
            // Arrange
            var services = new ServiceCollection();
            services.AddHttpClient();
            var serviceProvider = services.BuildServiceProvider();
            var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
            var executor = new HttpExecutor(httpClientFactory);
            var req = new ExecutionRequest
            {
                ExecutorType = ExecutorType.Http,
                Method = "GET",
                Path = "https://httpbin.org/get",
                RequestId = "test-123",
                CorrelationId = "corr-456"
            };

            // Act
            var resp = await executor.ExecuteAsync(req);

            // Assert
            Assert.NotNull(resp);
            Assert.True(resp.Status == "Success" || resp.Status == "Failed");
            Assert.NotNull(resp.Result);
            Assert.Equal("test-123", resp.RequestId);
        }
    }
}
