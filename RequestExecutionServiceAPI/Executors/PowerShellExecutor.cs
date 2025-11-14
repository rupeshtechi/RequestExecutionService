using System.Threading.Tasks;
using RequestExecutionService.Models;
using System;
using System.Collections.Generic;

namespace RequestExecutionService.Executors
{
    public class PowerShellExecutor : IExecutor
    {
        private static readonly HashSet<string> AllowedCommands = new() { "Get-Mailbox", "Get-User", "Get-DistributionGroup" };

        public async Task<ExecutionResponse> ExecuteAsync(ExecutionRequest request)
        {
            var start = DateTime.UtcNow;
            var command = request.Path?.ToString();
            if (string.IsNullOrWhiteSpace(command) || !AllowedCommands.Contains(command))
            {
                // Command not allowed or missing
                return new ExecutionResponse
                {
                    RequestId = request.RequestId,
                    CorrelationId = request.CorrelationId,
                    ExecutorType = ExecutorType.PowerShell,
                    StartTimestampUtc = start,
                    EndTimestampUtc = DateTime.UtcNow,
                    Status = "ValidationFailed",
                    Attempts = new() {
                        new AttemptSummary {
                            AttemptNumber = 1,
                            Outcome = "PermanentFailure",
                            Duration = TimeSpan.Zero,
                            ErrorMessage = "Command not allowed or missing."
                        }
                    },
                    Result = null
                };
            }
            // Simulate session lifecycle
            var sessionId = Guid.NewGuid().ToString();
            bool sessionCreated = false, sessionDisposed = false;
            try
            {
                // Simulate session creation
                sessionCreated = true;
                await Task.Delay(50); // Simulate connect
                // Simulate command execution
                await Task.Delay(50); // Simulate command
                // Simulate session disposal
                sessionDisposed = true;
                await Task.Delay(10); // Simulate disconnect
            }
            catch (Exception ex)
            {
                sessionDisposed = true;
                return new ExecutionResponse
                {
                    RequestId = request.RequestId,
                    CorrelationId = request.CorrelationId,
                    ExecutorType = ExecutorType.PowerShell,
                    StartTimestampUtc = start,
                    EndTimestampUtc = DateTime.UtcNow,
                    Status = "Failed",
                    Attempts = new() {
                        new AttemptSummary {
                            AttemptNumber = 1,
                            Outcome = "PermanentFailure",
                            Duration = DateTime.UtcNow - start,
                            ErrorMessage = ex.Message
                        }
                    },
                    Result = new {
                        Command = command,
                        SessionId = sessionId,
                        SessionCreated = sessionCreated,
                        SessionDisposed = sessionDisposed,
                        StdOut = "",
                        StdErr = ex.Message,
                        Objects = Array.Empty<object>()
                    }
                };
            }
            var end = DateTime.UtcNow;
            return new ExecutionResponse
            {
                RequestId = request.RequestId,
                CorrelationId = request.CorrelationId,
                ExecutorType = ExecutorType.PowerShell,
                StartTimestampUtc = start,
                EndTimestampUtc = end,
                Status = "Success",
                Attempts = new() {
                    new AttemptSummary {
                        AttemptNumber = 1,
                        Outcome = "Success",
                        Duration = end - start,
                        ErrorMessage = null
                    }
                },
                Result = new {
                    Command = command,
                    SessionId = sessionId,
                    SessionCreated = sessionCreated,
                    SessionDisposed = sessionDisposed,
                    StdOut = $"Simulated output for {command}",
                    StdErr = "",
                    Objects = new[] { new { Name = "SampleObject", Value = 123 } }
                }
            };
        }
    }
}
