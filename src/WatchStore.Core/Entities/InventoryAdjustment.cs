using WatchStore.Core.Enums;

namespace WatchStore.Core.Entities;

public class InventoryAdjustment
{
    public int AdjustmentId { get; set; }
    public int ProductId { get; set; }
    public AdjustmentType AdjustmentType { get; set; }
    public int QuantityDelta { get; set; }   // Positive = added, Negative = removed
    public string AdjustedByUserId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateTime AdjustedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Product Product { get; set; } = null!;
}
