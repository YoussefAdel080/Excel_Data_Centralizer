# Talabaty Data Warehouse – Schema Reference

SQLite data warehouse for the Talabaty food-delivery dataset, built with **EF Core** (code-first).

| File | Purpose |
|---|---|
| `TalabatyModels.cs` | Entity classes (namespace `Talabaty.Models`) |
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

SQLite has only a few storage types, so EF Core maps the C# types like this:

| C# type | SQLite type | Notes |
|---|---|---|
| `string` | `TEXT` | |
| `int` | `INTEGER` | |
| `double` | `REAL` | |
| `decimal` | `TEXT` | Stored as text. Sum or sort in SQL with care (`CAST(col AS REAL)`) |
| `DateOnly` | `TEXT` | Stored as `yyyy-MM-dd` |
| `DateTime` | `TEXT` | Stored as `yyyy-MM-dd HH:mm:ss` |

`?` after a type means the column is nullable. `PK` = primary key, `FK` = foreign key.

**Conventions:** all foreign keys use `DeleteBehavior.Restrict` (no cascading deletes). Load tables in this order: `DimCalendar`, `DimCity`, `DimZone`, `DimPromo`, then restaurants, riders, customers, then `FactOrders`, `FactComplaints`, and the reference tables.

---

## 3. Dimension tables

### 3.1 `DimCalendar` (class `CalendarDate`)

One row per day. Every date column in the warehouse points here.

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `Date` | `DateOnly` | TEXT | No | **PK** | Supplied by the loader, never generated |
| `Year` | `int` | INTEGER | No | | e.g. `2024` |
| `Quarter` | `string` (max 2) | TEXT | No | | `Q1`–`Q4` |
| `MonthNo` | `int` | INTEGER | No | | `1`–`12` |
| `Month` | `string` (max 3) | TEXT | No | | `Jan`–`Dec` |
| `YearMonth` | `string` (max 7) | TEXT | No | | e.g. `2024-01` |

**Indexes:** (`Year`, `MonthNo`), (`YearMonth`).

### 3.2 `DimCity` (class `City`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `CityName` | `string` (max 100) | TEXT | No | **PK** | Natural key, e.g. `Cairo` |

### 3.3 `DimZone` (class `Zone`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `ZoneId` | `string` (max 10) | TEXT | No | **PK** | e.g. `Z01` |
| `ZoneName` | `string` (max 100) | TEXT | No | | e.g. `Zamalek` |
| `CityName` | `string` (max 100) | TEXT | No | FK → `DimCity.CityName` | |

### 3.4 `DimRestaurant` (class `Restaurant`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `RestaurantId` | `string` (max 10) | TEXT | No | **PK** | e.g. `R001` |
| `RestaurantName` | `string` (max 150) | TEXT | No | | |
| `ZoneId` | `string` (max 10) | TEXT | No | FK → `DimZone.ZoneId` | |
| `Type` | `string?` (max 50) | TEXT | Yes | | e.g. `Cloud Kitchen` |
| `Cuisine` | `string?` (max 50) | TEXT | Yes | | e.g. `Grills` |
| `CommissionPct` | `decimal(5,4)` | TEXT | No | | Fraction: `0.22` = 22% |
| `JoinDate` | `DateOnly` | TEXT | No | FK → `DimCalendar.Date` | |

### 3.5 `DimRider` (class `Rider`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `RiderId` | `string` (max 10) | TEXT | No | **PK** | e.g. `RD001` |
| `CityName` | `string` (max 100) | TEXT | No | FK → `DimCity.CityName` | |
| `JoinDate` | `DateOnly` | TEXT | No | FK → `DimCalendar.Date` | |

### 3.6 `DimPromo` (class `Promo`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `PromoCode` | `string` (max 50) | TEXT | No | **PK** | e.g. `WELCOME20` |
| `Offer` | `string` (max 200) | TEXT | No | | e.g. `20% off the first order` |
| `Period` | `string?` (max 100) | TEXT | Yes | | e.g. `Always on` |
| `FundedBy` | `string?` (max 50) | TEXT | Yes | | Source column "Funded by", e.g. `Talabaty` |

### 3.7 `DimCustomer` (class `Customer`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `CustomerId` | `string` (max 20) | TEXT | No | **PK** | e.g. `C000030` |
| `SignupDate` | `DateOnly` | TEXT | No | FK → `DimCalendar.Date` | |
| `CityName` | `string` (max 100) | TEXT | No | FK → `DimCity.CityName` | |
| `ZoneId` | `string` (max 10) | TEXT | No | FK → `DimZone.ZoneId` | |
| `AcquisitionPromoCode` | `string?` (max 50) | TEXT | Yes | FK → `DimPromo.PromoCode` | Promo that brought the customer in |

---

## 4. Fact tables

### 4.1 `FactOrders` (class `Order`)

