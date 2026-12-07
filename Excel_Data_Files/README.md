# Talabaty Data Cleaning Deliverable

## Overview
This folder contains the cleaned datasets, cleaning audit log, data dictionary, and project documentation prepared from the raw **Talabaty** dataset (`data_raw/`), while preserving raw files untouched.

## Folder Structure
- `data_raw/`: Original untouched raw files.
- `data_cleaned/`: Cleaned datasets ready for Data Warehouse construction:
  - `orders_clean.csv` (and monthly cleaned files under `orders_monthly/`)
  - `complaints_clean.csv` & `complaints_clean.xlsx`
  - `master_data_clean.xlsx` (plus individual `master_*_clean.csv` files)
  - `gmv_targets_clean.csv` & `.xlsx`
  - `managers_clean.csv` & `.xlsx`
  - `kpi_names_clean.csv`
  - `stakeholders_clean.csv`
- `reports/`:
  - `cleaning_log_and_dictionary.xlsx`: Detailed cleaning log (`Cleaning_Log`) and column dictionary (`Data_Dictionary`).
  - `DATA_QUALITY_AND_DICTIONARY.md`: Data profiling findings, cleaning decisions, and column definitions.
  - `FINAL_REPORT_DRAFT.md`: Project report covering business problem & KPIs, data cleaning & ETL, and OLAP architecture & multi-dimensional operations.
- `scripts/`: Reproducible profiling, inspection, cleaning, and validation scripts.

## Key Cleaning & Standardization Decisions
- **Orders (36 monthly files, 144,787 rows):** Standardized column naming drift between 2023–2024 (`DeliveryFee`, `Discount`) and 2025 (`Fee`, `PromoDiscount`), parsed `OrderDateTime` to datetime, replaced missing `PromoCode` with `"No Promo"` and missing `CancelReason` with `"Not Applicable"`, and preserved null `RiderID` / `DeliveryMinutes` for cancelled orders.
- **Complaints:** Removed completely empty rows, exact duplicates, and accidental `"Category"` header rows inside data; standardized `CreatedAt` and `ResolvedAt` timestamps; parsed `RefundEGP` into numeric (`float`); normalized category labels into 7 consistent categories.
- **Master Data & Reference Files:** Filled missing `AcquisitionPromo` in `Customers` with `"No Promo"`, trimmed string whitespace, and recovered the header KPI in `KPI_Names-v7.csv` into the `KPI_Name` column.

## Validation Summary
- Unique `OrderID` count: `144,787`
- Orphan foreign keys (`CustomerID`, `RestaurantID`, `ZoneID`, `RiderID`): `0`
- Negative monetary values (`Subtotal`, `DeliveryFee`, `Discount`): `0`