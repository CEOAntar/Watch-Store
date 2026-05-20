# Watch Store — Centralized Order Management System (OMS)
### Business Analysis & Product Design Document
> **Stack**: .NET 8 (ASP.NET Core Web API + Blazor Server or MVC) · SQL Server · MVP Mindset

---

## 1. Problem Analysis — Current Workflow

### The Core Pain Point
A watch store receiving orders from three disconnected channels — **website**, **social media DMs/comments**, and **in-store POS** — operates with no single source of truth. Each channel manages its own "inventory view," leading to a cascade of operational failures.

### Channel-by-Channel Breakdown

| Channel | How Orders Come In | Current Risk |
|---|---|---|
| **Website** | E-commerce platform (e.g., Shopify, WooCommerce) | Separate stock pool; no link to physical stock |
| **Social Media** | Manual DMs, WhatsApp, Instagram comments | No formal record; relies on staff memory |
| **In-Store POS** | Cashier terminal (local or cloud POS) | No visibility into online pending orders |

### Identified Problems

1. **Overselling** — A watch confirmed on Instagram is also sold in-store because no one updated stock.
2. **No unified order record** — Social media orders live in chat apps, not in any system.
3. **Manual stock reconciliation** — Staff count inventory by hand to resolve discrepancies.
4. **Order status chaos** — Customers ask "where is my order?" with no reliable answer available.
5. **Blind reporting** — No combined sales view across channels; business decisions are made on gut feeling.
6. **No accountability** — It is impossible to trace who processed which order or made a stock adjustment.

---

## 2. Proposed Future Workflow

### High-Level Flow

```
Customer Places Order
        │
        ├── Website ──────────────────────────────────────────┐
        ├── Social Media (manual staff entry) ────────────────┤
        └── In-Store POS ─────────────────────────────────────┤
                                                              ▼
                                              ┌──────────────────────────┐
                                              │   Centralized OMS Core   │
                                              │  (Single Order Queue)    │
                                              └──────────┬───────────────┘
                                                         │
                          ┌──────────────────────────────┼──────────────────────────┐
                          ▼                              ▼                          ▼
               Inventory Reserved             Staff Notified             Order Record Created
                          │
                          ▼
               Order Processed (Confirmed → Preparing → Shipped/Ready → Completed)
                          │
                          ▼
               Stock Decremented Permanently + Report Updated
```

### New Workflow — Step by Step

**Website Orders**
1. Customer places order → API webhook fires → OMS receives order.
2. OMS checks live stock → Reserves quantity → Creates order record.
3. Staff reviews order dashboard → Confirms and prepares the item.
4. Status updated to Shipped/Ready → Customer notified.

**Social Media Orders**
1. Staff receives DM/comment → Opens OMS → Creates a new manual order.
2. Fills in: customer name, contact, item, quantity, channel = "Social Media."
3. OMS checks stock in real time → Reserves the item.
4. Order moves through the same pipeline as all other orders.

**In-Store POS Orders**
1. Cashier selects item in POS (integrated or manual entry in OMS).
2. OMS deducts stock immediately at point of sale.
3. Sale recorded with channel = "In-Store."
4. Receipt generated; no further fulfillment steps needed.

---

## 3. Core System Modules

### Module 1 — Order Management
- Unified order inbox across all channels
- Create / edit / cancel orders
- Order timeline and status tracking
- Channel tagging (Website / Social Media / In-Store)
- Customer linkage and contact history

### Module 2 — Inventory Management
- Real-time stock levels per SKU
- Stock reservation on order creation
- Stock release on order cancellation
- Manual stock adjustments with reason codes (Restock / Damage / Return / Correction)
- Low-stock alerts and threshold configuration

### Module 3 — Customer Management
- Unified customer profile (aggregated across channels)
- Order history per customer
- Basic notes field (VIP tag, preferred contact method)

### Module 4 — Reporting & Analytics
- Sales by channel (daily / weekly / monthly)
- Top-selling products
- Inventory turnover report
- Order fulfillment time tracking
- Export to CSV/Excel

