# PLAN — Enterprise Operations & IT Support Copilot

Internal assistant for a safe-sales business: one chat interface, role-based access, four capabilities. Also a vehicle for learning C#/.NET.

**Decisions:** Anthropic Claude · hand-rolled agent loop first, then migrate to Microsoft Agent Framework · new repo (this one) · no M365 tenant yet (Graph is mocked behind an interface) · all data synthetic.

## The four capabilities
1. **Safe Consultant** — agentic RAG over spec catalogs (pgvector) + SQL stock check + logistics/rigging cost calculator.
2. **Invoice & Quotation Automation** — multi-step: check stock → check margin policy → draft Word doc → human Approve/Reject.
3. **Technician Copilot** — guardrailed RAG over service manuals; sensitive procedures only for technicians or valid ticket; logs repairs to tickets.
4. **Operational Auditor** — NL → fixed query catalog + 3PL status → audited report.

## The six standards and where they land
| Standard | Phase | Where in code |
|---|---|---|
| 1 Agent & orchestration | 2, 4, 6 | `Copilot.Agents` |
| 2 Internal data integration | 1, 2, 5 | `Copilot.Data`, `Copilot.Tools` |
| 3 RAG | 2, 3 | `Copilot.Rag` |
| 4 UI | 4 | `web/` (React) |
| 5 Eval, logging, guardrails | 3, 6 | `Copilot.Guardrails`, `Copilot.Observability`, `tests/Copilot.Evals` |
| 6 Cost & latency | 6 | `IChatClient` middleware (cache, routing, metering) |

## Phases and status
Legend: ✅ done · 🔄 in progress · ⬜ not started

### Phase 1 — Foundations 🔄
- ✅ Solution scaffold (7 src + 2 test projects), git repo
- ✅ Docker Compose: Postgres + pgvector on host port **5433**
- ✅ EF Core entities, `CopilotDbContext`, `InitialCreate` migration
- ✅ Synthetic seed (`DbSeeder`), verified in DB
- ⬜ JWT auth, 5 roles (Customer, Sales, Admin, Technician, Manager), policies, dev-only `/auth/token`
- ⬜ Streaming `/chat` (SSE) via `IChatClient` + Anthropic; key from user-secrets
- ⬜ Unit tests for role gating

### Phase 2 — Safe Consultant ⬜
Ingestion (chunk + metadata + embeddings) · hybrid retrieval (vector + full-text) · query rewriter · `CheckStock` SQL tool · `EstimateLogistics` calculator · hand-rolled tool-calling loop with step limit.
**Done when:** the second-floor fire-safe query returns 2–3 cited models, live stock and a rigging cost.

### Phase 3 — Guardrails + Technician Copilot ⬜
Policy engine (role/ticket gating, prompt-injection detection, PII redaction) · sensitivity-filtered retrieval (filter *before* retrieval) · `LogServiceVisit` tool · citations.
**Done when:** a non-technician asking for a drilling point is blocked and audit-logged; a technician gets a cited answer.

### Phase 4 — Invoice automation ⬜
ERP margin check · `IDocumentStore` (mock Graph + local files) · OpenXML quotation fill · invoice state machine · React Approve/Reject card.
**Done when:** chat request → draft .docx → approval → status change, with nothing finalized without approval.

### Phase 5 — Auditor ⬜
Parameterized query catalog (no free-form LLM SQL) · mocked 3PL REST client with Polly retries · report agent.

### Phase 6 — Evals, observability, optimization ⬜
OpenTelemetry → Langfuse · golden dataset (~50 cases incl. adversarial) run in CI · response cache + model routing + cost metering · migrate the hand-rolled loop to Agent Framework and compare.

## Risks
- Free-form LLM-written SQL → use a query catalog or a read-only DB role.
- Sensitive chunks leaking → filter by role at retrieval time, never after generation.
- API cost during development → cache aggressively, use the small model for routing/tests.

## Open items
- Embeddings provider (Claude has none): Voyage vs. local model — decide at start of Phase 2.
- Anthropic API key needed for `/chat` (set via user-secrets).
- Real M365 tenant is optional later; swap `IDocumentStore` implementation.
