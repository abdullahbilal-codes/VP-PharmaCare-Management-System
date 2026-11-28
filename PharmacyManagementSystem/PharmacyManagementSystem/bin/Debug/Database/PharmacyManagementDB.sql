-- ============================================================================
-- Pharmacy & Medical Store Management System (CS-284L)
-- SQL Server Database Schema & Seed Script
-- ============================================================================

IF DB_ID('PharmacyManagementDB') IS NULL
BEGIN
    CREATE DATABASE PharmacyManagementDB;
END
GO

USE PharmacyManagementDB;
GO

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
GO

IF OBJECT_ID('dbo.Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(250) NULL
    );
END
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
GO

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
END
GO
