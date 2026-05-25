# 📦 StockRoom — Inventory Management App

A full-stack ASP.NET Core 8 application with Razor Pages and PostgreSQL for managing product inventory.

---

## Tech Stack

| Layer      | Technology                          |
|------------|-------------------------------------|
| Backend    | ASP.NET Core 8 (Razor Pages)        |
| ORM        | Entity Framework Core 8             |
| Database   | PostgreSQL                          |
| Frontend   | Razor Pages + vanilla CSS           |
| Validation | Data Annotations + jQuery Unobtrusive |

---

## Features

- ✅ Full CRUD — Create, Read, Update, Delete products
- 🔍 Search by name, SKU, or supplier
- 🏷️ Filter by category and stock status
- 📊 Dashboard stats (total products, inventory value, low stock, out of stock)
- 🎨 Dark-themed, responsive UI (IBM Plex fonts, amber accents)
- 🔔 Toast notifications on create/edit/delete
- 🌱 Database seeding with 5 sample products
- ⚡ Auto-migration on startup

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

---

## Getting Started

### 1. Clone / Download

```bash
git clone <repo-url>
cd InventoryApp
```

### 2. Create PostgreSQL Database

```sql
-- In psql or pgAdmin:
CREATE DATABASE inventory_db;
```

### 3. Configure Connection String

Edit `appsettings.json` (or `appsettings.Development.json`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=inventory_db;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

> 💡 **Tip:** Use [dotnet user-secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) to keep passwords out of source control:
> ```bash
> dotnet user-secrets init
> dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=inventory_db;Username=postgres;Password=secret"
> ```

### 4. Run the App

```bash
dotnet run
```

The app will automatically:
- Apply all EF Core migrations
- Seed 5 sample products
- Open at `https://localhost:5001` (or `http://localhost:5000`)

---

## Project Structure

```
InventoryApp/
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext + seed data
├── Migrations/
│   └── 20240101000000_...cs     # Initial migration
├── Models/
│   └── Product.cs               # Product entity with validation
├── Pages/
│   ├── Products/
│   │   ├── Index.cshtml(.cs)    # List + search + filter + stats
│   │   ├── Create.cshtml(.cs)   # Add new product
│   │   ├── Edit.cshtml(.cs)     # Update product
│   │   ├── Details.cshtml(.cs)  # View product details
│   │   └── Delete.cshtml(.cs)   # Confirm & delete
│   └── Shared/
│       └── _Layout.cshtml       # Navbar, toast, footer
├── wwwroot/
│   └── css/site.css             # Full dark-theme stylesheet
├── Program.cs                   # App bootstrap + DI + middleware
└── appsettings.json             # Connection string config
```

---

## Product Model

| Field       | Type      | Required | Notes                            |
|-------------|-----------|----------|----------------------------------|
| Id          | int       | Auto     | Primary key                      |
| Name        | string    | ✅       | Max 200 chars                    |
| SKU         | string    | ✅       | Unique, max 50 chars             |
| Category    | string    | ✅       | Max 100 chars                    |
| Price       | decimal   | ✅       | 18,2 precision; must be ≥ 0     |
| Quantity    | int       | ✅       | Must be ≥ 0                      |
| Supplier    | string    | ❌       | Optional, max 100 chars          |
| Description | string    | ❌       | Optional, max 500 chars          |
| CreatedAt   | DateTime  | Auto     | Set on create                    |
| UpdatedAt   | DateTime  | Auto     | Updated on every save            |
| StockStatus | computed  | —        | In Stock / Low Stock / Out of Stock |

---

## Adding New Migrations

After changing `Product.cs` or `AppDbContext.cs`:

```bash
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

---

## Environment Variables (Production)

```bash
export ConnectionStrings__DefaultConnection="Host=prod-db;Database=inventory_db;Username=app;Password=secret"
```

---

## Screenshots

| Page | Description |
|------|-------------|
| `/Products/Index` | Dashboard with stats, search, filter, and product table |
| `/Products/Create` | Form to add a new product |
| `/Products/Edit/{id}` | Pre-filled edit form |
| `/Products/Details/{id}` | Read-only product detail view |
| `/Products/Delete/{id}` | Confirmation page before deletion |
