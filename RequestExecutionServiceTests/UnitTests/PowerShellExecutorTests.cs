using RequestExecutionService.Executors;
using RequestExecutionService.Models;

namespace RequestExecutionService.Tests.UnitTests
{
    public class PowerShellExecutorTests
    {
        [Fact]
        public async Task AllowedCommand_ShouldSucceed()
        {
            // Arrange
            var executor = new PowerShellExecutor();
            var req = new ExecutionRequest { ExecutorType = ExecutorType.PowerShell, Method = "POST", Path = "Get-Mailbox", Body = "Get-Mailbox" };

            // Act
            var resp = await executor.ExecuteAsync(req);

            // Assert
            Assert.Equal("Success", resp.Status);
            Assert.Equal("Get-Mailbox", resp.Result.GetType().GetProperty("Command")?.GetValue(resp.Result));
        }

        [Fact]
        public async Task DeniedCommand_ShouldFail()
        {
            // Arrange
            var executor = new PowerShellExecutor();
            var req = new ExecutionRequest { ExecutorType = ExecutorType.PowerShell, Method = "POST", Path = "/ps", Body = "Remove-Mailbox" };

            // Act
            var resp = await executor.ExecuteAsync(req);

            // Assert
            Assert.Equal("ValidationFailed", resp.Status);
        }
    }
}
