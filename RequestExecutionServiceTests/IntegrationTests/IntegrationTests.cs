using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;

namespace RequestExecutionService.Tests.IntegrationTests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task HealthEndpoint_ShouldReturnPong()
        {
            // Arrange 
            var response = await _client.GetAsync("/ping");

            // Act
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Equal("pong", content);
        }

        [Fact]
        public async Task MetricsEndpoint_ShouldReturnMetrics()
        {
            // Arrange
            var response = await _client.GetAsync("/metrics");

            // Act
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("requests", content);
        }

        [Fact]
        public async Task ProxyEndpoint_HttpExecutor_ShouldReturnSuccess()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/test");
            request.Headers.Add("X-Executor-Type", "Http");
            request.Headers.Add("X-Request-Id", "integration-test-1");

            // Act
            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("requestId", content, StringComparison.OrdinalIgnoreCase);
        }

        

        [Fact]
        public async Task ProxyEndpoint_PowerShellExecutor_DeniedCommand_ShouldFail()
        {
            // Arrange
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/ps");
            request.Headers.Add("X-Executor-Type", "PowerShell");
            request.Headers.Add("X-Request-Id", "integration-test-3");
            request.Content = new StringContent("\"Remove-Mailbox\"", Encoding.UTF8, "application/json");

            // Act
            var response = await _client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("Command not allowed or missing.", content, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ProxyEndpoint_OversizedBody_ShouldReturnInputTooLarge()
        {
            // Arrange
            var largeBody = new string('x', 300 * 1024); // 300KB
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/test");
            request.Headers.Add("X-Executor-Type", "Http");
            request.Content = new StringContent(largeBody, Encoding.UTF8, "application/json");

            // Act
            var response = await _client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("InputTooLarge", content);
        }
    }
}
