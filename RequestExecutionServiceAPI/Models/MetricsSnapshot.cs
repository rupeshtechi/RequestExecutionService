namespace RequestExecutionService.Models
{
    public class MetricsSnapshot
    {
        public int TotalRequests { get; init; }
        public int Successful { get; init; }
        public int Failed { get; init; }
        public int Retried { get; init; }
        public double AvgLatencyMs { get; init; }
        public long P95LatencyMs { get; init; }
    }
}
