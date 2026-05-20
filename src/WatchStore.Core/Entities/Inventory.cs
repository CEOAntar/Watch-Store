namespace WatchStore.Core.Entities;

public class Inventory
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public int QuantityOnHand { get; set; }
    public int QuantityReserved { get; set; }
    public int LowStockThreshold { get; set; } = 2;
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    // Computed: never stored in DB
    public int QuantityAvailable => QuantityOnHand - QuantityReserved;
    public bool IsLowStock => QuantityAvailable <= LowStockThreshold;

    // Navigation
    public Product Product { get; set; } = null!;
}
