# Architecture

## Shape
A modular monolith: one deployable API, separated into projects with one-way dependencies.

```
web/ (React)  ──SSE/HTTP──►  Copilot.Api
                                │  auth (JWT + policies), endpoints, DI wiring
                                ▼
                         Copilot.Agents  ── router → domain agents → tool-calling loop
                          │      │      │
                          ▼      ▼      ▼
              Copilot.Guardrails  Copilot.Tools  Copilot.Observability
              (in/out policy)     (SQL, logistics,   (traces, audit, cost)
                                   ERP, docs, 3PL)
                                      │
                                      ▼
                            Copilot.Rag ─► Copilot.Data ─► PostgreSQL + pgvector
```

## Request flow (target)
1. User sends a message with a JWT (role claim).
2. **Input guardrail**: injection check, role/ticket gating for sensitive topics. Blocked requests are audit-logged and never reach the model.
3. **Router** classifies intent → picks a domain agent with a role-filtered tool allowlist.
4. **Agent loop** (hand-rolled first): model proposes tool calls → we execute them (each re-checks role, each audited) → results go back → repeat up to a step limit.
5. **RAG tools** query pgvector + full-text, filtered by sensitivity for the caller's role *before* retrieval; answers cite chunks.
6. **Write actions** (invoice finalize, stock changes) pause for human approval in the UI.
7. **Output guardrail**: PII/sensitive-content redaction.
8. Response streams back over SSE; trace + token/cost metrics go to OpenTelemetry → Langfuse.

## Key design decisions
- **`IChatClient` as the seam** (Microsoft.Extensions.AI): provider swap, plus caching, routing, logging and metering as middleware.
- **No free-form SQL from the model.** Fixed parameterized queries or read-only views.
- **Authorization in code**, not prompts.
- **Mockable externals** behind interfaces (`IDocumentStore` for Graph/OneDrive, 3PL client) so everything runs offline.
- **Embeddings behind `IEmbeddingGenerator`**; provider chosen in Phase 2.

## Data model (Phase 1)
`Products` (spec, weight, price, cost, min margin) · `Inventory` (per warehouse, safety threshold) · `Customers` · `Invoices` (status workflow) · `ServiceTickets` · `AuditLogs`. Vector chunk table arrives in Phase 2.

## Roles
Customer · Sales · Admin · Technician · Manager. Capability by role is defined by policies in `Copilot.Api` and enforced again inside tools.