### Module 5 — User & Access Management
- Role-based access control (RBAC)
- Action audit log (who did what and when)

### Module 6 — Notification Center *(lightweight MVP)*
- In-app alerts for: low stock, new order, overdue orders
- Optional email notification hooks

---

## 4. Key User Roles and Permissions

| Role | Description | Key Permissions |
|---|---|---|
| **Admin / Owner** | Full system access | All modules, reports, user management, stock adjustments |
| **Operations Manager** | Day-to-day oversight | All orders, inventory, reports; cannot manage users |
| **Sales Staff (Online)** | Handles website + social orders | Create/view/update orders; view stock (read-only) |
| **Cashier (In-Store)** | Handles walk-in sales | Create in-store orders; view own sales; no reports |
| **Inventory Clerk** | Manages stock | Stock adjustments, receiving, low-stock management; cannot see financials |

### Permission Matrix (simplified)

| Action | Admin | Ops Manager | Sales Staff | Cashier | Inventory Clerk |
|---|:---:|:---:|:---:|:---:|:---:|
| View all orders | ✅ | ✅ | ✅ | ❌ | ❌ |
| Create/edit order | ✅ | ✅ | ✅ | ✅ (in-store only) | ❌ |
| Cancel order | ✅ | ✅ | ❌ | ❌ | ❌ |
| View stock levels | ✅ | ✅ | ✅ | ✅ | ✅ |
| Adjust stock | ✅ | ✅ | ❌ | ❌ | ✅ |
| View reports | ✅ | ✅ | ❌ | ❌ | ❌ |
| Manage users | ✅ | ❌ | ❌ | ❌ | ❌ |

---

## 5. Main Database Entities and Relationships

### Core Entities

```
┌─────────────┐       ┌─────────────────┐       ┌─────────────┐
│  Customer   │──────<│     Order       │>──────│  OrderItem  │
└─────────────┘       └────────┬────────┘       └──────┬──────┘
                               │                        │
                       ┌───────▼────────┐       ┌───────▼──────┐
                       │ OrderStatusLog │       │   Product    │
                       └────────────────┘       └──────┬───────┘
                                                        │
                                               ┌────────▼───────┐
                                               │  Inventory     │
                                               └────────────────┘

┌─────────────┐       ┌──────────────────────┐
│    User     │──────<│     AuditLog         │
└─────────────┘       └──────────────────────┘
```

### Entity Definitions

#### `Customer`
| Field | Type | Notes |
|---|---|---|
| CustomerId | int PK | Auto-increment |
| FullName | nvarchar(150) | |
| Phone | nvarchar(20) | Primary contact |
| Email | nvarchar(150) | Optional |
| Channel | enum | Website / SocialMedia / InStore |
| Notes | nvarchar(500) | VIP flag, preferences |
| CreatedAt | datetime | |

#### `Product`
| Field | Type | Notes |
|---|---|---|
| ProductId | int PK | |
| SKU | nvarchar(50) | Unique |
| Name | nvarchar(200) | |
| Brand | nvarchar(100) | |
| Category | nvarchar(100) | e.g., Luxury, Sport, Casual |
| CostPrice | decimal(18,2) | |
| SalePrice | decimal(18,2) | |
| IsActive | bit | Soft delete |

#### `Inventory`
| Field | Type | Notes |
|---|---|---|
| InventoryId | int PK | |
| ProductId | int FK | One-to-one with Product |
| QuantityOnHand | int | Physical stock |
| QuantityReserved | int | Held by pending orders |
| QuantityAvailable | int | **Computed**: OnHand − Reserved |
| LowStockThreshold | int | Alert trigger level |
| LastUpdatedAt | datetime | |

#### `Order`
| Field | Type | Notes |
|---|---|---|
| OrderId | int PK | |
| OrderNumber | nvarchar(20) | Human-readable, e.g., ORD-2026-0001 |
| CustomerId | int FK | |
| Channel | enum | Website / SocialMedia / InStore |
| Status | enum | See Section 6 |
| TotalAmount | decimal(18,2) | |
| Notes | nvarchar(500) | Staff notes |
| CreatedByUserId | int FK | Which staff member created it |
| CreatedAt | datetime | |
| UpdatedAt | datetime | |

