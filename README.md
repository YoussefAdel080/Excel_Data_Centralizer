# Talabaty Data Warehouse – Schema Reference

SQL Server data warehouse for the Talabaty food-delivery dataset, built with **EF Core** (code-first).

| File | Purpose |
|---|---|
| `Models/*.cs` | One entity class per file (namespace `Talabaty.Models`) |
| `WarehouseDbContext.cs` | `DbContext`, table names, relationships, indexes (namespace `Talabaty.Data`) |

## 1. Overview

The schema is a star-style layout with 12 tables:

- **Dimensions (`Dim*`)** – descriptive data: calendar, city, zone, restaurant, rider, promo, customer.
- **Facts (`Fact*`)** – events and measures: orders and complaints.
- **Reference (`Ref*`)** – planning and configuration: cost assumptions, monthly targets, managers.

### Entity-relationship diagram

```mermaid
erDiagram
    DimCalendar ||--o{ FactOrders : "OrderDate"
    DimCalendar ||--o{ FactComplaints : "CreatedDate"
    DimCalendar |o--o{ FactComplaints : "ResolvedDate"
    DimCalendar ||--o{ DimCustomer : "SignupDate"
    DimCalendar ||--o{ DimRestaurant : "JoinDate"
    DimCalendar ||--o{ DimRider : "JoinDate"

    DimCity ||--o{ DimZone : "CityName"
    DimCity ||--o{ DimRider : "CityName"
    DimCity ||--o{ DimCustomer : "CityName"
    DimCity ||--o{ RefTargets : "CityName"

    DimZone ||--o{ DimRestaurant : "ZoneId"
    DimZone ||--o{ DimCustomer : "ZoneId"
    DimZone ||--o{ FactOrders : "ZoneId"

    DimPromo |o--o{ DimCustomer : "AcquisitionPromoCode"
    DimPromo |o--o{ FactOrders : "PromoCode"

    DimCustomer ||--o{ FactOrders : "CustomerId"
    DimRestaurant ||--o{ FactOrders : "RestaurantId"
    DimRider |o--o{ FactOrders : "RiderId"

    FactOrders ||--o{ FactComplaints : "OrderId"
```

`||` = exactly one (required), `|o` = zero or one (optional foreign key), `o{` = many.

## 2. Type mapping

EF Core maps the C# types to SQL Server like this:

| C# type | SQL Server type | Notes |
|---|---|---|
| `string` (max N) | `nvarchar(N)` | |
| `int` | `int` | |
| `double` | `float` | |
| `decimal(p,s)` | `decimal(p,s)` | Exact numeric, safe to sum |
| `bool` | `bit` | `0` / `1` |
| `DateOnly` | `date` | Needs EF Core 8 or later |
| `DateTime` | `datetime2` | |

`?` after a type means the column is nullable. `PK` = primary key, `FK` = foreign key.

**Conventions:** all foreign keys use `DeleteBehavior.Restrict` (no cascading deletes). Load tables in this order: `DimCalendar`, `DimCity`, `DimZone`, `DimPromo`, then restaurants, riders, customers, then `FactOrders`, `FactComplaints`, and the reference tables.

---

## 3. Dimension tables

### 3.1 `DimCalendar` (class `CalendarDate`)

One row per day. Every date column in the warehouse points here.

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `Date` | `DateOnly` | date | No | **PK** | Supplied by the loader, never generated |
| `Year` | `int` | int | No | | e.g. `2024` |
| `Quarter` | `string` (max 2) | nvarchar(2) | No | | `Q1`–`Q4` |
| `MonthNo` | `int` | int | No | | `1`–`12` |
| `Month` | `string` (max 3) | nvarchar(3) | No | | `Jan`–`Dec` |
| `YearMonth` | `string` (max 7) | nvarchar(7) | No | | e.g. `2024-01` |

**Indexes:** (`Year`, `MonthNo`), (`YearMonth`).

### 3.2 `DimCity` (class `City`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `CityName` | `string` (max 100) | nvarchar(100) | No | **PK** | Natural key, e.g. `Cairo` |

### 3.3 `DimZone` (class `Zone`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `ZoneId` | `string` (max 10) | nvarchar(10) | No | **PK** | e.g. `Z01` |
| `ZoneName` | `string` (max 100) | nvarchar(100) | No | | e.g. `Zamalek` |
| `CityName` | `string` (max 100) | nvarchar(100) | No | FK → `DimCity.CityName` | |

### 3.4 `DimRestaurant` (class `Restaurant`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `RestaurantId` | `string` (max 10) | nvarchar(10) | No | **PK** | e.g. `R001` |
| `RestaurantName` | `string` (max 150) | nvarchar(150) | No | | |
| `ZoneId` | `string` (max 10) | nvarchar(10) | No | FK → `DimZone.ZoneId` | |
| `Type` | `string?` (max 50) | nvarchar(50) | Yes | | e.g. `Cloud Kitchen` |
| `Cuisine` | `string?` (max 50) | nvarchar(50) | Yes | | e.g. `Grills` |
| `CommissionPct` | `decimal(5,4)` | decimal(5,4) | No | | Fraction: `0.22` = 22% |
| `JoinDate` | `DateOnly` | date | No | FK → `DimCalendar.Date` | |

