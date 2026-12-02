using Copilot.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// C# note: builder.Services is the dependency-injection (DI) container. We register things
// here once, and ASP.NET hands them to any constructor/endpoint that asks for them.
builder.Services.AddDbContext<CopilotDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Copilot"),
        npgsql => npgsql.UseVector()));   // enables pgvector types for Phase 2

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();   // a scope gives us a short-lived DbContext
    await DbSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<CopilotDbContext>());
}

app.MapGet("/", () => "Copilot API is running");

app.Run();
