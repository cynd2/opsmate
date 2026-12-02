# Setup

## Prerequisites
- .NET SDK 10 (`dotnet --list-sdks`)
- Docker Desktop (must be **running**, wait for "Engine running")
- Node 20+ (for the React UI, from Phase 4)
- Git

## First run
```
cd D:\Work\copilot
dotnet tool restore
docker compose up -d db
dotnet build
dotnet run --project src/Copilot.Api
```
In Development the API applies migrations and seeds synthetic data on startup. Check: `http://localhost:5000` (see console for the exact port) returns "Copilot API is running".

## Database
- Host `localhost`, port **5433**, db `copilot`, user `copilot`, password `copilot_dev` (dev only).
- Port 5433, not 5432, because another local project's Postgres owns 5432.
- Query it:
  ```
  docker compose exec db psql -U copilot -d copilot
  ```
  (In PowerShell, pipe SQL via stdin or a here-string to avoid quote mangling.)
- Reset everything: `docker compose down -v` then start again (destroys data).

## Secrets (needed for `/chat`)
```
cd src\Copilot.Api
dotnet user-secrets init
dotnet user-secrets set "Anthropic:ApiKey" "<your key>"
```
Never put keys in `appsettings.json`.

## Migrations
```
dotnet ef migrations add <Name> --project src/Copilot.Data --startup-project src/Copilot.Api
dotnet ef database update      --project src/Copilot.Data --startup-project src/Copilot.Api
```

## Troubleshooting
| Symptom | Fix |
|---|---|
| `open //./pipe/dockerDesktopLinuxEngine` error | Start Docker Desktop and wait for the engine |
| `port is already allocated` | Something else uses the port; this repo uses 5433 for Postgres |
| `dotnet ef` not found | `dotnet tool restore` |
| API can't connect to DB | `docker compose ps` — db must be `healthy` |