### 3.5 `DimRider` (class `Rider`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `RiderId` | `string` (max 10) | nvarchar(10) | No | **PK** | e.g. `RD001` |
| `CityName` | `string` (max 100) | nvarchar(100) | No | FK → `DimCity.CityName` | |
| `JoinDate` | `DateOnly` | date | No | FK → `DimCalendar.Date` | |

### 3.6 `DimPromo` (class `Promo`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `PromoCode` | `string` (max 50) | nvarchar(50) | No | **PK** | e.g. `WELCOME20` |
| `Offer` | `string` (max 200) | nvarchar(200) | No | | e.g. `20% off the first order` |
| `Period` | `string?` (max 100) | nvarchar(100) | Yes | | e.g. `Always on` |
| `FundedBy` | `string?` (max 50) | nvarchar(50) | Yes | | Source column "Funded by", e.g. `Talabaty` |

### 3.7 `DimCustomer` (class `Customer`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `CustomerId` | `string` (max 20) | nvarchar(20) | No | **PK** | e.g. `C000030` |
| `SignupDate` | `DateOnly` | date | No | FK → `DimCalendar.Date` | |
| `CityName` | `string` (max 100) | nvarchar(100) | No | FK → `DimCity.CityName` | |
| `ZoneId` | `string` (max 10) | nvarchar(10) | No | FK → `DimZone.ZoneId` | |
| `AcquisitionPromoCode` | `string?` (max 50) | nvarchar(50) | Yes | FK → `DimPromo.PromoCode` | Promo that brought the customer in |
| `Recorded60D` | `bool` | bit | No | | Flag from the customers file (column "recorded 60 d"): `1` = true, `0` = false |

---

## 4. Fact tables

### 4.1 `FactOrders` (class `Order`)

One row per order. Main fact table.

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `OrderId` | `string` (max 20) | nvarchar(20) | No | **PK** | e.g. `TL0075339` |
| `OrderDateTime` | `DateTime` | datetime2 | No | | Full timestamp |
| `OrderDate` | `DateOnly` | date | No | FK → `DimCalendar.Date` | Date part of `OrderDateTime` (filled by the loader) |
| `CustomerId` | `string` (max 20) | nvarchar(20) | No | FK → `DimCustomer.CustomerId` | |
| `RestaurantId` | `string` (max 10) | nvarchar(10) | No | FK → `DimRestaurant.RestaurantId` | |
| `ZoneId` | `string` (max 10) | nvarchar(10) | No | FK → `DimZone.ZoneId` | |
| `RiderId` | `string?` (max 10) | nvarchar(10) | Yes | FK → `DimRider.RiderId` | Null when no rider was assigned (e.g. cancelled) |
| `PromoCode` | `string?` (max 50) | nvarchar(50) | Yes | FK → `DimPromo.PromoCode` | Null when no promo used |
| `Subtotal` | `decimal(18,2)` | decimal(18,2) | No | | EGP |
| `Fee` | `decimal(18,2)` | decimal(18,2) | No | | Delivery fee, EGP |
| `PromoDiscount` | `decimal(18,2)` | decimal(18,2) | No | | `0` when no promo |
| `DeliveryMinutes` | `double?` | float | Yes | | Null when not delivered |
| `Status` | `string` (max 30) | nvarchar(30) | No | | e.g. `Delivered` |
| `Peak` | `string` (max 10) | nvarchar(10) | No | | `Peak` or `Off Peak` |
| `CancelReason` | `string?` (max 200) | nvarchar(200) | Yes | | Only for cancelled orders |

**Indexes:** `OrderDateTime`, `Status`, plus automatic indexes on every FK column.

### 4.2 `FactComplaints` (class `Complaint`)

One row per support ticket. An order can have many complaints.

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `TicketId` | `string` (max 20) | nvarchar(20) | No | **PK** | e.g. `TK003902` |
| `OrderId` | `string` (max 20) | nvarchar(20) | No | FK → `FactOrders.OrderId` | |
| `CreatedAt` | `DateTime` | datetime2 | No | | Full timestamp |
| `ResolvedAt` | `DateTime?` | datetime2 | Yes | | Null while unresolved |
| `CreatedDate` | `DateOnly` | date | No | FK → `DimCalendar.Date` | Date part of `CreatedAt` |
| `ResolvedDate` | `DateOnly?` | date | Yes | FK → `DimCalendar.Date` | Date part of `ResolvedAt` |
| `Category` | `string?` (max 100) | nvarchar(100) | Yes | | e.g. `Rider behaviour` |
| `RefundEgp` | `decimal(18,2)` | decimal(18,2) | No | | Refund in EGP |

**Indexes:** `Category`, plus automatic FK indexes. `DimCalendar` is used twice here (created and resolved), so it acts as a role-playing dimension.

---

## 5. Reference tables

