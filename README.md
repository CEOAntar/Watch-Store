# ⌚ Watch Store — Luxury Order Management System (Watch Store OMS)

A unified Order Management System (OMS) and inventory management platform tailored for luxury watch brands. It features a premium black-and-gold theme, comprehensive Arabic RTL support (with localization-ready styling), and a smart pricing system configured for the Egyptian Pound (EGP) and other currencies.

---

## 🎨 Luxury Design System
Built to reflect the heritage of haute horlogerie, the system's interface relies on a striking contrast between deep charcoal shades and warm gold accents:
- **Core Palette**: Royal Dark Black (`#0a0a0c`) and Carbon Charcoal for cards (`#12141a`).
- **Accent Palette**: Classic Luxury Gold (`#c8a961`) and Light Gold (`#d4bf7e`).
- **Typography**: Google Fonts' **Tajawal**, merging classical elegance with modern screen readability.
- **Interactive UI**: Soft golden glows on hover, smooth border transitions, and animated golden focus indicators.

---

## 📸 Visual Showcase

### 1. Login Page
An elegant login interface showcasing brand identity, featuring a secure authentication flow.
![Login Page](docs/screenshots/login.png)

### 2. Dashboard
An interactive hub displaying Key Performance Indicators (KPIs) such as daily orders and revenue, sales distribution across channels, and low-stock alerts.
![Dashboard](docs/screenshots/dashboard.png)

### 3. Inventory Management
A centralized catalog displaying current stock levels, low-stock indicators, and barcodes, with inline inventory adjustments and supply tracking.
![Inventory Management](docs/screenshots/inventory.png)

### 4. Add New Product
An interface to add new catalog items, configure initial stock levels, set low-stock thresholds, and automatically calculate profit margins.
![Add Product](docs/screenshots/add_product.png)

### 5. Orders List
A dedicated panel to view and filter orders by channel (Website, Social Media, In-Store) and fulfillment status, with a smooth status update interface.
![Orders List](docs/screenshots/orders.png)

---

## 🚀 Core Features

1. **Multi-Channel Order Consolidation**: Seamlessly aggregates sales from physical retail (In-store), social media DMs/comments (Social Media), and online e-commerce portals (Website).
2. **Advanced Catalog Management**: Register new and vintage inventory with auto-generated serial codes (`PRD-XXXX`) and detailed stock adjustment history.
3. **Atomic Stock & Reservation Tracking**: Automatically reserves stock upon order creation (to prevent overselling) and deducts physical stock upon order completion.
4. **Sales & Inventory Analytics**: Real-time revenue insights, best-selling product lists, and custom Excel exports powered by ClosedXML.
5. **Full RTL & Localization Ready**: Out-of-the-box Arabic orientation alignment and direction layout handling.

---

## 💻 Tech Stack

- **Backend / Core**: .NET 8 / Blazor Server (C#)
- **Data Access**: Entity Framework Core
- **Database**: SQL Server
- **Authentication**: ASP.NET Core Identity
- **Styling**: Custom Modern CSS (CSS Variables, Flexbox, Grid, RTL directional system)
- **Exports**: ClosedXML (Excel Reports)

---

## ⚙️ How to Run

### Prerequisites
- .NET 8 SDK or later installed.
- SQL Server instance (local or cloud).

### Setup Steps
1. **Configure Connection String**:
   Open `appsettings.json` in the `WatchStore.Web` project and update the `DefaultConnection` string to point to your SQL Server database.

2. **Database Migration & Launch**:
   Run the following commands in your terminal from the root folder:
   ```bash
   cd src/WatchStore.Web
   dotnet run
   ```

3. **Log In**:
   The system will automatically seed the database with demo products and orders on its first run. You can log in using the preconfigured admin credentials:
   - **Email**: `admin@watchstore.com`
   - **Password**: `Admin@123456`
