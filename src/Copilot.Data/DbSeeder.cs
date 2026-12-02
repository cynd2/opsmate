using Microsoft.EntityFrameworkCore;

namespace Copilot.Data;

/// <summary>Synthetic, fictional data only. Safe to run repeatedly (it skips if data exists).</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(CopilotDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.Products.AnyAsync()) return;

        // C# note: collection expressions `[ ... ]` and object initializers `new() { ... }`
        // let you build data declaratively.
        var products = new List<Product>
        {
            new() { Sku = "GS-FirePro-60", Name = "GS FirePro 60", FireRatingMinutes = 60, BurglaryGrade = 1,
                    WeightKg = 250, PriceIdr = 13_500_000, CostIdr = 10_200_000 },
            new() { Sku = "GS-FirePro-120", Name = "GS FirePro 120", FireRatingMinutes = 120, BurglaryGrade = 1,
                    WeightKg = 320, PriceIdr = 18_900_000, CostIdr = 14_000_000 },
            new() { Sku = "GS-DocGuard-30", Name = "GS DocGuard 30", FireRatingMinutes = 30, BurglaryGrade = 0,
                    WeightKg = 85, PriceIdr = 6_200_000, CostIdr = 4_500_000 },
            new() { Sku = "GS-VaultX-3", Name = "GS VaultX Grade 3", FireRatingMinutes = 60, BurglaryGrade = 3,
                    WeightKg = 650, PriceIdr = 42_000_000, CostIdr = 31_000_000 },
            new() { Sku = "GS-Type-X", Name = "GS Type X", FireRatingMinutes = 90, BurglaryGrade = 2,
                    WeightKg = 410, PriceIdr = 24_500_000, CostIdr = 18_000_000 },
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        var stock = new (string Sku, string Warehouse, int Qty, int Threshold)[]
        {
            ("GS-FirePro-60", "Jakarta", 8, 3), ("GS-FirePro-60", "Surabaya", 2, 3),
            ("GS-FirePro-120", "Jakarta", 4, 3), ("GS-DocGuard-30", "Jakarta", 15, 5),
            ("GS-VaultX-3", "Jakarta", 1, 2), ("GS-Type-X", "Surabaya", 5, 3),
        };
        foreach (var (sku, wh, qty, thr) in stock)
        {
            var p = products.First(x => x.Sku == sku);
            db.Inventory.Add(new InventoryItem { ProductId = p.Id, Warehouse = wh, Quantity = qty, SafetyThreshold = thr });
        }

        db.Customers.AddRange(
            new Customer { Name = "PT Maju Jaya", Address = "Jl. Contoh No. 1, Jakarta" },
            new Customer { Name = "CV Sentosa Abadi", Address = "Jl. Fiktif No. 7, Surabaya" });

        db.ServiceTickets.Add(new ServiceTicket
        {
            TicketNumber = "SVC-2026-0001", Issue = "Keypad shows E-03 after battery change", Status = "Open"
        });

        await db.SaveChangesAsync();
    }
}
