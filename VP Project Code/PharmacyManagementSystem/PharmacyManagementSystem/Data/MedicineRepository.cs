using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    public class MedicineRepository
    {
        public List<Category> GetAllCategories()
        {
            DataTable dt = DatabaseHelper.ExecuteDataTable(
                "SELECT CategoryId, CategoryName, Description FROM dbo.Categories ORDER BY CategoryName;");

            List<Category> list = new List<Category>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Category
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = Convert.ToString(row["CategoryName"]),
                    Description = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"])
                });
            }
            return list;
        }

        public void AddCategory(string name, string description)
        {
            DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO dbo.Categories (CategoryName, Description) VALUES (@Name, @Desc);",
                new SqlParameter("@Name", name.Trim()),
                new SqlParameter("@Desc", (object)description ?? DBNull.Value));
        }

        public void UpdateCategory(int categoryId, string name, string description)
        {
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE dbo.Categories SET CategoryName = @Name, Description = @Desc WHERE CategoryId = @Id;",
                new SqlParameter("@Id", categoryId),
                new SqlParameter("@Name", name.Trim()),
                new SqlParameter("@Desc", (object)description ?? DBNull.Value));
        }

        public void DeleteCategory(int categoryId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Categories WHERE CategoryId = @Id;",
                new SqlParameter("@Id", categoryId));
        }

        public List<Medicine> GetAllMedicines(string search = "", int? categoryId = null)
        {
            string sql = @"
SELECT m.MedicineId, m.MedicineName, m.GenericName, m.CategoryId, c.CategoryName,
       m.Manufacturer, m.UnitPrice, m.ReorderLevel, m.Description,
       ISNULL((SELECT SUM(b.Quantity)
               FROM dbo.MedicineBatches b
               WHERE b.MedicineId = m.MedicineId AND b.ExpiryDate >= CAST(GETDATE() AS DATE)), 0) AS AvailableStock
FROM dbo.Medicines m
INNER JOIN dbo.Categories c ON m.CategoryId = c.CategoryId
WHERE (@Search = '' OR m.MedicineName LIKE @Like OR m.GenericName LIKE @Like OR c.CategoryName LIKE @Like)
  AND (@CategoryId IS NULL OR m.CategoryId = @CategoryId)
ORDER BY m.MedicineName;";

            string s = (search ?? string.Empty).Trim();
            DataTable dt = DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@Search", s),
                new SqlParameter("@Like", "%" + s + "%"),
                new SqlParameter("@CategoryId", (object)categoryId ?? DBNull.Value));

            List<Medicine> list = new List<Medicine>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Medicine
                {
                    MedicineId = Convert.ToInt32(row["MedicineId"]),
                    MedicineName = Convert.ToString(row["MedicineName"]),
                    GenericName = row["GenericName"] == DBNull.Value ? string.Empty : Convert.ToString(row["GenericName"]),
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = Convert.ToString(row["CategoryName"]),
                    Manufacturer = row["Manufacturer"] == DBNull.Value ? string.Empty : Convert.ToString(row["Manufacturer"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                    ReorderLevel = Convert.ToInt32(row["ReorderLevel"]),
                    Description = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]),
                    AvailableStock = Convert.ToInt32(row["AvailableStock"])
                });
            }
            return list;
        }

        public void AddMedicine(Medicine med)
        {
            string sql = @"
INSERT INTO dbo.Medicines (MedicineName, GenericName, CategoryId, Manufacturer, UnitPrice, ReorderLevel, Description)
VALUES (@MedicineName, @GenericName, @CategoryId, @Manufacturer, @UnitPrice, @ReorderLevel, @Description);";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MedicineName", med.MedicineName.Trim()),
                new SqlParameter("@GenericName", (object)med.GenericName ?? DBNull.Value),
                new SqlParameter("@CategoryId", med.CategoryId),
                new SqlParameter("@Manufacturer", (object)med.Manufacturer ?? DBNull.Value),
                new SqlParameter("@UnitPrice", med.UnitPrice),
                new SqlParameter("@ReorderLevel", med.ReorderLevel),
                new SqlParameter("@Description", (object)med.Description ?? DBNull.Value));
        }

        public void UpdateMedicine(Medicine med)
        {
            string sql = @"
UPDATE dbo.Medicines
SET MedicineName = @MedicineName,
    GenericName = @GenericName,
    CategoryId = @CategoryId,
    Manufacturer = @Manufacturer,
    UnitPrice = @UnitPrice,
    ReorderLevel = @ReorderLevel,
    Description = @Description
WHERE MedicineId = @MedicineId;";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MedicineId", med.MedicineId),
                new SqlParameter("@MedicineName", med.MedicineName.Trim()),
                new SqlParameter("@GenericName", (object)med.GenericName ?? DBNull.Value),
                new SqlParameter("@CategoryId", med.CategoryId),
                new SqlParameter("@Manufacturer", (object)med.Manufacturer ?? DBNull.Value),
                new SqlParameter("@UnitPrice", med.UnitPrice),
                new SqlParameter("@ReorderLevel", med.ReorderLevel),
                new SqlParameter("@Description", (object)med.Description ?? DBNull.Value));
        }

        public void DeleteMedicine(int medicineId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Medicines WHERE MedicineId = @Id;",
                new SqlParameter("@Id", medicineId));
        }

        public List<MedicineBatch> GetBatches(string filterMode = "All", string search = "", int nearExpiryDays = 30)
        {
            string sql = @"
SELECT b.BatchId, b.MedicineId, m.MedicineName, b.SupplierId, ISNULL(s.CompanyName, '-') AS SupplierName,
       b.BatchNumber, b.ExpiryDate, b.Quantity, b.PurchasePrice, b.SellingPrice, b.ReceivedDate
FROM dbo.MedicineBatches b
INNER JOIN dbo.Medicines m ON b.MedicineId = m.MedicineId
LEFT JOIN dbo.Suppliers s ON b.SupplierId = s.SupplierId
WHERE (@Search = '' OR m.MedicineName LIKE @Like OR b.BatchNumber LIKE @Like)
  AND (
      @Filter = 'All'
      OR (@Filter = 'Available' AND b.Quantity > 0 AND b.ExpiryDate >= CAST(GETDATE() AS DATE))
      OR (@Filter = 'Expired' AND b.ExpiryDate < CAST(GETDATE() AS DATE) AND b.Quantity > 0)
      OR (@Filter = 'NearExpiry' AND b.ExpiryDate >= CAST(GETDATE() AS DATE) AND b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE)) AND b.Quantity > 0)
      OR (@Filter = 'LowStock' AND b.Quantity > 0 AND b.Quantity <= m.ReorderLevel)
  )
