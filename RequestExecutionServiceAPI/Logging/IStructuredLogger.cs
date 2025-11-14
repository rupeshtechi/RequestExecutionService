using RequestExecutionService.Models;

namespace RequestExecutionService.Logging
{
    public interface IStructuredLogger
    {
        void LogRequest(ExecutionRequest request);
        void LogResponse(ExecutionResponse response);
    }
}
