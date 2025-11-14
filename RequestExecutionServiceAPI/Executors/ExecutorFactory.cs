using RequestExecutionService.Models;

namespace RequestExecutionService.Executors
{
    public class ExecutorFactory : IExecutorFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExecutorFactory(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IExecutor CreateExecutor(ExecutorType executorType)
        {
            return executorType switch
            {
                ExecutorType.Http => new HttpExecutor(_httpClientFactory),
                ExecutorType.PowerShell => new PowerShellExecutor(),
                _ => null
            };
        }
    }
}
