# Candidate Take‑Home Assignment: Remote Request Execution Service

## Purpose
Design and implement a production-grade, extensible remote request execution service in C# (.NET 8+) that can accept client requests, route them to execution backends (HTTP and a session‑based EXO PowerShell command executor), apply resilience, and return structured, observable results. This is intentionally greenfield: you must define the architecture (pipelines, components, abstractions) yourself—do not assume any existing internal design.

## Core Problem Statement
Clients need to submit execution requests describing an operation. The service must validate, execute with appropriate resilience, and produce a normalized response envelope with traceability and metrics—without assuming any specific pre-existing framework beyond .NET fundamentals.

## High-Level Capabilities (You Must Implement)
1. Unified Proxy API Surface
   - Expose a catch‑all route for the standard HTTP verbs (GET, POST, PUT, PATCH, DELETE) at a pattern similar to: `/api/{**path}` and a lightweight health endpoint (e.g., `GET /ping`).
   - The catch‑all route must forward method, path tail, query parameters, selected headers, and (when appropriate) a JSON body.
2. Required Execution Modes (Both Must Be Implemented)
   - HTTP executor: forwards outbound HTTP requests with header filtering and query merging.
   - PowerShell executor: establishes a remote session, runs at least one mailbox- or directory-style listing command with optional paging/filtering, and disposes the session (connect → list/filter → disconnect). Prevent arbitrary command execution by using an allowlist or explicit mapping.
   - Session lifecycle: demonstrate creation, reuse (if you choose), and disposal with safeguards against stale sessions.
   - Isolation: describe how different tenants / auth contexts are isolated (per-request session, keyed cache, or explicit non-reuse decision) and justify trade‑offs.
3. Validation Layer
   - Reject malformed requests with structured error responses (distinct error codes/messages for invalid schema, unsupported executor type, policy misconfiguration, missing required fields, etc.).
4. Structured Response Envelope & Response Headers
   - Must include: requestId (forward existing or generate), correlationId (if provided), executorType, start/end timestamps (UTC), overall status, attempt summaries (count + per-attempt outcome classification), and executor result (HTTP: status + headers + truncated body; PowerShell: command + stdout/stderr/result objects).
   - Add response headers for traceability (e.g., request id, instance id, attempt count). Candidate chooses exact header names; MUST document rationale.
5. Observability
   - Structured logging (JSON or clearly parseable) including requestId and correlationId.
   - Basic metrics endpoint (e.g., GET /metrics) exposing totals: requests received, successful, failed (non-transient), retried, average latency, p95 latency (approximate computation acceptable—document method).
6. Configuration & Environment
   - Externalize configuration (e.g., retries defaults, max body size, logging verbosity) via environment variables or appsettings. Provide sane defaults.
7. Security & Safety
   - Input size limits (configurable).
   - Prevent logging of sensitive tokens (mask tokens or secrets heuristically).
   - PowerShell: command allowlist / denylist, session disposal guarantees, and strategy for handling authentication failure.
8. Containerization
   - Provide a Dockerfile (multi-stage) producing a small runtime image. Include instructions to build and run.
9. Testing
   - Unit tests for: validation logic, retry policy (success-after-failure path + permanent failure path), timeout handling, executor selection, and response envelope construction. 
   - At least one integration test for HTTP execution end-to-end (no external network dependency—use an in-memory or test server). 
   - Tests must be deterministic (avoid sleeps—fake or abstract timing where needed).
10. Resilience & Policies
   - Implement retry logic (candidate must justify backoff math, max attempts, jitter strategy, and transient classification criteria).
   - Implement per-attempt timeout (configurable) and show how it is enforced.
   - Provide clear transient vs non-transient taxonomy (e.g., network timeout, throttling, 5xx vs validation/auth failures).
   - Expose an extension seam for future policies (e.g., circuit breaker, rate limiting) even if not fully implemented.
   - Include minimal metrics or logging around retries (attempt count, final outcome).

11. Extensibility & Modularity
   - Design abstractions for: executor(s), resilience policies, timing/clock, logging/context, and request normalization.
   - Adding a future executor type should require little or no change to existing orchestrator logic (enforce via interface/registration pattern).

## Design Autonomy (Intentional Non-Prescription)
You must decide and justify: 
- Exact request/response JSON schema. 
- Names and layering of components (e.g., pipeline vs middleware vs explicit orchestrator). 
- Retry strategy (backoff function, jitter, retryable condition rules). 
- Metric aggregation approach (in-memory counters vs rolling windows). 
- Logging framework vs minimalist implementation.
- Error classification taxonomy.

## Explicit Constraints & Expectations
- Language: C# (.NET 8+). 
- No external database or distributed cache (in-memory only). 
- No dependence on cloud resources (keep it local). 
- Avoid over-reliance on heavyweight frameworks; justify any non-trivial package.
- Solution must build and run with a single command sequence (documented). 
- Acceptable to use AI assistants (e.g., GitHub Copilot) but you must disclose usage choices and any generated sections (see Deliverables).

## Deliverables
1. Source code repository (retain incremental commits if possible). 
2. README.md (≤ 800 words) covering:
   - Overview & architecture diagram (ASCII or small image). 
   - Design decisions & trade-offs (why chosen vs alternatives). 
   - Resilience strategy details (retry classification, backoff formula). 
   - Security considerations & limitations. 
   - Testing approach & notable gaps. 
   - How to run locally (dotnet + Docker) and sample requests.
3. AI_USAGE.md documenting where and how AI assisted (if at all). 
4. TESTING.md (optional if README section is concise) detailing scenarios and coverage rationale. 
5. Dockerfile. 
6. Example request & response JSON files in an examples/ folder.
7. TEST MATRIX (in TESTING.md or README) mapping: Scenario | Executor | Expected Outcome | Transient? | Retries Used | Assertions.

## Stretch Ideas (Optional, Pick ≤2)
- Circuit breaker or bulkhead isolation.
- Rate limiting or token bucket.
- Adaptive retry (inspect response to alter backoff).
- Pluggable policy chain (decorator wrapping executors / handler pipeline).

## Submission
Provide a public or private repo link (with access granted) or an archive. Include a short “If I had more time…” section at end of README.

## What NOT To Do
- Do not embed secrets or tokens. 
- Do not rely on external network endpoints for tests (mock/in-process server only). 
- Do not skip resilience justification—unexplained magic numbers will be treated as a gap. 
- Do not produce flaky tests (timing-dependent without abstraction).
