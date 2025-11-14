namespace RequestExecutionService.Metrics
{
    public class MetricsAggregator : IMetricsAggregator
    {
        private int _requests = 0;
        private int _successful = 0;
        private int _failed = 0;
        private int _retried = 0;
        private readonly List<long> _latenciesMs = new();
        private readonly object _lock = new();

        public void RecordRequest() => Interlocked.Increment(ref _requests);

        public void RecordSuccess(long latencyMs)
        {
            Interlocked.Increment(ref _successful);
            lock (_lock)
            {
                _latenciesMs.Add(latencyMs);
            }
        }

        public void RecordFailure(long latencyMs)
        {
            Interlocked.Increment(ref _failed);
            lock (_lock)
            {
                _latenciesMs.Add(latencyMs);
            }
        }

        public void RecordRetry() => Interlocked.Increment(ref _retried);

        public object GetMetrics()
        {
            long[] latencies;
            lock (_lock)
            {
                latencies = _latenciesMs.ToArray();
            }

            var avg = latencies.Length > 0 ? latencies.Average() : 0;
            var p95 = latencies.Length > 0
                ? latencies.OrderBy(x => x).Skip((int)(latencies.Length * 0.95)).FirstOrDefault()
                : 0;

            return new
            {
                requests = _requests,
                successful = _successful,
                failed = _failed,
                retried = _retried,
                avgLatencyMs = avg,
                p95LatencyMs = p95
            };
        }
    }
}
