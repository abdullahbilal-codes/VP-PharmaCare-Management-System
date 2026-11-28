using System;
using System.Data.SqlClient;

namespace PharmacyManagementSystem.Data
{
    public static class DatabaseInitializer
    {
        private static readonly string[] FallbackServers = new[]
        {
            @"(localdb)\MSSQLLocalDB",
            @".\SQLEXPRESS",
            @"localhost\SQLEXPRESS",
            @"localhost",
            @"."
        };

        public static bool EnsureDatabaseReady(out string statusMessage)
        {
            statusMessage = string.Empty;

            if (!TryFindWorkingConnection(out statusMessage))
            {
                return false;
            }

            try
            {
                string dbName = DatabaseHelper.GetDatabaseName();
                using (SqlConnection masterConn = new SqlConnection(DatabaseHelper.GetMasterConnectionString()))
                {
                    masterConn.Open();
                    string createDbSql = $@"
IF DB_ID(N'{dbName.Replace("'", "''")}') IS NULL
BEGIN
    CREATE DATABASE [{dbName.Replace("]", "]]")}];
END";
                    using (SqlCommand cmd = new SqlCommand(createDbSql, masterConn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                CreateSchema();
                SeedInitialData();
                statusMessage = "Connected to SQL Server (" + new SqlConnectionStringBuilder(DatabaseHelper.ConnectionString).DataSource + ")";
                return true;
            }
            catch (Exception ex)
            {
                statusMessage = "Database initialization error: " + ex.Message;
                return false;
            }
        }

        private static bool TryFindWorkingConnection(out string error)
        {
            if (DatabaseHelper.TestConnection(DatabaseHelper.ConnectionString, out error))
            {
                return true;
            }

            string dbName = DatabaseHelper.GetDatabaseName();
            foreach (string server in FallbackServers)
            {
                string candidate = $"Data Source={server};Initial Catalog={dbName};Integrated Security=True;Connect Timeout=5;";
                if (DatabaseHelper.TestConnection(candidate, out _))
                {
                    DatabaseHelper.ConnectionString = candidate;
                    error = string.Empty;
                    return true;
                }
            }

            return false;
        }

        private static void CreateSchema()
        {
            string schemaSql = @"
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(200) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(30) NOT NULL CHECK (Role IN ('Admin', 'Pharmacist', 'Cashier')),
        Phone NVARCHAR(30) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END

IF OBJECT_ID('dbo.Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(250) NULL
    );
END

IF OBJECT_ID('dbo.Suppliers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        SupplierId INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName NVARCHAR(150) NOT NULL,
        ContactPerson NVARCHAR(100) NULL,
        Phone NVARCHAR(30) NOT NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(250) NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
END

IF OBJECT_ID('dbo.Medicines', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Medicines (
        MedicineId INT IDENTITY(1,1) PRIMARY KEY,
        MedicineName NVARCHAR(150) NOT NULL,
        GenericName NVARCHAR(150) NULL,
        CategoryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Categories(CategoryId),
        Manufacturer NVARCHAR(120) NULL,
        UnitPrice DECIMAL(10, 2) NOT NULL DEFAULT 0,
        ReorderLevel INT NOT NULL DEFAULT 20,
        Description NVARCHAR(300) NULL
    );
END

IF OBJECT_ID('dbo.MedicineBatches', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MedicineBatches (
        BatchId INT IDENTITY(1,1) PRIMARY KEY,
        MedicineId INT NOT NULL FOREIGN KEY REFERENCES dbo.Medicines(MedicineId),
        SupplierId INT NULL FOREIGN KEY REFERENCES dbo.Suppliers(SupplierId),
        BatchNumber NVARCHAR(60) NOT NULL,
        ExpiryDate DATE NOT NULL,
        Quantity INT NOT NULL DEFAULT 0,
        PurchasePrice DECIMAL(10, 2) NOT NULL DEFAULT 0,
        SellingPrice DECIMAL(10, 2) NOT NULL DEFAULT 0,
        ReceivedDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        CONSTRAINT UQ_Medicine_Batch UNIQUE (MedicineId, BatchNumber)
    );
END

IF OBJECT_ID('dbo.Purchases', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Purchases (
        PurchaseId INT IDENTITY(1,1) PRIMARY KEY,
        SupplierId INT NOT NULL FOREIGN KEY REFERENCES dbo.Suppliers(SupplierId),
        InvoiceNumber NVARCHAR(60) NOT NULL,
        PurchaseDate DATETIME NOT NULL DEFAULT GETDATE(),
        TotalAmount DECIMAL(12, 2) NOT NULL DEFAULT 0,
        CreatedByUserId INT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
        Notes NVARCHAR(250) NULL
    );
END

IF OBJECT_ID('dbo.PurchaseItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseItems (
        PurchaseItemId INT IDENTITY(1,1) PRIMARY KEY,
        PurchaseId INT NOT NULL FOREIGN KEY REFERENCES dbo.Purchases(PurchaseId) ON DELETE CASCADE,
        MedicineId INT NOT NULL FOREIGN KEY REFERENCES dbo.Medicines(MedicineId),
        BatchNumber NVARCHAR(60) NOT NULL,
        ExpiryDate DATE NOT NULL,
        Quantity INT NOT NULL,
        UnitCost DECIMAL(10, 2) NOT NULL,
        SellingPrice DECIMAL(10, 2) NOT NULL,
        LineTotal AS (Quantity * UnitCost) PERSISTED
    );
END

IF OBJECT_ID('dbo.Sales', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales (
        SaleId INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptNumber NVARCHAR(40) NOT NULL UNIQUE,
        CustomerName NVARCHAR(120) NOT NULL DEFAULT 'Walk-in Customer',
        CustomerPhone NVARCHAR(30) NULL,
        SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
        Subtotal DECIMAL(12, 2) NOT NULL DEFAULT 0,
        DiscountPercent DECIMAL(5, 2) NOT NULL DEFAULT 0,
        DiscountAmount DECIMAL(12, 2) NOT NULL DEFAULT 0,
        NetTotal DECIMAL(12, 2) NOT NULL DEFAULT 0,
        PaymentMethod NVARCHAR(30) NOT NULL DEFAULT 'Cash',
        SoldByUserId INT NULL FOREIGN KEY REFERENCES dbo.Users(UserId)
    );
END

IF OBJECT_ID('dbo.SaleItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleItems (
        SaleItemId INT IDENTITY(1,1) PRIMARY KEY,
        SaleId INT NOT NULL FOREIGN KEY REFERENCES dbo.Sales(SaleId) ON DELETE CASCADE,
        MedicineId INT NOT NULL FOREIGN KEY REFERENCES dbo.Medicines(MedicineId),
        BatchId INT NOT NULL FOREIGN KEY REFERENCES dbo.MedicineBatches(BatchId),
        BatchNumber NVARCHAR(60) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10, 2) NOT NULL,
        LineTotal AS (Quantity * UnitPrice) PERSISTED
    );
END";
            DatabaseHelper.ExecuteNonQuery(schemaSql);
        }

        private static void SeedInitialData()
        {
            int userCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Users"));
            if (userCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, Phone, IsActive) VALUES
('admin', 'admin123', 'Abdullah Bilal Qureshi', 'Admin', '0300-1234567', 1),
('pharmacist', 'pharma123', 'Dr. Ayesha Khan', 'Pharmacist', '0321-7654321', 1),
('staff', 'staff123', 'Hamza Tariq', 'Cashier', '0333-9876543', 1);");
            }

            int catCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Categories"));
            if (catCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.Categories (CategoryName, Description) VALUES
('Analgesics & Antipyretics', 'Pain relief and fever reduction medicines'),
('Antibiotics', 'Bacterial infection treatment'),
('Vitamins & Supplements', 'Nutritional and immunity supplements'),
('Antihistamines', 'Allergy and respiratory symptom relief'),
('Gastrointestinal', 'Acidity, ulcer and digestive care'),
('Cardiovascular', 'Blood pressure and heart care');");
            }

            int supCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Suppliers"));
            if (supCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.Suppliers (CompanyName, ContactPerson, Phone, Email, Address) VALUES
('MedLife Distributors Pvt Ltd', 'Kamran Siddiqui', '051-2233445', 'orders@medlife.pk', 'Plot 14, Industrial Area, Islamabad'),
('PakHealth Pharma Supply', 'Sanaullah Malik', '042-35881290', 'sales@pakhealth.pk', 'Gulberg III, Lahore'),
('Kamra Medical Wholesalers', 'Tariq Mahmood', '057-2610988', 'supply@kamramed.pk', 'GT Road, Kamra Cantt');");
            }

            int medCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Medicines"));
            if (medCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.Medicines (MedicineName, GenericName, CategoryId, Manufacturer, UnitPrice, ReorderLevel, Description) VALUES
('Panadol 500mg', 'Paracetamol', 1, 'GSK Pakistan', 35.00, 50, '10 tablets strip for fever and mild pain'),
('Augmentin 625mg', 'Amoxicillin + Clavulanic Acid', 2, 'GSK Pakistan', 420.00, 25, 'Broad-spectrum antibiotic tablets'),
('Brufen 400mg', 'Ibuprofen', 1, 'Abbott Laboratories', 60.00, 30, 'Anti-inflammatory analgesic'),
('Risek 40mg', 'Omeprazole', 5, 'Getz Pharma', 240.00, 30, 'Proton pump inhibitor capsules'),
('Rigix 10mg', 'Cetirizine', 4, 'AGP Limited', 110.00, 25, 'Non-drowsy allergy relief tablets'),
('Surbex Z', 'Multivitamin + Zinc', 3, 'Abbott Laboratories', 580.00, 20, 'Daily nutritional supplement'),
('Concor 5mg', 'Bisoprolol', 6, 'Merck Pakistan', 310.00, 20, 'Beta-blocker for hypertension');");
            }

            int batchCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.MedicineBatches"));
            if (batchCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.MedicineBatches (MedicineId, SupplierId, BatchNumber, ExpiryDate, Quantity, PurchasePrice, SellingPrice) VALUES
(1, 1, 'PN-2026-A', DATEADD(DAY, 18, CAST(GETDATE() AS DATE)), 45, 25.00, 35.00),
(1, 1, 'PN-2027-B', DATEADD(DAY, 240, CAST(GETDATE() AS DATE)), 180, 26.00, 35.00),
(2, 2, 'AG-2026-01', DATEADD(DAY, 150, CAST(GETDATE() AS DATE)), 40, 340.00, 420.00),
(3, 1, 'BR-2025-EXP', DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), 12, 42.00, 60.00),
(3, 3, 'BR-2027-C', DATEADD(DAY, 300, CAST(GETDATE() AS DATE)), 90, 45.00, 60.00),
(4, 2, 'RS-2026-09', DATEADD(DAY, 22, CAST(GETDATE() AS DATE)), 15, 190.00, 240.00),
(5, 3, 'RG-2027-04', DATEADD(DAY, 210, CAST(GETDATE() AS DATE)), 65, 85.00, 110.00),
(6, 2, 'SZ-2027-11', DATEADD(DAY, 365, CAST(GETDATE() AS DATE)), 10, 470.00, 580.00),
(7, 1, 'CN-2027-02', DATEADD(DAY, 280, CAST(GETDATE() AS DATE)), 55, 250.00, 310.00);");
            }

            int saleCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Sales"));
            if (saleCount == 0)
            {
                DatabaseHelper.ExecuteNonQuery(@"
INSERT INTO dbo.Sales (ReceiptNumber, CustomerName, CustomerPhone, SaleDate, Subtotal, DiscountPercent, DiscountAmount, NetTotal, PaymentMethod, SoldByUserId) VALUES
('INV-20261127-001', 'Ali Raza', '0301-5551122', DATEADD(HOUR, -3, GETDATE()), 455.00, 0, 0, 455.00, 'Cash', 1),
('INV-20261127-002', 'Walk-in Customer', '', DATEADD(HOUR, -1, GETDATE()), 580.00, 5, 29.00, 551.00, 'Card', 3);

INSERT INTO dbo.SaleItems (SaleId, MedicineId, BatchId, BatchNumber, Quantity, UnitPrice) VALUES
(1, 1, 1, 'PN-2026-A', 1, 35.00),
(1, 2, 3, 'AG-2026-01', 1, 420.00),
(2, 6, 8, 'SZ-2027-11', 1, 580.00);");
            }
        }
    }
}
