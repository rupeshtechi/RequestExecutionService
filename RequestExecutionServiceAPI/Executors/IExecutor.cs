using System.Threading.Tasks;
using RequestExecutionService.Models;

namespace RequestExecutionService.Executors
{
    public interface IExecutor
    {
        Task<ExecutionResponse> ExecuteAsync(ExecutionRequest request);
    }
}