ORDER BY b.ExpiryDate ASC;";

            string s = (search ?? string.Empty).Trim();
            DataTable dt = DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@Filter", filterMode ?? "All"),
                new SqlParameter("@Search", s),
                new SqlParameter("@Like", "%" + s + "%"),
                new SqlParameter("@Days", nearExpiryDays));

            List<MedicineBatch> list = new List<MedicineBatch>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new MedicineBatch
                {
                    BatchId = Convert.ToInt32(row["BatchId"]),
                    MedicineId = Convert.ToInt32(row["MedicineId"]),
                    MedicineName = Convert.ToString(row["MedicineName"]),
                    SupplierId = row["SupplierId"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["SupplierId"]),
                    SupplierName = Convert.ToString(row["SupplierName"]),
                    BatchNumber = Convert.ToString(row["BatchNumber"]),
                    ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    PurchasePrice = Convert.ToDecimal(row["PurchasePrice"]),
                    SellingPrice = Convert.ToDecimal(row["SellingPrice"]),
                    ReceivedDate = Convert.ToDateTime(row["ReceivedDate"])
                });
            }
            return list;
        }

        public void AddOrUpdateBatch(MedicineBatch batch)
        {
            string sql = @"
IF EXISTS (SELECT 1 FROM dbo.MedicineBatches WHERE BatchId = @BatchId)
BEGIN
    UPDATE dbo.MedicineBatches
    SET MedicineId = @MedicineId,
        SupplierId = @SupplierId,
        BatchNumber = @BatchNumber,
        ExpiryDate = @ExpiryDate,
        Quantity = @Quantity,
        PurchasePrice = @PurchasePrice,
        SellingPrice = @SellingPrice
    WHERE BatchId = @BatchId;
END
ELSE
BEGIN
    INSERT INTO dbo.MedicineBatches (MedicineId, SupplierId, BatchNumber, ExpiryDate, Quantity, PurchasePrice, SellingPrice)
    VALUES (@MedicineId, @SupplierId, @BatchNumber, @ExpiryDate, @Quantity, @PurchasePrice, @SellingPrice);
END";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@BatchId", batch.BatchId),
                new SqlParameter("@MedicineId", batch.MedicineId),
                new SqlParameter("@SupplierId", (object)batch.SupplierId ?? DBNull.Value),
                new SqlParameter("@BatchNumber", batch.BatchNumber.Trim()),
                new SqlParameter("@ExpiryDate", batch.ExpiryDate.Date),
                new SqlParameter("@Quantity", batch.Quantity),
                new SqlParameter("@PurchasePrice", batch.PurchasePrice),
                new SqlParameter("@SellingPrice", batch.SellingPrice));
        }

        public DataTable GetLowStockMedicines()
        {
            string sql = @"
SELECT m.MedicineId, m.MedicineName, m.GenericName, c.CategoryName, m.ReorderLevel,
       ISNULL((SELECT SUM(b.Quantity)
               FROM dbo.MedicineBatches b
               WHERE b.MedicineId = m.MedicineId AND b.ExpiryDate >= CAST(GETDATE() AS DATE)), 0) AS AvailableStock
FROM dbo.Medicines m
INNER JOIN dbo.Categories c ON m.CategoryId = c.CategoryId
WHERE ISNULL((SELECT SUM(b.Quantity)
              FROM dbo.MedicineBatches b
              WHERE b.MedicineId = m.MedicineId AND b.ExpiryDate >= CAST(GETDATE() AS DATE)), 0) <= m.ReorderLevel
ORDER BY AvailableStock ASC;";

            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public DataTable GetNearExpiryBatches(int daysThreshold = 30)
        {
            string sql = @"
SELECT b.BatchId, m.MedicineName, b.BatchNumber, b.ExpiryDate,
       DATEDIFF(DAY, CAST(GETDATE() AS DATE), b.ExpiryDate) AS DaysRemaining,
       b.Quantity, b.SellingPrice
FROM dbo.MedicineBatches b
INNER JOIN dbo.Medicines m ON b.MedicineId = m.MedicineId
WHERE b.Quantity > 0
  AND b.ExpiryDate >= CAST(GETDATE() AS DATE)
  AND b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE))
ORDER BY b.ExpiryDate ASC;";

            return DatabaseHelper.ExecuteDataTable(sql, new SqlParameter("@Days", daysThreshold));
        }

        public DataTable GetExpiredBatches()
        {
            string sql = @"
SELECT b.BatchId, m.MedicineName, b.BatchNumber, b.ExpiryDate,
       ABS(DATEDIFF(DAY, CAST(GETDATE() AS DATE), b.ExpiryDate)) AS DaysExpired,
       b.Quantity, b.PurchasePrice
FROM dbo.MedicineBatches b
INNER JOIN dbo.Medicines m ON b.MedicineId = m.MedicineId
WHERE b.Quantity > 0
  AND b.ExpiryDate < CAST(GETDATE() AS DATE)
ORDER BY b.ExpiryDate ASC;";

            return DatabaseHelper.ExecuteDataTable(sql);
        }
    }
}
