using System.Net.Http;
using System.Threading.Tasks;
using RequestExecutionService.Models;
using System;
using System.Linq;

namespace RequestExecutionService.Executors
{
    public class HttpExecutor : IExecutor
    {
        private readonly HttpClient _client;

        public HttpExecutor(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("DefaultClient");
        }

        public async Task<ExecutionResponse> ExecuteAsync(ExecutionRequest request)
        {
            var start = DateTime.UtcNow;
            var httpRequest = new HttpRequestMessage(new HttpMethod(request.Method), request.Path);
            foreach (var header in request.Headers)
            {
                // Filter headers as needed
                if (!httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    httpRequest.Content ??= new StringContent("");
                    httpRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }
            if (request.Body != null)
            {
                var json = System.Text.Json.JsonSerializer.Serialize(request.Body);
                httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            }
            var response = await _client.SendAsync(httpRequest);
            var body = await response.Content.ReadAsStringAsync();
            var end = DateTime.UtcNow;
            return new ExecutionResponse
            {
                RequestId = request.RequestId,
                CorrelationId = request.CorrelationId,
                ExecutorType = ExecutorType.Http,
                StartTimestampUtc = start,
                EndTimestampUtc = end,
                Status = response.IsSuccessStatusCode ? "Success" : "Failed",
                Attempts = new() {
                    new AttemptSummary {
                        AttemptNumber = 1,
                        Outcome = response.IsSuccessStatusCode ? "Success" : "PermanentFailure",
                        Duration = end - start,
                        ErrorMessage = response.IsSuccessStatusCode ? null : body
                    }
                },
                Result = new {
                    StatusCode = (int)response.StatusCode,
                    Headers = response.Headers.ToDictionary(h => h.Key, h => string.Join(",", h.Value)),
                    Body = body.Length > 2048 ? body.Substring(0, 2048) + "..." : body
                }
            };
        }
    }
}
