# Pharmacy & Medical Store Management System

**Course:** Visual Programming (CS-284L) — Air University, Aerospace and Aviation Campus Kamra  
**Student:** Abdullah Bilal Qureshi (2520361) — BSCS 3-B  
**Instructor:** Sir Fahad Qasim  

## Overview
A C# Windows Forms (.NET Framework 4.8) desktop application using **ADO.NET (`System.Data.SqlClient`)** and **SQL Server** for pharmacy inventory, batch-wise expiry tracking, supplier purchases, FEFO customer billing with printable receipts, stock/expiry alerts, role-based access control, and daily/monthly sales reporting.

## Windows Forms Included (with Full Visual Studio Designer View)
Every form includes paired `.cs`, `.Designer.cs`, and `.resx` files configured in `PharmacyManagementSystem.csproj` so you can double-click any form in Visual Studio Solution Explorer to open its **Windows Forms Designer** view:
1. `Forms/LoginForm.cs` — Role-based staff authentication & SQL Server connection status
2. `Forms/DbConfigForm.cs` — SQL Server instance configuration (`(localdb)\MSSQLLocalDB`, `.\SQLEXPRESS`, etc.)
3. `Forms/MainDashboardForm.cs` — Role-aware sidebar navigation, live KPI cards, urgent alerts & recent sales overview
4. `Forms/MedicinesForm.cs` — Medicine & Category management (Add, Update, Delete, Search, Filter)
5. `Forms/BatchesForm.cs` — Batch-wise stock tracking (Batch #, Expiry Date, Quantity, Cost & Selling Price, color-coded status)
6. `Forms/SuppliersForm.cs` — Supplier directory CRUD & search
7. `Forms/PurchasesForm.cs` — Supplier purchase recording (transactional batch stock increase + history)
8. `Forms/SalesBillingForm.cs` — Customer POS billing with **FEFO (First-Expired, First-Out)** batch deduction & printable receipts (`PrintPreviewDialog`)
9. `Forms/AlertsForm.cs` — Low-stock, configurable near-expiry, and expired medicine alerts
10. `Forms/ReportsForm.cs` — Daily, Monthly & Custom Range sales reports, top-selling medicines, Print Preview & CSV export
11. `Forms/UsersForm.cs` — Admin-only staff accounts & role management (`Admin`, `Pharmacist`, `Cashier`)

## How to Open & Run in Visual Studio
1. Extract the zip file and open `PharmacyManagementSystem.sln` in Visual Studio.
2. In **Solution Explorer**, double-click any form under `Forms/` to view/edit its **Windows Forms Designer** layout.
3. Press **F5** (Start Debugging). On first launch, `DatabaseInitializer` automatically connects to SQL Server LocalDB (`(localdb)\MSSQLLocalDB` or `.\SQLEXPRESS`), creates `PharmacyManagementDB` (schema also provided in `Database/PharmacyManagementDB.sql`), and seeds sample pharmacy data.

## Default Login Credentials
- **Admin:** `admin` / `admin123`
- **Pharmacist:** `pharmacist` / `pharma123`
- **Cashier:** `staff` / `staff123`
