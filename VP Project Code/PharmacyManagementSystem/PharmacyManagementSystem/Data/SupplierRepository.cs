using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    public class SupplierRepository
    {
        public List<Supplier> GetAllSuppliers(string search = "")
        {
            string sql = @"
SELECT SupplierId, CompanyName, ContactPerson, Phone, Email, Address, IsActive
FROM dbo.Suppliers
WHERE (@Search = '' OR CompanyName LIKE @Like OR ContactPerson LIKE @Like OR Phone LIKE @Like)
ORDER BY CompanyName;";

            string s = (search ?? string.Empty).Trim();
            DataTable dt = DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@Search", s),
                new SqlParameter("@Like", "%" + s + "%"));

            List<Supplier> list = new List<Supplier>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Supplier
                {
                    SupplierId = Convert.ToInt32(row["SupplierId"]),
                    CompanyName = Convert.ToString(row["CompanyName"]),
                    ContactPerson = Convert.ToString(row["ContactPerson"]),
                    Phone = Convert.ToString(row["Phone"]),
                    Email = Convert.ToString(row["Email"]),
                    Address = Convert.ToString(row["Address"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }

        public void AddSupplier(Supplier supplier)
        {
            string sql = @"
INSERT INTO dbo.Suppliers (CompanyName, ContactPerson, Phone, Email, Address, IsActive)
VALUES (@CompanyName, @ContactPerson, @Phone, @Email, @Address, @IsActive);";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@CompanyName", supplier.CompanyName.Trim()),
                new SqlParameter("@ContactPerson", (object)supplier.ContactPerson ?? DBNull.Value),
                new SqlParameter("@Phone", supplier.Phone.Trim()),
                new SqlParameter("@Email", (object)supplier.Email ?? DBNull.Value),
                new SqlParameter("@Address", (object)supplier.Address ?? DBNull.Value),
                new SqlParameter("@IsActive", supplier.IsActive));
        }

        public void UpdateSupplier(Supplier supplier)
        {
            string sql = @"
UPDATE dbo.Suppliers
SET CompanyName = @CompanyName,
    ContactPerson = @ContactPerson,
    Phone = @Phone,
    Email = @Email,
    Address = @Address,
    IsActive = @IsActive
WHERE SupplierId = @SupplierId;";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@SupplierId", supplier.SupplierId),
                new SqlParameter("@CompanyName", supplier.CompanyName.Trim()),
                new SqlParameter("@ContactPerson", (object)supplier.ContactPerson ?? DBNull.Value),
                new SqlParameter("@Phone", supplier.Phone.Trim()),
                new SqlParameter("@Email", (object)supplier.Email ?? DBNull.Value),
                new SqlParameter("@Address", (object)supplier.Address ?? DBNull.Value),
                new SqlParameter("@IsActive", supplier.IsActive));
        }

        public void DeleteSupplier(int supplierId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Suppliers WHERE SupplierId = @SupplierId;",
                new SqlParameter("@SupplierId", supplierId));
        }
    }
}
