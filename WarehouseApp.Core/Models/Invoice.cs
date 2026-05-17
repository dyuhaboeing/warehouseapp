namespace WarehouseApp.Core.Models;

public enum InvoiceType
{
    Incoming,
    Outgoing
}

public class Invoice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WarehouseId { get; set; }
    public InvoiceType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsConfirmed { get; set; } = false;
    public List<InvoiceItem> Items { get; set; } = new();
}

public class InvoiceItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
