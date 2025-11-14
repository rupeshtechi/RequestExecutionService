using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace RequestExecutionService.Models
{
    public enum ExecutorType
    {
        Http,
        PowerShell
    }

    public class ExecutionRequest
    {
        public ExecutorType ExecutorType { get; set; }
        public string Method { get; set; } // GET, POST, etc.
        public string Path { get; set; }
        public Dictionary<string, string> Query { get; set; } = new();
        public Dictionary<string, string> Headers { get; set; } = new();
        public object Body { get; set; }
        public string RequestId { get; set; }
        public string CorrelationId { get; set; }
    }

    public class ExecutionResponse
    {
        public string RequestId { get; set; }
        public string CorrelationId { get; set; }
        public ExecutorType ExecutorType { get; set; }
        public DateTime StartTimestampUtc { get; set; }
        public DateTime EndTimestampUtc { get; set; }
        public string Status { get; set; } // Success, Failed, Retried, etc.
        public List<AttemptSummary> Attempts { get; set; } = new();
        public object Result { get; set; }
    }

    public class AttemptSummary
    {
        public int AttemptNumber { get; set; }
        public string Outcome { get; set; } // Success, TransientFailure, PermanentFailure
        public TimeSpan Duration { get; set; }
        public string ErrorMessage { get; set; }
    }
}
