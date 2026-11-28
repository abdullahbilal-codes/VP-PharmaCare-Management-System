namespace PharmacyManagementSystem.Models
{
    public class Medicine
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; }
        public string GenericName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Manufacturer { get; set; }
        public decimal UnitPrice { get; set; }
        public int ReorderLevel { get; set; }
        public string Description { get; set; }
        public int AvailableStock { get; set; }

        public override string ToString()
        {
            return MedicineName;
        }
    }
}
