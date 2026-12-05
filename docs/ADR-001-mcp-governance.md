# ADR-001: MCP transport and compliance governance

- **Status:** Accepted
- **Decision date:** 2026-12-04

## Context

AI agents need a narrow, auditable interface to a legacy corporate tax/compliance engine. Tax calculations and ledger mutations are high-impact operations, and sensitive taxpayer identifiers must not leak into operational logs.

## Decisions

### Stateless Streamable HTTP

The server uses the MCP Streamable HTTP transport in stateless mode. Requests do not depend on server-side conversation/session state, which simplifies horizontal scaling and keeps the reference server's behavior deterministic. Authentication, authorization, TLS termination, and rate limiting remain responsibilities of the deployment boundary.

### Deterministic rule delegation

Deduction validation is executed in C# using decimal arithmetic and explicit, supported rule codes. The AI supplies inputs and receives the calculation result; it is not asked to estimate statutory math. The mock `grossRevenue` base is illustrative only: production IRC 163(j) calculations require the legally correct adjusted taxable income and other applicable statutory inputs.

### Human-in-the-loop mutations

The remediation tool creates a `PENDING_HUMAN_REVIEW` draft and does not call a ledger or submit a filing. Approval, authorization, and any eventual mutation must occur through a separately governed workflow with suitable human controls.

### Filter-level SOC audit logging

Call-tool requests pass through a centralized request filter that records a structured `[SOC-AUDIT]` event with correlation ID, caller context, tool name, error status, and elapsed time. EIN/TIN-shaped values are redacted from serialized arguments before those arguments are logged. Production deployments should populate caller context from authenticated identity middleware and forward audit events to access-controlled, tamper-evident storage with a documented retention policy.

## Consequences

- Stateless requests are easier to scale but do not preserve per-session context.
- The sample calculations and anomaly records are synthetic and are not tax, legal, or accounting advice.
- A production integration must independently verify legal rules, identity controls, data retention, and audit-log delivery.