One row per order. Main fact table.

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `OrderId` | `string` (max 20) | TEXT | No | **PK** | e.g. `TL0075339` |
| `OrderDateTime` | `DateTime` | TEXT | No | | Full timestamp |
| `OrderDate` | `DateOnly` | TEXT | No | FK → `DimCalendar.Date` | Date part of `OrderDateTime` (filled by the loader) |
| `CustomerId` | `string` (max 20) | TEXT | No | FK → `DimCustomer.CustomerId` | |
| `RestaurantId` | `string` (max 10) | TEXT | No | FK → `DimRestaurant.RestaurantId` | |
| `ZoneId` | `string` (max 10) | TEXT | No | FK → `DimZone.ZoneId` | |
| `RiderId` | `string?` (max 10) | TEXT | Yes | FK → `DimRider.RiderId` | Null when no rider was assigned (e.g. cancelled) |
| `PromoCode` | `string?` (max 50) | TEXT | Yes | FK → `DimPromo.PromoCode` | Null when no promo used |
| `Subtotal` | `decimal(18,2)` | TEXT | No | | EGP |
| `Fee` | `decimal(18,2)` | TEXT | No | | Delivery fee, EGP |
| `PromoDiscount` | `decimal(18,2)` | TEXT | No | | `0` when no promo |
| `DeliveryMinutes` | `double?` | REAL | Yes | | Null when not delivered |
| `Status` | `string` (max 30) | TEXT | No | | e.g. `Delivered` |
| `CancelReason` | `string?` (max 200) | TEXT | Yes | | Only for cancelled orders |

**Indexes:** `OrderDateTime`, `Status`, plus automatic indexes on every FK column.

### 4.2 `FactComplaints` (class `Complaint`)

One row per support ticket. An order can have many complaints.

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `TicketId` | `string` (max 20) | TEXT | No | **PK** | e.g. `TK003902` |
| `OrderId` | `string` (max 20) | TEXT | No | FK → `FactOrders.OrderId` | |
| `CreatedAt` | `DateTime` | TEXT | No | | Full timestamp |
| `ResolvedAt` | `DateTime?` | TEXT | Yes | | Null while unresolved |
| `CreatedDate` | `DateOnly` | TEXT | No | FK → `DimCalendar.Date` | Date part of `CreatedAt` |
| `ResolvedDate` | `DateOnly?` | TEXT | Yes | FK → `DimCalendar.Date` | Date part of `ResolvedAt` |
| `Category` | `string?` (max 100) | TEXT | Yes | | e.g. `Rider behaviour` |
| `RefundEgp` | `decimal(18,2)` | TEXT | No | | Refund in EGP |

**Indexes:** `Category`, plus automatic FK indexes. `DimCalendar` is used twice here (created and resolved), so it acts as a role-playing dimension.

---

## 5. Reference tables

### 5.1 `RefCostAssumptions` (class `CostAssumption`)

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `Item` | `string` (max 150) | TEXT | No | **PK** | e.g. `Rider cost per delivered order` |
| `Value` | `decimal(18,2)` | TEXT | No | | e.g. `30` |
| `Unit` | `string?` (max 20) | TEXT | Yes | | e.g. `EGP` |

### 5.2 `RefTargets` (class `Target`)

Monthly revenue target per city per year, kept wide like the source file.

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `Year` | `int` | INTEGER | No | **PK (part 1)** | e.g. `2025` |
| `CityName` | `string` (max 100) | TEXT | No | **PK (part 2)**, FK → `DimCity.CityName` | |
| `Jan` … `Dec` | `decimal(18,2)` | TEXT | No | | 12 columns, one per month |

Composite primary key: (`Year`, `CityName`).

### 5.3 `RefManagers` (class `Manager`)

Maps managers to the data they can see.

| Column | C# type | SQLite | Null | Key | Notes |
|---|---|---|---|---|---|
| `ManagerEmail` | `string` (max 200) | TEXT | No | **PK** | |
| `ManagerName` | `string` (max 150) | TEXT | No | | |
| `Scope` | `string` (max 20) | TEXT | No | | `All` or `City` |
| `ScopeValue` | `string` (max 100) | TEXT | No | | `All`, or a city name such as `Cairo` |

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

- **Calendar range:** `DimCalendar` must contain every date used anywhere. The Power BI calendar starts at 2024-01-01, but customers and riders can have earlier dates (for example 2023 and 2021). Generate calendar rows back to the earliest date in your files, or SQLite will reject those rows.
- **Derived date columns:** `Order.OrderDate`, `Complaint.CreatedDate` and `Complaint.ResolvedDate` must be filled with the date part of the matching timestamp.
- **Mixed date formats:** the complaints file mixes formats (`01.01.2025 12:59` and `2025-01-01 14:36:00`). Parse them with explicit formats.
- **Cities:** `DimCity` has no ID in the source, so city names must be spelled consistently everywhere (`Cairo`, not `cairo` or `CAIRO`).

## 8. Setup

```
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates `talabaty_warehouse.db` in the project folder. The connection string is set in `WarehouseDbContextFactory` inside `WarehouseDbContext.cs`.
