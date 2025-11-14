namespace RequestExecutionService.Metrics
{
    public interface IMetricsAggregator
    {
        void RecordRequest();
        void RecordSuccess(long latencyMs);
        void RecordFailure(long latencyMs);
        void RecordRetry();
        object GetMetrics();
    }
}
