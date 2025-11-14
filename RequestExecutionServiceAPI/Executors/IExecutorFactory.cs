using RequestExecutionService.Models;

namespace RequestExecutionService.Executors
{
    public interface IExecutorFactory
    {
        IExecutor CreateExecutor(ExecutorType executorType);
    }
}
