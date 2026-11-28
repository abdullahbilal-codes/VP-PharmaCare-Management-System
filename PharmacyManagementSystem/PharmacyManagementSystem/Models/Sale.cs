using System;
using System.Collections.Generic;

namespace PharmacyManagementSystem.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public string ReceiptNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetTotal { get; set; }
        public string PaymentMethod { get; set; }
        public int? SoldByUserId { get; set; }
        public string SoldByName { get; set; }
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();
    }

    public class SaleItem
    {
        public int SaleItemId { get; set; }
        public int SaleId { get; set; }
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public int BatchId { get; set; }
        public string BatchNumber { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return Quantity * UnitPrice; } }
    }
}
