namespace Copilot.Data;

// C# note: `required` forces callers to set the property when creating the object,
// so you can't forget it. `init` means "set once at creation, then read-only".

public enum Role { Customer, Sales, Admin, Technician, Manager }

public class Product
{
    public int Id { get; init; }
    public required string Sku { get; set; }           // e.g. "GS-FirePro-60"
    public required string Name { get; set; }
    public int FireRatingMinutes { get; set; }
    public int BurglaryGrade { get; set; }
    public decimal WeightKg { get; set; }
    public decimal PriceIdr { get; set; }
    public decimal CostIdr { get; set; }
    public decimal MinMarginPercent { get; set; } = 15;
    public List<InventoryItem> Inventory { get; set; } = [];
}

public class InventoryItem
{
    public int Id { get; init; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public required string Warehouse { get; set; }
    public int Quantity { get; set; }
    public int SafetyThreshold { get; set; } = 3;
}

public class Customer
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public string? Address { get; set; }
}

public class Invoice
{
    public int Id { get; init; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public decimal TotalIdr { get; set; }
    public string Status { get; set; } = "Draft";      // Draft -> PendingApproval -> Approved/Rejected
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}

public class ServiceTicket
{
    public int Id { get; init; }
    public required string TicketNumber { get; set; }
    public int? CustomerId { get; set; }
    public required string Issue { get; set; }
    public string? PartsUsed { get; set; }
    public string Status { get; set; } = "Open";
}

public class AuditLog
{
    public long Id { get; init; }
    public DateTime At { get; init; } = DateTime.UtcNow;
    public required string UserId { get; set; }
    public required string Action { get; set; }        // e.g. "tool:CheckStock", "guardrail:blocked"
    public string? Detail { get; set; }
}
