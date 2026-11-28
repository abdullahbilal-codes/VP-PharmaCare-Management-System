using System;

namespace PharmacyManagementSystem.Models
{
    public class MedicineBatch
    {
        public int BatchId { get; set; }
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int? SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public DateTime ReceivedDate { get; set; }

        public bool IsExpired
        {
            get { return ExpiryDate.Date < DateTime.Today; }
        }

        public bool IsNearExpiry(int daysThreshold = 30)
        {
            return !IsExpired && ExpiryDate.Date <= DateTime.Today.AddDays(daysThreshold);
        }
    }
}
