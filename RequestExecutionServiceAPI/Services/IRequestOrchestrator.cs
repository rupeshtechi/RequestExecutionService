using RequestExecutionService.Models;

namespace RequestExecutionService.Services
{
    public interface IRequestOrchestrator
    {
        Task<ExecutionResponse> ExecuteRequestAsync(ExecutionRequest request);
    }
}
