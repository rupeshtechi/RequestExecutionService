# Remote Request Execution Service

## Overview
A production-grade, extensible remote request execution service in C# (.NET 8) that accepts client requests, routes them to HTTP or PowerShell backends, applies resilience, and returns structured, observable results.

```

  Proxy Controller 
      ↓
   Validation      
      ↓
 Resilience Policy 
      ↓
   Executor      
 (HTTP/PowerShell) 
      ↓
 Response Envelope 
```

## Design Decisions & Trade-offs
- **Minimal API & DI**: Simple, modular, easy to extend.
- **Resilience**: Exponential backoff, jitter, per-attempt timeout. Retry only on transient errors.
- **Security**: Input size limits, token masking, PowerShell allowlist, session disposal.
- **Observability**: Structured JSON logging, in-memory metrics, trace headers.
- **Extensibility**: Pluggable executors and policies via interfaces.

## Resilience Strategy
- **Retry**: Exponential backoff (baseDelay * 2^attempt + jitter), max attempts configurable.
- **Timeout**: Per-attempt timeout enforced.
- **Transient Classification**: Network errors, timeouts, 5xx are retried; validation/auth errors are not.

## Security Considerations
- Input body size limit (default 256 KB, configurable).
- Sensitive headers masked in logs.
- PowerShell executor only allows safe commands; session always disposed.

## Testing Approach
- xUnit unit tests for validation, retry, timeout, executor selection, response envelope.
- Integration test for HTTP executor (can use in-memory/test server).
- Deterministic: no sleeps, abstracted timing.

## How to Run Locally
1. **.NET CLI**
   - `dotnet build`
   - `dotnet run`
2. **Docker**
   - `docker build -t request-exec-service .`
   - `docker run -p 8080:80 request-exec-service`

## Sample Requests
- See `examples/` for request/response JSON.

## Endpoints
- `GET /ping` — Health check
- `GET /metrics` — Metrics summary
- `/{api/**}` — Proxy for HTTP/PowerShell execution

