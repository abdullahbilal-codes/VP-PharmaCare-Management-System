using System;
using System.Data;
using System.Data.SqlClient;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    public class PurchaseRepository
    {
        public int RecordPurchase(Purchase purchase)
        {
            using (SqlConnection conn = DatabaseHelper.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string insertPurchaseSql = @"
INSERT INTO dbo.Purchases (SupplierId, InvoiceNumber, PurchaseDate, TotalAmount, CreatedByUserId, Notes)
OUTPUT INSERTED.PurchaseId
VALUES (@SupplierId, @InvoiceNumber, @PurchaseDate, @TotalAmount, @CreatedByUserId, @Notes);";

                        int purchaseId;
                        using (SqlCommand cmd = new SqlCommand(insertPurchaseSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@SupplierId", purchase.SupplierId);
                            cmd.Parameters.AddWithValue("@InvoiceNumber", purchase.InvoiceNumber.Trim());
                            cmd.Parameters.AddWithValue("@PurchaseDate", purchase.PurchaseDate);
                            cmd.Parameters.AddWithValue("@TotalAmount", purchase.TotalAmount);
                            cmd.Parameters.AddWithValue("@CreatedByUserId", (object)purchase.CreatedByUserId ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Notes", (object)purchase.Notes ?? DBNull.Value);
                            purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (PurchaseItem item in purchase.Items)
                        {
                            string insertItemSql = @"
INSERT INTO dbo.PurchaseItems (PurchaseId, MedicineId, BatchNumber, ExpiryDate, Quantity, UnitCost, SellingPrice)
VALUES (@PurchaseId, @MedicineId, @BatchNumber, @ExpiryDate, @Quantity, @UnitCost, @SellingPrice);";

                            using (SqlCommand itemCmd = new SqlCommand(insertItemSql, conn, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@PurchaseId", purchaseId);
                                itemCmd.Parameters.AddWithValue("@MedicineId", item.MedicineId);
                                itemCmd.Parameters.AddWithValue("@BatchNumber", item.BatchNumber.Trim());
                                itemCmd.Parameters.AddWithValue("@ExpiryDate", item.ExpiryDate.Date);
                                itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                itemCmd.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                                itemCmd.Parameters.AddWithValue("@SellingPrice", item.SellingPrice);
                                itemCmd.ExecuteNonQuery();
                            }

                            // Upsert batch and automatically increase stock
                            string upsertBatchSql = @"
IF EXISTS (SELECT 1 FROM dbo.MedicineBatches WHERE MedicineId = @MedicineId AND BatchNumber = @BatchNumber)
BEGIN
    UPDATE dbo.MedicineBatches
    SET Quantity = Quantity + @Quantity,
        SupplierId = @SupplierId,
        ExpiryDate = @ExpiryDate,
        PurchasePrice = @UnitCost,
        SellingPrice = @SellingPrice,
        ReceivedDate = CAST(GETDATE() AS DATE)
    WHERE MedicineId = @MedicineId AND BatchNumber = @BatchNumber;
END
ELSE
BEGIN
    INSERT INTO dbo.MedicineBatches (MedicineId, SupplierId, BatchNumber, ExpiryDate, Quantity, PurchasePrice, SellingPrice)
    VALUES (@MedicineId, @SupplierId, @BatchNumber, @ExpiryDate, @Quantity, @UnitCost, @SellingPrice);
END";
                            using (SqlCommand batchCmd = new SqlCommand(upsertBatchSql, conn, tx))
                            {
                                batchCmd.Parameters.AddWithValue("@MedicineId", item.MedicineId);
                                batchCmd.Parameters.AddWithValue("@SupplierId", purchase.SupplierId);
                                batchCmd.Parameters.AddWithValue("@BatchNumber", item.BatchNumber.Trim());
                                batchCmd.Parameters.AddWithValue("@ExpiryDate", item.ExpiryDate.Date);
                                batchCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                batchCmd.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                                batchCmd.Parameters.AddWithValue("@SellingPrice", item.SellingPrice);
                                batchCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return purchaseId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GetPurchaseHistory()
        {
            string sql = @"
SELECT p.PurchaseId, p.InvoiceNumber, s.CompanyName AS Supplier, p.PurchaseDate,
       p.TotalAmount, ISNULL(u.FullName, 'System') AS RecordedBy, p.Notes
FROM dbo.Purchases p
INNER JOIN dbo.Suppliers s ON p.SupplierId = s.SupplierId
LEFT JOIN dbo.Users u ON p.CreatedByUserId = u.UserId
ORDER BY p.PurchaseDate DESC, p.PurchaseId DESC;";

            return DatabaseHelper.ExecuteDataTable(sql);
        }

        public DataTable GetPurchaseItems(int purchaseId)
        {
            string sql = @"
SELECT pi.PurchaseItemId, m.MedicineName, pi.BatchNumber, pi.ExpiryDate,
       pi.Quantity, pi.UnitCost, pi.SellingPrice, pi.LineTotal
FROM dbo.PurchaseItems pi
INNER JOIN dbo.Medicines m ON pi.MedicineId = m.MedicineId
WHERE pi.PurchaseId = @PurchaseId;";

            return DatabaseHelper.ExecuteDataTable(sql, new SqlParameter("@PurchaseId", purchaseId));
        }
    }
}
