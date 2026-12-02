# Enterprise Operations & IT Support Copilot

A C#/.NET 10 internal assistant for a (fictional) safe-sales business. One chat interface, role-based access, four capabilities:

1. Safe consultant (RAG + SQL stock + logistics cost)
2. Quotation/invoice automation with human approval
3. Technician copilot with guardrails
4. Daily operations auditor

Built to explore: agents & orchestration, internal data integration, RAG, UI, evaluation/logging/guardrails, cost & latency.

## Quick start
```
docker compose up -d db
dotnet run --project src/Copilot.Api
```
Full steps: [docs/SETUP.md](docs/SETUP.md).

## Read next
| File | What it is |
|---|---|
| [PLAN.md](PLAN.md) | Roadmap, phases, live status |
| [AGENTS.md](AGENTS.md) | Rules for AI coding agents (and a good checklist for you) |
| [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | How the pieces fit |
| [docs/SETUP.md](docs/SETUP.md) | Install, run, troubleshoot |
| [docs/CSHARP-LEARNING.md](docs/CSHARP-LEARNING.md) | C# concepts by phase |

## Status
Phase 1 (foundations) in progress: scaffold, database and seed data done; auth and `/chat` next. See PLAN.md.