#### `OrderItem`
| Field | Type | Notes |
|---|---|---|
| OrderItemId | int PK | |
| OrderId | int FK | |
| ProductId | int FK | |
| Quantity | int | |
| UnitPrice | decimal(18,2) | Price at time of order |
| Subtotal | decimal(18,2) | Computed |

#### `OrderStatusLog`
| Field | Type | Notes |
|---|---|---|
| LogId | int PK | |
| OrderId | int FK | |
| FromStatus | enum | |
| ToStatus | enum | |
| ChangedByUserId | int FK | |
| Notes | nvarchar(300) | |
| ChangedAt | datetime | |

#### `InventoryAdjustment`
| Field | Type | Notes |
|---|---|---|
| AdjustmentId | int PK | |
| ProductId | int FK | |
| AdjustmentType | enum | Restock / Damage / Return / Correction / Sale |
| QuantityDelta | int | Positive = added, Negative = removed |
| AdjustedByUserId | int FK | |
| Reason | nvarchar(300) | |
| AdjustedAt | datetime | |

---

## 6. Order Statuses and Inventory Rules

### Order Status Lifecycle

```
[Pending] → [Confirmed] → [Preparing] → [Ready / Shipped] → [Completed]
                │
                └──────────────────────────────────────────> [Cancelled]
```

| Status | Description | Inventory Effect |
|---|---|---|
| **Pending** | Order received, not yet reviewed | Stock **reserved** (QuantityReserved +N) |
| **Confirmed** | Staff verified order and payment intent | Reservation maintained |
| **Preparing** | Item being packed / pulled from shelf | Reservation maintained |
| **Ready** | Ready for pickup (in-store / social) | Reservation maintained |
| **Shipped** | Dispatched for delivery | Reservation maintained |
| **Completed** | Delivered / collected by customer | Stock **decremented** (OnHand −N, Reserved −N) |
| **Cancelled** | Order cancelled for any reason | Reservation **released** (Reserved −N) |

### Inventory Business Rules

> [!IMPORTANT]
> These rules are non-negotiable for stock accuracy.

1. **No overselling rule**: An order can only be created if `QuantityAvailable >= OrderQuantity`. The system must block or warn otherwise.
2. **Reservation-first principle**: Stock is reserved on `Pending`, not on `Completed`. This prevents other channels from selling the same unit.
3. **Atomic updates**: Stock reservation and order creation must happen in a single database transaction. If one fails, both roll back.
4. **Cancellation release**: Any cancellation (regardless of who cancels) must immediately release the reserved quantity.
5. **Manual adjustment audit**: Every manual stock change requires a reason code and is logged with a timestamp and user ID.
6. **In-store sales skip queue**: POS sales move directly from `Pending → Completed` in one step, decrementing stock immediately.
7. **Low-stock alert**: If `QuantityAvailable <= LowStockThreshold` after any transaction, trigger an in-app notification.

---

## 7. UI Structure — Dashboard Layout

### Navigation Structure

```
Sidebar
├── 🏠 Dashboard (Overview)
├── 📦 Orders
│   ├── All Orders
│   ├── New Order (Manual Entry)
│   └── Order Detail
├── 🔖 Inventory
│   ├── Stock Levels
│   ├── Adjust Stock
│   └── Low Stock Alerts
├── 👤 Customers
│   ├── Customer List
│   └── Customer Detail
├── 📊 Reports
│   ├── Sales by Channel
│   ├── Top Products
│   └── Export
└── ⚙️ Settings
    ├── Users & Roles
    └── Notification Thresholds
```

### Dashboard Homepage — Widget Layout

