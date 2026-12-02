using Microsoft.EntityFrameworkCore;

namespace Copilot.Data;

// C# note: a "primary constructor" (the parentheses after the class name) captures
// `options` for the whole class. EF Core's DbContext is the unit-of-work + gateway to the DB;
// each DbSet<T> becomes a table, and LINQ queries on it become SQL.
public class CopilotDbContext(DbContextOptions<CopilotDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<InventoryItem> Inventory => Set<InventoryItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<ServiceTicket> ServiceTickets => Set<ServiceTicket>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasPostgresExtension("vector");              // pgvector, used from Phase 2
        b.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        b.Entity<ServiceTicket>().HasIndex(t => t.TicketNumber).IsUnique();
        b.Entity<Product>().Property(p => p.PriceIdr).HasPrecision(18, 2);
        b.Entity<Product>().Property(p => p.CostIdr).HasPrecision(18, 2);
        b.Entity<Invoice>().Property(i => i.TotalIdr).HasPrecision(18, 2);
    }
}
