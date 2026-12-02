# AGENTS.md — instructions for AI coding agents

Project: Enterprise Operations & IT Support Copilot (C# / .NET 10). Read `PLAN.md` for scope and status, `docs/ARCHITECTURE.md` for design.

## The owner is learning C#
- Prefer clear, idiomatic code over clever code.
- When introducing a new C# concept (records, DI, async streams, LINQ, pattern matching, generics, middleware), add a short `// C# note:` comment and, if substantial, an entry in `docs/CSHARP-LEARNING.md`.
- Explain *why* in your reply, briefly. Don't over-engineer.

## Commands (run from repo root)
```
docker compose up -d db                       # Postgres+pgvector on localhost:5433
dotnet build
dotnet test
dotnet run --project src/Copilot.Api          # Development env auto-migrates + seeds
dotnet ef migrations add <Name> --project src/Copilot.Data --startup-project src/Copilot.Api
```
`dotnet-ef` is a local tool (`dotnet tool restore` if missing).

## Layout and dependency rules
`Api → Agents → Tools → Data/Rag`; `Agents → Guardrails, Observability`. Data must not reference anything else. No circular references. New cross-cutting behavior for the LLM goes in `IChatClient` middleware, not scattered through agents.

## Hard rules
1. **Never commit secrets.** API keys live in `dotnet user-secrets`; `appsettings.Development.json` and `.env` are gitignored. The dev DB password in `appsettings.json` is non-secret by design.
2. **LLM never writes free-form SQL.** Tools expose fixed, parameterized queries or read-only views.
3. **Authorization is enforced in code, not in the prompt.** Every tool checks the caller's role; guardrails run before the model sees sensitive content and RAG filters by sensitivity *before* retrieval.
4. **Writes need approval.** Anything that finalizes an invoice, changes stock, or logs a repair goes through the human-approval flow or an audited tool.
5. **All data is synthetic.** Fictional products, customers and manuals only. No real personal or company data.
6. **Every tool call and guardrail decision writes an `AuditLog` row.**
7. Host port **5433** is used for Postgres because 5432 is occupied by another local project. Don't stop other containers.

## Conventions
- Nullable reference types on; fix warnings, don't suppress them.
- `async`/`await` end to end; pass `CancellationToken` through endpoints and tools.
- One class per file for non-trivial types; tools are small classes with `[Description]` on the method and parameters (the model reads those).
- Tests: xUnit. Unit tests for guardrails/policies/calculators; evals (golden dataset) in `tests/Copilot.Evals`.
- Commits: small, imperative subject, explain *why* in the body.

## Before declaring a task done
`dotnet build` has 0 warnings/errors, `dotnet test` passes, and the phase's "Done when" criterion in `PLAN.md` is demonstrated. Update the status in `PLAN.md`.