```
┌────────────────────────────────────────────────────────────────┐
│  HEADER: Watch Store OMS    [Notifications 🔔]  [User Menu]    │
├──────────┬─────────────────────────────────────────────────────┤
│          │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌────────┐ │
│ SIDEBAR  │  │ Today's  │ │ Pending  │ │ Low Stock│ │Revenue │ │
│          │  │  Orders  │ │  Orders  │ │  Items   │ │ Today  │ │
│ Orders   │  │    12    │ │    4     │ │    2     │ │ $3,200 │ │
│ Inventory│  └──────────┘ └──────────┘ └──────────┘ └────────┘ │
│ Customers│                                                      │
│ Reports  │  ┌───────────────────────────┐ ┌──────────────────┐ │
│ Settings │  │   Orders by Channel       │ │  Recent Orders   │ │
│          │  │   [Bar Chart: Web/SM/POS] │ │  #ORD-001 Web ✅ │ │
│          │  └───────────────────────────┘ │  #ORD-002 SM ⏳  │ │
│          │                                │  #ORD-003 POS ✅ │ │
│          │  ┌───────────────────────────┐ └──────────────────┘ │
│          │  │   Stock Alert Panel       │                       │
│          │  │   ⚠ Rolex Submariner: 1   │                       │
│          │  └───────────────────────────┘                       │
└──────────┴─────────────────────────────────────────────────────┘
```

### Order List View — Key Columns

| # | Order No | Customer | Channel | Status | Items | Total | Created | Action |
|---|---|---|---|---|---|---|---|---|
| 1 | ORD-2026-001 | Ahmed K. | 🌐 Website | ✅ Completed | 1 | $850 | Today | View |
| 2 | ORD-2026-002 | Sara M. | 📱 Social | ⏳ Pending | 2 | $1,200 | Today | View |
| 3 | ORD-2026-003 | Walk-in | 🏪 In-Store | ✅ Completed | 1 | $430 | Today | View |

---

## 8. MVP Implementation Plan (.NET)

### Tech Stack

| Layer | Technology |
|---|---|
| **Backend API** | ASP.NET Core 8 Web API |
| **Frontend** | Blazor Server (for tight .NET integration, real-time UI) |
| **Database** | SQL Server (LocalDB for dev, SQL Server Express for prod) |
| **ORM** | Entity Framework Core 8 |
| **Auth** | ASP.NET Core Identity + JWT or Cookie Auth |
| **Reporting Export** | ClosedXML (Excel) / CsvHelper |
| **Hosting (MVP)** | IIS on local server or Azure App Service Free Tier |

### Phase 1 — Foundation (Week 1–2)

- [ ] Create ASP.NET Core solution with clean folder structure:
  - `WatchStore.API` — Web API controllers
  - `WatchStore.Core` — Entities, interfaces, enums
  - `WatchStore.Infrastructure` — EF Core, repositories, migrations
  - `WatchStore.Web` — Blazor Server frontend
- [ ] Define all database entities (Section 5) as C# classes
- [ ] Run EF Core migrations to create SQL Server schema
- [ ] Configure ASP.NET Core Identity for user authentication
- [ ] Seed initial admin user and roles (Admin, Ops Manager, Cashier, etc.)

### Phase 2 — Inventory Module (Week 2–3)

- [ ] Build `InventoryService` with:
  - `ReserveStock(productId, quantity, orderId)` — atomic transaction
  - `ReleaseStock(productId, quantity)` — on cancel
  - `DecrementStock(productId, quantity)` — on complete
  - `AdjustStock(productId, delta, reason, userId)` — manual adjustment
- [ ] Build Blazor pages: Stock List, Adjust Stock, Low Stock Alerts
- [ ] Implement low-stock notification trigger logic

### Phase 3 — Order Management Module (Week 3–4)

- [ ] Build `OrderService` with full order lifecycle management
- [ ] Implement status transition validation (enforce allowed transitions only)
- [ ] Build Blazor pages: Order List (with filter by channel/status), Order Detail, New Manual Order
- [ ] Integrate `InventoryService` into order creation and status changes
- [ ] Implement `OrderStatusLog` recording on every transition

### Phase 4 — Customer & User Management (Week 4–5)