### 5.1 `RefCostAssumptions` (class `CostAssumption`)

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `Item` | `string` (max 150) | nvarchar(150) | No | **PK** | e.g. `Rider cost per delivered order` |
| `Value` | `decimal(18,2)` | decimal(18,2) | No | | e.g. `30` |
| `Unit` | `string?` (max 20) | nvarchar(20) | Yes | | e.g. `EGP` |

### 5.2 `RefTargets` (class `Target`)

Monthly revenue target per city per year, kept wide like the source file.

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `Year` | `int` | int | No | **PK (part 1)** | e.g. `2025` |
| `CityName` | `string` (max 100) | nvarchar(100) | No | **PK (part 2)**, FK → `DimCity.CityName` | |
| `Jan` … `Dec` | `decimal(18,2)` | decimal(18,2) | No | | 12 columns, one per month |

Composite primary key: (`Year`, `CityName`).

### 5.3 `RefManagers` (class `Manager`)

Maps managers to the data they can see.

| Column | C# type | SQL Server | Null | Key | Notes |
|---|---|---|---|---|---|
| `ManagerEmail` | `string` (max 200) | nvarchar(200) | No | **PK** | |
| `ManagerName` | `string` (max 150) | nvarchar(150) | No | | |
| `Scope` | `string` (max 20) | nvarchar(20) | No | | `All` or `City` |
| `ScopeValue` | `string` (max 100) | nvarchar(100) | No | | `All`, or a city name such as `Cairo` |

`ScopeValue` is deliberately **not** a foreign key, because it holds `All` for some rows.

---

## 6. Relationship summary

| From (many side) | Column | To (one side) | Required | Meaning |
|---|---|---|---|---|
| `DimZone` | `CityName` | `DimCity` | Yes | Zone belongs to a city |
| `DimRider` | `CityName` | `DimCity` | Yes | Rider works in a city |
| `DimCustomer` | `CityName` | `DimCity` | Yes | Customer's city |
| `RefTargets` | `CityName` | `DimCity` | Yes | Target is set per city |
| `DimRestaurant` | `ZoneId` | `DimZone` | Yes | Restaurant location |
| `DimCustomer` | `ZoneId` | `DimZone` | Yes | Customer location |
| `FactOrders` | `ZoneId` | `DimZone` | Yes | Delivery zone |
| `DimCustomer` | `AcquisitionPromoCode` | `DimPromo` | No | Promo that acquired the customer |
| `FactOrders` | `PromoCode` | `DimPromo` | No | Promo used on the order |
| `FactOrders` | `CustomerId` | `DimCustomer` | Yes | Who ordered |
| `FactOrders` | `RestaurantId` | `DimRestaurant` | Yes | Where from |
| `FactOrders` | `RiderId` | `DimRider` | No | Who delivered |
| `FactComplaints` | `OrderId` | `FactOrders` | Yes | Order being complained about |
| `FactOrders` | `OrderDate` | `DimCalendar` | Yes | Order date |
| `FactComplaints` | `CreatedDate` | `DimCalendar` | Yes | Ticket opened |
| `FactComplaints` | `ResolvedDate` | `DimCalendar` | No | Ticket closed |
| `DimCustomer` | `SignupDate` | `DimCalendar` | Yes | Customer signup |
| `DimRestaurant` | `JoinDate` | `DimCalendar` | Yes | Restaurant joined |
| `DimRider` | `JoinDate` | `DimCalendar` | Yes | Rider joined |

## 7. Data-loading notes

- **Calendar range:** `DimCalendar` must contain every date used anywhere. The Power BI calendar starts at 2024-01-01, but customers and riders can have earlier dates (for example 2023 and 2021). Generate calendar rows back to the earliest date in your files, or SQL Server will reject those rows.
- **Derived date columns:** `Order.OrderDate`, `Complaint.CreatedDate` and `Complaint.ResolvedDate` must be filled with the date part of the matching timestamp.
- **Mixed date formats:** the complaints file mixes formats (`01.01.2025 12:59` and `2025-01-01 14:36:00`). Parse them with explicit formats.
- **Cities:** `DimCity` has no ID in the source, so city names must be spelled consistently everywhere (`Cairo`, not `cairo` or `CAIRO`).

## 8. Setup

```
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Connection string.** The app reads the `WAREHOUSE_CONN` environment variable. If it is not set, it uses SQL Server LocalDB (installed with Visual Studio):

```
Server=(localdb)\MSSQLLocalDB;Database=TalabatyWarehouse;Trusted_Connection=True;TrustServerCertificate=True
```

For another server (a SQL Server instance, Azure SQL, ...), set `WAREHOUSE_CONN` to its connection string. Keep passwords out of the code and out of Git.

**Loading the data.** Put the `Excel_Data_Files` folder next to the project and run `dotnet run`. Use `dotnet run -- --reset` to wipe and reload. The loader reads the `*_clean.csv` files, checks keys and foreign keys, and loads everything in one transaction.

If you moved from the earlier SQLite version, delete the old `Migrations` folder before running `migrations add`, because those migrations are SQLite-specific.
