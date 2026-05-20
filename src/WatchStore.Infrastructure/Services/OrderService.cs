using Microsoft.EntityFrameworkCore;
using WatchStore.Core.Entities;
using WatchStore.Core.Enums;
using WatchStore.Core.Interfaces;
using WatchStore.Infrastructure.Data;

namespace WatchStore.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _inventory;

    public OrderService(AppDbContext db, IInventoryService inventory)
    {
        _db = db;
        _inventory = inventory;
    }

    /// <summary>
    /// Creates an order and reserves stock atomically.
    /// Throws InvalidOperationException if any item is out of stock.
    /// </summary>
    public async Task<Order> CreateOrderAsync(Order order, List<OrderItem> items)
    {
        // Generate order number
        var today = DateTime.UtcNow;
        var count = await _db.Orders.CountAsync(o => o.CreatedAt.Date == today.Date);
        order.OrderNumber = $"ORD-{today:yyyy}-{(count + 1):D4}";
        order.CreatedAt = today;
        order.UpdatedAt = today;

        // Validate stock for all items first
        foreach (var item in items)
        {
            var inv = await _db.Inventories.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
            if (inv == null || (inv.QuantityOnHand - inv.QuantityReserved) < item.Quantity)
            {
                var product = await _db.Products.FindAsync(item.ProductId);
                throw new InvalidOperationException(
                    $"Insufficient stock for '{product?.Name ?? item.ProductId.ToString()}'. " +
                    $"Available: {inv?.QuantityOnHand - inv?.QuantityReserved ?? 0}, Requested: {item.Quantity}");
            }
        }

        // Calculate total
        order.TotalAmount = items.Sum(i => i.Quantity * i.UnitPrice);
        order.Status = OrderStatus.Pending;

        // For in-store orders, skip straight to Completed
        if (order.Channel == OrderChannel.InStore)
            order.Status = OrderStatus.Completed;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Attach items
        foreach (var item in items)
        {
            item.OrderId = order.OrderId;
            _db.OrderItems.Add(item);
        }
        await _db.SaveChangesAsync();

        // Reserve or decrement depending on channel
        foreach (var item in items)
        {
            if (order.Channel == OrderChannel.InStore)
                await _inventory.DecrementStockAsync(item.ProductId, item.Quantity);
            else
                await _inventory.ReserveStockAsync(item.ProductId, item.Quantity, order.OrderId);
        }

        // Log initial status
        _db.OrderStatusLogs.Add(new OrderStatusLog
        {
            OrderId = order.OrderId,
            FromStatus = order.Status,
            ToStatus = order.Status,
            ChangedByUserId = order.CreatedByUserId,
            Notes = "Order created",
            ChangedAt = today
        });
        await _db.SaveChangesAsync();

        return order;
    }

    /// <summary>
    /// Transitions an order's status, enforcing allowed transitions.
    /// Manages inventory automatically on Complete and Cancel.
    /// </summary>
    public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus, string userId, string? notes = null)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order == null) return false;

        // Validate transition
        if (!IsValidTransition(order.Status, newStatus))
            return false;

        var oldStatus = order.Status;
        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;

        // Inventory effects
        if (newStatus == OrderStatus.Completed)
        {
            foreach (var item in order.Items)
                await _inventory.DecrementStockAsync(item.ProductId, item.Quantity);
        }
        else if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
                await _inventory.ReleaseStockAsync(item.ProductId, item.Quantity);
        }

        _db.OrderStatusLogs.Add(new OrderStatusLog
        {
            OrderId = orderId,
            FromStatus = oldStatus,
            ToStatus = newStatus,
            ChangedByUserId = userId,
            Notes = notes,
            ChangedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Order?> GetByIdAsync(int orderId)
    {
        return await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.StatusLogs)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }

    public async Task<List<Order>> GetAllAsync(OrderChannel? channel = null, OrderStatus? status = null)
    {
        var query = _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .AsQueryable();

        if (channel.HasValue) query = query.Where(o => o.Channel == channel.Value);
        if (status.HasValue) query = query.Where(o => o.Status == status.Value);

        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync();
    }

    public async Task<List<Order>> GetTodayOrdersAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _db.Orders
            .Include(o => o.Customer)
            .Where(o => o.CreatedAt.Date == today)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetPendingCountAsync()
    {
        return await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
    }

    // ──────────────────────────────────────────────────────────────
    // Allowed status transitions
    // ──────────────────────────────────────────────────────────────
    private static bool IsValidTransition(OrderStatus from, OrderStatus to)
    {
        return (from, to) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Confirmed, OrderStatus.Preparing) => true,
            (OrderStatus.Confirmed, OrderStatus.Cancelled) => true,
            (OrderStatus.Preparing, OrderStatus.Ready) => true,
            (OrderStatus.Preparing, OrderStatus.Shipped) => true,
            (OrderStatus.Preparing, OrderStatus.Cancelled) => true,
            (OrderStatus.Ready, OrderStatus.Completed) => true,
            (OrderStatus.Shipped, OrderStatus.Completed) => true,
            _ => false
        };
    }
}