- [ ] Build Customer CRUD pages
- [ ] Implement RBAC using ASP.NET Core Identity roles + `[Authorize(Roles="...")]`
- [ ] Build Users & Roles management page (Admin only)
- [ ] Implement audit log for sensitive actions

### Phase 5 — Reporting (Week 5–6)

- [ ] Build sales report: by channel, by date range, by product
- [ ] Build inventory turnover report
- [ ] Implement CSV/Excel export using ClosedXML
- [ ] Render summary charts on dashboard (use ApexCharts or Chart.js via JS interop)

### Phase 6 — Testing & Go-Live (Week 6–7)

- [ ] Manual end-to-end testing: create order → confirm → complete → verify stock
- [ ] Test cancellation → verify stock released
- [ ] Test RBAC: verify each role sees only what they should
- [ ] Staff training session (1–2 hours, with a quick reference guide)
- [ ] Deploy to production server (IIS or Azure)
- [ ] Monitor for 2 weeks with daily stock reconciliation check

---

## 9. Risks, Edge Cases, and Operational Challenges

### Technical Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Concurrent orders depleting same stock | Medium | High | Use SQL transactions with row-level locking (`SELECT ... WITH (UPDLOCK)`) |
| Website webhook failure (missed orders) | Medium | High | Implement webhook retry queue + manual import fallback |
| Staff forgetting to enter social media orders | High | Medium | Daily order audit report; make OMS the only way to confirm a sale |
| POS not integrated; dual entry | High | Medium | Build a simple in-store cashier screen in the OMS itself |

### Business / Operational Challenges

| Challenge | Description | Recommendation |
|---|---|---|
| **Staff adoption** | Staff may continue using old methods (WhatsApp, notebooks) | Run training; enforce that no order is processed without an OMS entry |
| **Social media order ambiguity** | Customers ask prices but don't confirm; staff reserves stock prematurely | Define a clear "confirmed social order" checklist before creating an OMS record |
| **Returns and exchanges** | A returned item needs to go back into stock | Implement a `Return` order type with automatic stock increment |
| **Partial fulfillment** | Customer orders 2 watches; only 1 is in stock | Decide policy: hold full order or allow partial. The system must enforce the chosen rule. |
| **Discounts and custom pricing** | Social media customers often negotiate prices | Allow unit price override on social media orders (with Manager permission) |
| **Internet outage (in-store)** | POS loses connection | Design the cashier screen to work offline with local sync (Phase 2 enhancement) |

### Key Edge Cases to Handle in Code

1. Cancelling an already-completed order (should be blocked or require admin).
2. Adjusting stock of a product with active reservations.
3. Deleting a product that has order history (use soft delete only).
4. Two staff members opening the same order simultaneously (optimistic concurrency with `RowVersion` column in EF Core).
5. Order total mismatch if product price changes after the order was created (always store `UnitPrice` on `OrderItem`).

---

## 10. Executive Pitch — For the Store Owner

> **"Right now, your stock lives in three places at once — and no one knows the real number."**
>
> Every time a customer messages you on Instagram while another walks into the store, you're racing against the clock. If two people want the same watch and you have one left, someone goes home disappointed — and sometimes it's the one who already paid.
>
> **The Watch Store OMS solves this in one move.**
>
> Every order — whether it comes from your website, a WhatsApp message, or a walk-in customer — goes into one system. The moment an order is placed, that watch is reserved. No one else can sell it. When the order is done, the stock updates automatically.
>
> Your team gets a single screen to see every order, every status, every product. Your manager gets reports that show which channel is selling the most, which watches are running low, and how long orders are taking to fulfill.
>
> **No more double-selling. No more "let me check and get back to you." No more counting stock by hand at the end of the day.**
>
> We'll build the core system in 6–7 weeks using .NET — a proven, enterprise-grade technology. It will run on your existing server or in the cloud. We start lean, with only what you need today, and we grow it as your business grows.
>
> This is not a luxury. For a store selling watches that can cost hundreds or thousands of dollars per unit, one overselling incident can cost you more than the entire system.

---

*Document Version: 1.0 | Created: May 2026 | Stack: .NET 8 / SQL Server / Blazor Server*
