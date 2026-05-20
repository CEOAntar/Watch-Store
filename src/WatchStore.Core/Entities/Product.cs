namespace WatchStore.Core.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;    // Internal code, e.g. PRD-0001
    public string SKU { get; set; } = string.Empty;            // Vendor SKU
    public string? Barcode { get; set; }                        // EAN/UPC barcode
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ModelNumber { get; set; }                    // Watch model number
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Inventory? Inventory { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<InventoryAdjustment> Adjustments { get; set; } = new List<InventoryAdjustment>();
}
