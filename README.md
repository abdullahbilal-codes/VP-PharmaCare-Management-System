# PharmaCare - Pharmacy & Medical Store Management System

A comprehensive desktop application developed in **C# (.NET Framework 4.8)** using **Windows Forms** and **Microsoft SQL Server**. Built for the Visual Programming (CS-284L) semester project, this system streamlines pharmacy operations, ensuring patient safety through smart inventory management and automated billing.

## 📌 Key Features
- **Smart FEFO Dispensing:** Automatically selects and deducts the earliest non-expired batches during POS billing to prevent the sale of expired medicines.
- **Real-Time Dashboard:** Live SQL KPIs displaying low-stock items, near-expiry batches, and expired medicines.
- **Role-Based Access Control (RBAC):** Secure login system restricting module access for Admins, Pharmacists, and Cashiers.
- **Transactional Integrity:** Uses SQL Transactions for multi-item purchases and sales, ensuring the database never falls into an inconsistent state.
- **Auto-Provisioning:** Automatically creates the 9-table SQL Server schema and seeds realistic sample data on the first launch.
- **Complete POS & Reporting:** Handles customer billing, applies dynamic discounts, prints GDI+ thermal receipts, and exports sales reports to CSV.

## 🛠️ Tools & Technologies
- **Language:** C# (.NET Framework 4.8)
- **UI Framework:** Windows Forms (WinForms) + Custom GDI+ Theme
- **Database:** Microsoft SQL Server (LocalDB / SQLEXPRESS)
- **Data Access:** ADO.NET (System.Data.SqlClient) with Parameterized Queries
- **IDE:** Visual Studio

## 🗄️ Database Architecture (9 Tables)
The system uses a normalized SQL Server database (`PharmacyManagementDB`) with the following tables:
1. `Users` (Staff roles & authentication)
2. `Categories` (Therapeutic drug categories)
3. `Suppliers` (Distributor details)
4. `Medicines` (Drug catalog & reorder levels)
5. `MedicineBatches` (Batch numbers, expiry dates, and pricing)
6. `Purchases` (Supplier invoices)
7. `PurchaseItems` (Line items for purchases)
8. `Sales` (Customer receipts & totals)
9. `SaleItems` (Billed items linked to specific FEFO batches)

## 🚀 How to Run
1. Clone the repository or download the source code.
2. Open the solution file (`.sln`) in Visual Studio.
3. Ensure you have Microsoft SQL Server (LocalDB or Express) installed.
4. Build and run the application. The system will automatically create the database, tables, and seed sample data on the first launch.
5. Log in using the default admin credentials (or create a new user in the database).

## 📄 Documentation
The complete project presentation slides detailing the architecture, UI, and 13 functional test cases are available in this repository.
