# C# learning map

Concepts in the order this project needs them. Each is tied to real code.

## Already used (Phase 1)
| Concept | See | One-liner |
|---|---|---|
| `required` / `init` properties | `Copilot.Data/Entities.cs` | Force or lock values at object creation |
| Records vs classes | (coming) DTOs | Records are immutable data carriers with value equality |
| Primary constructors | `CopilotDbContext.cs` | `class X(Dep d)` captures constructor params |
| Collection expressions `[...]` | `Entities.cs`, `DbSeeder.cs` | Concise list/array literals |
| Dependency injection | `Program.cs` | Register once, get it in constructors/endpoints |
| EF Core + LINQ | `CopilotDbContext.cs`, `DbSeeder.cs` | C# queries become SQL |
| `async`/`await` | `DbSeeder.cs` | Non-blocking I/O; always await tasks |
| Tuples & deconstruction | `DbSeeder.cs` | `foreach (var (sku, qty) in ...)` |
| Static classes | `DbSeeder` | Helpers with no state |

## By phase
- **1 Foundations:** minimal APIs, configuration (`appsettings`, user-secrets), JWT, authorization policies, `IAsyncEnumerable<T>` for streaming.
- **2 Consultant:** generics, interfaces, `Span`-free text chunking with LINQ, `HttpClient`, JSON (`System.Text.Json`), reflection-based tool schemas (`AIFunctionFactory`), `CancellationToken`.
- **3 Guardrails:** pattern matching (`switch` expressions), `Regex` (source-generated), middleware/decorator pattern (`DelegatingChatClient`).
- **4 Invoices:** state machines (enums + switch), `IDisposable`/`using`, OpenXML document manipulation, error handling with result types.
- **5 Auditor:** `BackgroundService`, Polly resilience, `Channel<T>`, parameterized SQL.
- **6 Evals:** xUnit theories, `OpenTelemetry` (`ActivitySource`, `Meter`), caching (`IMemoryCache`), benchmarking basics.

## Habits worth building
- Turn on nullable reference types and treat warnings as bugs.
- Prefer `async` all the way; avoid `.Result` / `.Wait()`.
- Small interfaces at boundaries (LLM, documents, 3PL) so tests can fake them.
- Read compiler errors top to bottom; the first one is usually the real one.

## Good references
- Microsoft Learn: "A tour of C#" and "ASP.NET Core minimal APIs"
- Microsoft Learn: "Microsoft.Extensions.AI libraries"
- EF Core docs: "Getting started", "Migrations"
