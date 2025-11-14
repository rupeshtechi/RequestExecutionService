# Request Execution Service - Architecture

## Overview
Proxy service for executing HTTP and PowerShell requests with built-in resilience, observability, and security. Built on **ASP.NET Core 8.0** following Clean Architecture and SOLID principles.

**Core Value:** Unified execution layer that abstracts complexity of remote operations while providing production-grade reliability.

---

## Architecture

### Layered Design
```
API Layer (Controllers)
 ↓
Service Layer (Orchestration)
 ↓
Domain Layer (Executors + Resilience)
 ↓
Infrastructure Layer (Logging + Metrics)
```

### Key Components

**Controllers** (`Controllers/`)
- `ProxyController`: Unified API endpoint (`/api/{**path}`) with catch-all routing
- `HealthController`: Health checks (`/ping`)
- `MetricsController`: Observability endpoint (`/metrics`)

**Services** (`Services/`)
- `RequestOrchestrator`: Coordinates execution pipeline - validation → retry → execution → logging

**Executors** (`Executors/`)
- `IExecutor`: Abstraction for execution strategies
- `HttpExecutor`: HTTP/HTTPS calls with connection pooling
- `PowerShellExecutor`: Secure script execution with command allowlist
- `ExecutorFactory`: Creates executors based on request type

**Resilience** (`Resilience/`)
- `RetryPolicy`: Exponential backoff with jitter, 3 attempts, 30s timeout
- Algorithm: `delay = baseDelay × 2^attempt + random(0, baseDelay)`

**Validation** (`Validators/`)
- `ExecutionRequestValidator`: FluentValidation rules with custom error codes

**Observability** (`Logging/` + `Metrics/`)
- `StructuredLogger`: JSON logging with correlation IDs
- `MetricsAggregator`: Thread-safe counters (requests, success/failure rates, response times)
- `SecretMasker`: Prevents credential leakage in logs

---

## Design Patterns

**Dependency Injection** - All components use constructor injection
- Singleton: Metrics, Logger, Factory
- Scoped: Orchestrator, Retry Policy, Validators

**Factory Pattern** - `ExecutorFactory` creates appropriate executor based on type

**Strategy Pattern** - `IResiliencePolicy` enables swappable retry strategies

**Orchestrator Pattern** - `RequestOrchestrator` coordinates workflow without tight coupling

**Adapter Pattern** - `StructuredLogger` wraps `ILogger<T>` with domain-specific interface

**Specification Pattern** - FluentValidation encapsulates business rules


## Technology Stack

**Framework:** .NET 8.0 (LTS), ASP.NET Core Web API 
**Validation:** FluentValidation 12.1.0 
**Testing:** xUnit 2.6.6 + Microsoft.AspNetCore.Mvc.Testing 
**Documentation:** Swagger/OpenAPI 
**Deployment:** Docker (multi-stage build)

---

## Security

- **Input Validation:** 256KB body limit, FluentValidation rules
- **Secret Masking:** Automatic masking of sensitive headers (Authorization, API-Key, Token)
- **Command Allowlist:** PowerShell executor only allows whitelisted commands
- **SSL/TLS:** TLS 1.2/1.3 with certificate validation
- **Isolation:** Unique RequestId per request, Correlation IDs for distributed tracing



## Extensibility

**Add New Executor:**
1. Implement `IExecutor`
2. Add enum value to `ExecutorType`
3. Update `ExecutorFactory` switch expression


## Key Architectural Decisions

**Why Clean Architecture?** 
Separation of concerns enables independent testing and evolution of each layer.

**Why Factory Pattern?** 
Centralized executor creation supports Open/Closed Principle - add executors without modifying consumers.

**Why Orchestrator?** 
Single coordination point simplifies complex workflows and reduces coupling between components.

**Why Interface-Based Design?** 
Enables dependency injection, testability, and flexibility to swap implementations.

**Why Exponential Backoff?** 
Proven strategy for distributed systems - reduces load during outages while maximizing success probability.

---

## Deployment

```bash
# Build
dotnet build

# Test
dotnet test

# Run
dotnet run

# Docker
docker build -t request-execution-service .
docker run -p 8080:8080 request-execution-service
```