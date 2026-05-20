using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WatchStore.Core.Entities;
using WatchStore.Core.Enums;
using WatchStore.Infrastructure.Data;

namespace WatchStore.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await db.Database.MigrateAsync();

        // ══════════════════════════════════════════════════════════
        // 1. ROLES
        // ══════════════════════════════════════════════════════════
        string[] roles = ["Admin", "OperationsManager", "SalesStaff", "Cashier", "InventoryClerk"];
        foreach (var role in roles)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // ══════════════════════════════════════════════════════════
        // 2. USERS
        // ══════════════════════════════════════════════════════════
        await CreateUserAsync(userManager, "admin@watchstore.com",  "Store Admin",    "Admin@123456", "Admin");
        await CreateUserAsync(userManager, "ops@watchstore.com",    "Omar Khalil",    "Ops@1234567",  "OperationsManager");
        await CreateUserAsync(userManager, "sales@watchstore.com",  "Layla Hossam",   "Sales@123456", "SalesStaff");
        await CreateUserAsync(userManager, "cashier@watchstore.com","Khaled Nasser",  "Cash@1234567", "Cashier");

        // ══════════════════════════════════════════════════════════
        // 3. PRODUCTS — 12 real watches with codes & barcodes
        // ══════════════════════════════════════════════════════════
        if (!await db.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                new() { ProductCode = "PRD-0001", SKU = "ROL-SUB-001", Barcode = "7610000000101", Name = "Rolex Submariner Date",       Brand = "Rolex",           Category = "Luxury",  ModelNumber = "126610LN", CostPrice = 6000, SalePrice = 9500 },
                new() { ProductCode = "PRD-0002", SKU = "ROL-DAT-002", Barcode = "7610000000102", Name = "Rolex Datejust 41",           Brand = "Rolex",           Category = "Luxury",  ModelNumber = "126334",   CostPrice = 5500, SalePrice = 8900 },
                new() { ProductCode = "PRD-0003", SKU = "OMG-SPD-003", Barcode = "7610000000201", Name = "Omega Speedmaster Moonwatch", Brand = "Omega",           Category = "Luxury",  ModelNumber = "310.30",   CostPrice = 3000, SalePrice = 5200 },
                new() { ProductCode = "PRD-0004", SKU = "OMG-SEA-004", Barcode = "7610000000202", Name = "Omega Seamaster 300M",        Brand = "Omega",           Category = "Luxury",  ModelNumber = "210.30",   CostPrice = 2800, SalePrice = 4800 },
                new() { ProductCode = "PRD-0005", SKU = "TAG-CAR-005", Barcode = "7610000000301", Name = "TAG Heuer Carrera",           Brand = "TAG Heuer",       Category = "Sport",   ModelNumber = "CBS2210",  CostPrice = 1200, SalePrice = 2100 },
                new() { ProductCode = "PRD-0006", SKU = "TAG-AQR-006", Barcode = "7610000000302", Name = "TAG Heuer Aquaracer",         Brand = "TAG Heuer",       Category = "Sport",   ModelNumber = "WBP1110",  CostPrice = 900,  SalePrice = 1650 },
                new() { ProductCode = "PRD-0007", SKU = "CAS-GSH-007", Barcode = "4549526000107", Name = "Casio G-Shock GA-2100",       Brand = "Casio",           Category = "Sport",   ModelNumber = "GA-2100",  CostPrice = 80,   SalePrice = 150 },
                new() { ProductCode = "PRD-0008", SKU = "CAS-EDI-008", Barcode = "4549526000207", Name = "Casio Edifice EQB-1200",      Brand = "Casio",           Category = "Sport",   ModelNumber = "EQB-1200", CostPrice = 180,  SalePrice = 320 },
                new() { ProductCode = "PRD-0009", SKU = "SEI-SPX-009", Barcode = "4954628000109", Name = "Seiko Prospex SRPE99",        Brand = "Seiko",           Category = "Sport",   ModelNumber = "SRPE99",   CostPrice = 250,  SalePrice = 450 },
                new() { ProductCode = "PRD-0010", SKU = "SEI-PRS-010", Barcode = "4954628000209", Name = "Seiko Presage SRPB41",        Brand = "Seiko",           Category = "Classic", ModelNumber = "SRPB41",   CostPrice = 220,  SalePrice = 400 },
                new() { ProductCode = "PRD-0011", SKU = "AP-ROY-011",  Barcode = "7610000000601", Name = "Audemars Piguet Royal Oak",   Brand = "Audemars Piguet", Category = "Luxury",  ModelNumber = "15500ST",  CostPrice = 15000,SalePrice = 28000 },
                new() { ProductCode = "PRD-0012", SKU = "TIS-PRX-012", Barcode = "7611000000112", Name = "Tissot PRX Powermatic",       Brand = "Tissot",          Category = "Classic", ModelNumber = "T137.407", CostPrice = 350,  SalePrice = 650 },
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();

            // Inventory with realistic stock levels
            var rng = new Random(42);
            var inventories = products.Select(p => new Inventory
            {
                ProductId = p.ProductId,
                QuantityOnHand = p.Category == "Luxury" ? rng.Next(2, 5) : rng.Next(5, 15),
                QuantityReserved = 0,
                LowStockThreshold = p.Category == "Luxury" ? 1 : 3,
                LastUpdatedAt = DateTime.UtcNow
            });

            db.Inventories.AddRange(inventories);
            await db.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════════════
        // 4. CUSTOMERS — 10 realistic customers with codes
        // ══════════════════════════════════════════════════════════
        if (!await db.Customers.AnyAsync())
        {
            var customers = new List<Customer>
            {
                new() { CustomerCode = "CUST-0001", FullName = "Ahmed Al-Rashid",      Phone = "+971501234567", Email = "ahmed@email.com",    Address = "Dubai Marina, Tower 5, Apt 1204",  PreferredChannel = OrderChannel.Website,     IsVip = true,  Notes = "Prefers luxury models. Repeat buyer." },
                new() { CustomerCode = "CUST-0002", FullName = "Sara Mohammed",         Phone = "+971507654321", Email = "sara@email.com",     Address = "Abu Dhabi, Corniche St 12",        PreferredChannel = OrderChannel.SocialMedia, IsVip = true,  Notes = "Instagram follower. Bought 3 watches." },
                new() { CustomerCode = "CUST-0003", FullName = "Khalid Al-Mansoori",    Phone = "+971509988776", Email = "khalid.m@email.com", Address = "Sharjah, Al Nahda Area",           PreferredChannel = OrderChannel.InStore,     IsVip = false },
                new() { CustomerCode = "CUST-0004", FullName = "Fatima Youssef",        Phone = "+971504433221", Email = "fatima.y@email.com", Address = "Dubai, JBR Walk, Block 7",         PreferredChannel = OrderChannel.Website,     IsVip = false },
                new() { CustomerCode = "CUST-0005", FullName = "Mohammed Al-Ameri",     Phone = "+971502211443",                               Address = "Ajman, City Centre Area",          PreferredChannel = OrderChannel.SocialMedia, IsVip = false, Notes = "WhatsApp orders only." },
                new() { CustomerCode = "CUST-0006", FullName = "Layla Hassan",          Phone = "+971506677889", Email = "layla.h@email.com",  Address = "Dubai, Business Bay, Bay Square",  PreferredChannel = OrderChannel.Website,     IsVip = true,  Notes = "Corporate gifts buyer." },
                new() { CustomerCode = "CUST-0007", FullName = "Omar Ibrahim",          Phone = "+971508899001",                               Address = "Al Ain, Jimi Mall Area",           PreferredChannel = OrderChannel.InStore,     IsVip = false },
                new() { CustomerCode = "CUST-0008", FullName = "Noura Al-Hashimi",      Phone = "+971503344556", Email = "noura@email.com",    Address = "Dubai, Downtown, Blvd Point",      PreferredChannel = OrderChannel.SocialMedia, IsVip = false, Notes = "Prefers Omega brand." },
                new() { CustomerCode = "CUST-0009", FullName = "Youssef El-Sayed",      Phone = "+971505566778", Email = "youssef@email.com",  Address = "Fujairah, Hamad bin Abdullah St",  PreferredChannel = OrderChannel.Website,     IsVip = false },
                new() { CustomerCode = "CUST-0010", FullName = "Walk-in Customer",      Phone = "N/A",                                        Address = "—",                                PreferredChannel = OrderChannel.InStore,     IsVip = false, Notes = "Generic walk-in customer record." },
            };

            db.Customers.AddRange(customers);
            await db.SaveChangesAsync();
        }

        // ══════════════════════════════════════════════════════════
        // 5. DEMO ORDERS — 25 realistic orders across channels and statuses
        // ══════════════════════════════════════════════════════════
        if (!await db.Orders.AnyAsync())
        {
            var products  = await db.Products.ToListAsync();
            var customers = await db.Customers.ToListAsync();
            var rng       = new Random(123);
            var now       = DateTime.UtcNow;

            var demoOrders = new (int CustIdx, OrderChannel Chan, OrderStatus Status, int DaysAgo, string? Notes, (int ProdIdx, int Qty)[] Items)[]
            {
                // ── Today's orders ────────────────────────────────
                (0, OrderChannel.Website,     OrderStatus.Pending,    0, "Online order — awaiting confirmation",        [(0, 1)]),                    // Rolex Submariner
                (1, OrderChannel.SocialMedia, OrderStatus.Pending,    0, "DM on Instagram, confirmed via WhatsApp",     [(2, 1)]),                    // Omega Speedmaster
                (9, OrderChannel.InStore,     OrderStatus.Completed,  0, "Walk-in cash sale",                           [(6, 2)]),                    // 2x G-Shock
                (5, OrderChannel.Website,     OrderStatus.Confirmed,  0, "Corporate gift order — 3 watches",            [(11, 3)]),                   // 3x Tissot PRX
                (7, OrderChannel.SocialMedia, OrderStatus.Preparing,  0, "Gift wrapping requested",                     [(3, 1)]),                    // Omega Seamaster

                // ── Yesterday ─────────────────────────────────────
                (2, OrderChannel.InStore,     OrderStatus.Completed,  1, "Paid by card",                                [(4, 1)]),                    // TAG Carrera
                (3, OrderChannel.Website,     OrderStatus.Shipped,    1, "Shipped via Aramex — AWB: 12345678",          [(8, 1)]),                    // Seiko Prospex
                (4, OrderChannel.SocialMedia, OrderStatus.Ready,      1, "Customer will pick up today",                 [(7, 1)]),                    // Casio Edifice
                (0, OrderChannel.Website,     OrderStatus.Completed,  1, "Express delivery — same day",                 [(10, 1)]),                   // AP Royal Oak

                // ── 2 days ago ────────────────────────────────────
                (8, OrderChannel.Website,     OrderStatus.Completed,  2, null,                                          [(9, 1)]),                    // Seiko Presage
                (6, OrderChannel.InStore,     OrderStatus.Completed,  2, "Walk-in, paid cash",                          [(6, 1), (7, 1)]),            // G-Shock + Edifice
                (1, OrderChannel.SocialMedia, OrderStatus.Cancelled,  2, "Customer changed their mind",                 [(1, 1)]),                    // Rolex Datejust

                // ── 3 days ago ────────────────────────────────────
                (5, OrderChannel.Website,     OrderStatus.Completed,  3, "Repeat customer — VIP discount applied",      [(0, 1)]),                    // Rolex Submariner
                (3, OrderChannel.InStore,     OrderStatus.Completed,  3, null,                                          [(11, 2)]),                   // 2x Tissot

                // ── 5 days ago ────────────────────────────────────
                (0, OrderChannel.Website,     OrderStatus.Completed,  5, null,                                          [(2, 1)]),                    // Omega Speedmaster
                (7, OrderChannel.SocialMedia, OrderStatus.Completed,  5, "Delivered via courier",                       [(5, 1)]),                    // TAG Aquaracer

                // ── Last week ─────────────────────────────────────
                (2, OrderChannel.InStore,     OrderStatus.Completed,  7, "Paid by card — Visa",                         [(8, 1)]),                    // Seiko Prospex
                (8, OrderChannel.Website,     OrderStatus.Completed,  7, null,                                          [(4, 1)]),                    // TAG Carrera
                (4, OrderChannel.SocialMedia, OrderStatus.Completed,  8, "WhatsApp order",                              [(6, 3)]),                    // 3x G-Shock
                (6, OrderChannel.InStore,     OrderStatus.Completed,  9, null,                                          [(9, 2)]),                    // 2x Seiko Presage

                // ── 2 weeks ago ───────────────────────────────────
                (1, OrderChannel.Website,     OrderStatus.Completed,  12, null,                                         [(3, 1)]),                    // Omega Seamaster
                (5, OrderChannel.SocialMedia, OrderStatus.Completed,  14, "Birthday gift for husband",                  [(10, 1)]),                   // AP Royal Oak

                // ── Last month ────────────────────────────────────
                (3, OrderChannel.InStore,     OrderStatus.Completed,  20, null,                                         [(7, 1), (6, 1)]),            // Edifice + G-Shock
                (0, OrderChannel.Website,     OrderStatus.Completed,  25, "VIP — free shipping applied",                [(1, 1)]),                    // Rolex Datejust
                (8, OrderChannel.SocialMedia, OrderStatus.Cancelled,  28, "Item out of stock at the time",              [(10, 1)]),                   // AP Royal Oak
            };

            int orderNum = 1;
            foreach (var o in demoOrders)
            {
                var customer = customers[o.CustIdx];
                var createdAt = now.AddDays(-o.DaysAgo).AddHours(rng.Next(8, 20)).AddMinutes(rng.Next(0, 59));
                var orderNumber = $"ORD-{createdAt:yyyy}-{orderNum:D4}";

                var items = o.Items.Select(i => new OrderItem
                {
                    ProductId = products[i.ProdIdx].ProductId,
                    Quantity  = i.Qty,
                    UnitPrice = products[i.ProdIdx].SalePrice
                }).ToList();

                var totalAmount = items.Sum(i => i.Quantity * i.UnitPrice);

                var order = new Order
                {
                    OrderNumber     = orderNumber,
                    CustomerId      = customer.CustomerId,
                    Channel         = o.Chan,
                    Status          = o.Status,
                    TotalAmount     = totalAmount,
                    Notes           = o.Notes,
                    CreatedByUserId = "admin@watchstore.com",
                    CreatedAt       = createdAt,
                    UpdatedAt       = createdAt.AddHours(rng.Next(1, 4))
                };

                db.Orders.Add(order);
                await db.SaveChangesAsync();

                foreach (var item in items)
                {
                    item.OrderId = order.OrderId;
                    db.OrderItems.Add(item);
                }
                await db.SaveChangesAsync();

                // Status log for each order
                db.OrderStatusLogs.Add(new OrderStatusLog
                {
                    OrderId        = order.OrderId,
                    FromStatus     = OrderStatus.Pending,
                    ToStatus       = o.Status,
                    ChangedByUserId = "admin@watchstore.com",
                    Notes          = o.Status == OrderStatus.Pending ? "Order created" : $"Status set to {o.Status}",
                    ChangedAt      = createdAt
                });
                await db.SaveChangesAsync();

                // Adjust inventory for completed/shipped/ready orders (simulate stock movement)
                if (o.Status == OrderStatus.Completed)
                {
                    foreach (var item in items)
                    {
                        var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                        if (inv != null)
                        {
                            inv.QuantityOnHand = Math.Max(0, inv.QuantityOnHand - item.Quantity);
                            inv.LastUpdatedAt = createdAt;
                        }
                    }
                    await db.SaveChangesAsync();
                }
                else if (o.Status == OrderStatus.Pending || o.Status == OrderStatus.Confirmed || o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Ready || o.Status == OrderStatus.Shipped)
                {
                    foreach (var item in items)
                    {
                        var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                        if (inv != null)
                        {
                            inv.QuantityReserved += item.Quantity;
                            inv.LastUpdatedAt = createdAt;
                        }
                    }
                    await db.SaveChangesAsync();
                }

                orderNum++;
            }
        }
    }

    private static async Task CreateUserAsync(UserManager<AppUser> userManager, string email, string fullName, string password, string role)
    {
        if (await userManager.FindByEmailAsync(email) != null) return;
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true,
            IsActive = true
        };
        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, role);
    }
}
