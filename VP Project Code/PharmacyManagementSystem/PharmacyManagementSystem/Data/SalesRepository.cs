using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    public class SalesRepository
    {
        public string GenerateReceiptNumber()
        {
            string prefix = "INV-" + DateTime.Now.ToString("yyyyMMdd") + "-";
            object countObj = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) + 1 FROM dbo.Sales WHERE ReceiptNumber LIKE @Prefix;",
                new SqlParameter("@Prefix", prefix + "%"));
            int nextSeq = Convert.ToInt32(countObj);
            return prefix + nextSeq.ToString("D3");
        }

        /// <summary>
        /// Allocates non-expired batches for a requested quantity using FEFO (First-Expired, First-Out).
        /// </summary>
        public List<SaleItem> AllocateFefoBatches(int medicineId, string medicineName, int requestedQuantity, decimal fallbackPrice)
        {
            string sql = @"
SELECT BatchId, BatchNumber, ExpiryDate, Quantity, SellingPrice
FROM dbo.MedicineBatches
WHERE MedicineId = @MedicineId
  AND Quantity > 0
  AND ExpiryDate >= CAST(GETDATE() AS DATE)
ORDER BY ExpiryDate ASC, BatchId ASC;";

            DataTable dt = DatabaseHelper.ExecuteDataTable(sql, new SqlParameter("@MedicineId", medicineId));

            int totalAvailable = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalAvailable += Convert.ToInt32(row["Quantity"]);
            }

            if (totalAvailable < requestedQuantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient non-expired stock for {medicineName}. Available: {totalAvailable}, Requested: {requestedQuantity}.");
            }

            List<SaleItem> allocations = new List<SaleItem>();
            int remaining = requestedQuantity;

            foreach (DataRow row in dt.Rows)
            {
                if (remaining <= 0) break;

                int batchQty = Convert.ToInt32(row["Quantity"]);
                int takeQty = Math.Min(remaining, batchQty);
                decimal price = Convert.ToDecimal(row["SellingPrice"]);
                if (price <= 0) price = fallbackPrice;

                allocations.Add(new SaleItem
                {
                    MedicineId = medicineId,
                    MedicineName = medicineName,
                    BatchId = Convert.ToInt32(row["BatchId"]),
                    BatchNumber = Convert.ToString(row["BatchNumber"]),
                    ExpiryDate = Convert.ToDateTime(row["ExpiryDate"]),
                    Quantity = takeQty,
                    UnitPrice = price
                });

                remaining -= takeQty;
            }

            return allocations;
        }

        public int CompleteSale(Sale sale)
        {
            using (SqlConnection conn = DatabaseHelper.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string insertSaleSql = @"
INSERT INTO dbo.Sales (ReceiptNumber, CustomerName, CustomerPhone, SaleDate, Subtotal, DiscountPercent, DiscountAmount, NetTotal, PaymentMethod, SoldByUserId)
OUTPUT INSERTED.SaleId
VALUES (@ReceiptNumber, @CustomerName, @CustomerPhone, @SaleDate, @Subtotal, @DiscountPercent, @DiscountAmount, @NetTotal, @PaymentMethod, @SoldByUserId);";

                        int saleId;
                        using (SqlCommand cmd = new SqlCommand(insertSaleSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ReceiptNumber", sale.ReceiptNumber);
                            cmd.Parameters.AddWithValue("@CustomerName", string.IsNullOrWhiteSpace(sale.CustomerName) ? "Walk-in Customer" : sale.CustomerName.Trim());
                            cmd.Parameters.AddWithValue("@CustomerPhone", (object)sale.CustomerPhone ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@SaleDate", sale.SaleDate);
                            cmd.Parameters.AddWithValue("@Subtotal", sale.Subtotal);
                            cmd.Parameters.AddWithValue("@DiscountPercent", sale.DiscountPercent);
                            cmd.Parameters.AddWithValue("@DiscountAmount", sale.DiscountAmount);
                            cmd.Parameters.AddWithValue("@NetTotal", sale.NetTotal);
                            cmd.Parameters.AddWithValue("@PaymentMethod", sale.PaymentMethod);
                            cmd.Parameters.AddWithValue("@SoldByUserId", (object)sale.SoldByUserId ?? DBNull.Value);
                            saleId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (SaleItem item in sale.Items)
                        {
                            // Deduct stock safely inside transaction (only non-expired with enough quantity)
                            string deductSql = @"
UPDATE dbo.MedicineBatches
SET Quantity = Quantity - @Qty
WHERE BatchId = @BatchId
  AND Quantity >= @Qty
  AND ExpiryDate >= CAST(GETDATE() AS DATE);";

                            using (SqlCommand deductCmd = new SqlCommand(deductSql, conn, tx))
                            {
                                deductCmd.Parameters.AddWithValue("@BatchId", item.BatchId);
                                deductCmd.Parameters.AddWithValue("@Qty", item.Quantity);
                                int affected = deductCmd.ExecuteNonQuery();
                                if (affected == 0)
                                {
                                    throw new InvalidOperationException(
                                        $"Batch {item.BatchNumber} for {item.MedicineName} no longer has sufficient non-expired quantity.");
                                }
                            }

                            string insertItemSql = @"
INSERT INTO dbo.SaleItems (SaleId, MedicineId, BatchId, BatchNumber, Quantity, UnitPrice)
VALUES (@SaleId, @MedicineId, @BatchId, @BatchNumber, @Quantity, @UnitPrice);";

                            using (SqlCommand itemCmd = new SqlCommand(insertItemSql, conn, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@SaleId", saleId);
                                itemCmd.Parameters.AddWithValue("@MedicineId", item.MedicineId);
                                itemCmd.Parameters.AddWithValue("@BatchId", item.BatchId);
                                itemCmd.Parameters.AddWithValue("@BatchNumber", item.BatchNumber);
                                itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                itemCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        sale.SaleId = saleId;
                        return saleId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public Sale GetSaleWithItems(int saleId)
        {
            string saleSql = @"
SELECT s.SaleId, s.ReceiptNumber, s.CustomerName, s.CustomerPhone, s.SaleDate,
       s.Subtotal, s.DiscountPercent, s.DiscountAmount, s.NetTotal, s.PaymentMethod,
       s.SoldByUserId, ISNULL(u.FullName, 'Staff') AS SoldByName
FROM dbo.Sales s
LEFT JOIN dbo.Users u ON s.SoldByUserId = u.UserId
WHERE s.SaleId = @SaleId;";

            DataTable saleDt = DatabaseHelper.ExecuteDataTable(saleSql, new SqlParameter("@SaleId", saleId));
            if (saleDt.Rows.Count == 0) return null;

            DataRow r = saleDt.Rows[0];
            Sale sale = new Sale
            {
                SaleId = Convert.ToInt32(r["SaleId"]),
                ReceiptNumber = Convert.ToString(r["ReceiptNumber"]),
                CustomerName = Convert.ToString(r["CustomerName"]),
                CustomerPhone = r["CustomerPhone"] == DBNull.Value ? string.Empty : Convert.ToString(r["CustomerPhone"]),
                SaleDate = Convert.ToDateTime(r["SaleDate"]),
                Subtotal = Convert.ToDecimal(r["Subtotal"]),
                DiscountPercent = Convert.ToDecimal(r["DiscountPercent"]),
                DiscountAmount = Convert.ToDecimal(r["DiscountAmount"]),
                NetTotal = Convert.ToDecimal(r["NetTotal"]),
                PaymentMethod = Convert.ToString(r["PaymentMethod"]),
                SoldByUserId = r["SoldByUserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["SoldByUserId"]),
                SoldByName = Convert.ToString(r["SoldByName"])
            };

            string itemsSql = @"
SELECT si.SaleItemId, si.SaleId, si.MedicineId, m.MedicineName, si.BatchId, si.BatchNumber, si.Quantity, si.UnitPrice
FROM dbo.SaleItems si
INNER JOIN dbo.Medicines m ON si.MedicineId = m.MedicineId
WHERE si.SaleId = @SaleId;";

            DataTable itemsDt = DatabaseHelper.ExecuteDataTable(itemsSql, new SqlParameter("@SaleId", saleId));
            foreach (DataRow ir in itemsDt.Rows)
            {
                sale.Items.Add(new SaleItem
                {
                    SaleItemId = Convert.ToInt32(ir["SaleItemId"]),
                    SaleId = Convert.ToInt32(ir["SaleId"]),
                    MedicineId = Convert.ToInt32(ir["MedicineId"]),
                    MedicineName = Convert.ToString(ir["MedicineName"]),
                    BatchId = Convert.ToInt32(ir["BatchId"]),
                    BatchNumber = Convert.ToString(ir["BatchNumber"]),
                    Quantity = Convert.ToInt32(ir["Quantity"]),
                    UnitPrice = Convert.ToDecimal(ir["UnitPrice"])
                });
            }

            return sale;
        }

        public DataTable GetSalesReport(DateTime fromDate, DateTime toDate)
        {
            string sql = @"
SELECT s.SaleId, s.ReceiptNumber, s.SaleDate, s.CustomerName, s.PaymentMethod,
       (SELECT ISNULL(SUM(si.Quantity), 0) FROM dbo.SaleItems si WHERE si.SaleId = s.SaleId) AS ItemsSold,
       s.Subtotal, s.DiscountAmount, s.NetTotal, ISNULL(u.FullName, 'Staff') AS Cashier
FROM dbo.Sales s
LEFT JOIN dbo.Users u ON s.SoldByUserId = u.UserId
WHERE s.SaleDate >= @FromDate AND s.SaleDate < DATEADD(DAY, 1, @ToDate)
ORDER BY s.SaleDate DESC;";

            return DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@FromDate", fromDate.Date),
                new SqlParameter("@ToDate", toDate.Date));
        }

        public DataTable GetTopSellingMedicines(DateTime fromDate, DateTime toDate)
        {
            string sql = @"
SELECT TOP 15 m.MedicineName, m.GenericName,
       SUM(si.Quantity) AS TotalUnitsSold,
       SUM(si.LineTotal) AS TotalRevenue
FROM dbo.SaleItems si
INNER JOIN dbo.Sales s ON si.SaleId = s.SaleId
INNER JOIN dbo.Medicines m ON si.MedicineId = m.MedicineId
WHERE s.SaleDate >= @FromDate AND s.SaleDate < DATEADD(DAY, 1, @ToDate)
GROUP BY m.MedicineName, m.GenericName
ORDER BY TotalUnitsSold DESC;";

            return DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@FromDate", fromDate.Date),
                new SqlParameter("@ToDate", toDate.Date));
        }

        public DataRow GetDashboardSummary()
        {
            string sql = @"
SELECT
    (SELECT COUNT(*) FROM dbo.Medicines) AS TotalMedicines,
    (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.MedicineBatches WHERE ExpiryDate >= CAST(GETDATE() AS DATE)) AS TotalAvailableUnits,
    (SELECT COUNT(*) FROM dbo.Medicines m WHERE ISNULL((SELECT SUM(b.Quantity) FROM dbo.MedicineBatches b WHERE b.MedicineId = m.MedicineId AND b.ExpiryDate >= CAST(GETDATE() AS DATE)), 0) <= m.ReorderLevel) AS LowStockCount,
    (SELECT COUNT(*) FROM dbo.MedicineBatches WHERE Quantity > 0 AND ExpiryDate >= CAST(GETDATE() AS DATE) AND ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))) AS NearExpiryCount,
    (SELECT COUNT(*) FROM dbo.MedicineBatches WHERE Quantity > 0 AND ExpiryDate < CAST(GETDATE() AS DATE)) AS ExpiredCount,
    (SELECT ISNULL(SUM(NetTotal), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)) AS TodaySales;";

            DataTable dt = DatabaseHelper.ExecuteDataTable(sql);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}
