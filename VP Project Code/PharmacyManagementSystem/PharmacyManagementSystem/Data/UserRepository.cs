using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Data
{
    public class UserRepository
    {
        public User Authenticate(string username, string password)
        {
            string sql = @"
SELECT UserId, Username, PasswordHash, FullName, Role, Phone, IsActive, CreatedAt
FROM dbo.Users
WHERE Username = @Username AND PasswordHash = @Password AND IsActive = 1;";

            DataTable dt = DatabaseHelper.ExecuteDataTable(sql,
                new SqlParameter("@Username", username.Trim()),
                new SqlParameter("@Password", password));

            if (dt.Rows.Count == 0) return null;

            return MapRow(dt.Rows[0]);
        }

        public List<User> GetAllUsers()
        {
            string sql = @"
SELECT UserId, Username, PasswordHash, FullName, Role, Phone, IsActive, CreatedAt
FROM dbo.Users
ORDER BY UserId;";

            DataTable dt = DatabaseHelper.ExecuteDataTable(sql);
            List<User> list = new List<User>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRow(row));
            }
            return list;
        }

        public void AddUser(User user)
        {
            string sql = @"
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, Phone, IsActive)
VALUES (@Username, @PasswordHash, @FullName, @Role, @Phone, @IsActive);";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@Phone", (object)user.Phone ?? DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive));
        }

        public void UpdateUser(User user)
        {
            string sql = @"
UPDATE dbo.Users
SET Username = @Username,
    PasswordHash = @PasswordHash,
    FullName = @FullName,
    Role = @Role,
    Phone = @Phone,
    IsActive = @IsActive
WHERE UserId = @UserId;";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@UserId", user.UserId),
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@Phone", (object)user.Phone ?? DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive));
        }

        public void DeleteUser(int userId)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Users WHERE UserId = @UserId;",
                new SqlParameter("@UserId", userId));
        }

        private static User MapRow(DataRow r)
        {
            return new User
            {
                UserId = Convert.ToInt32(r["UserId"]),
                Username = Convert.ToString(r["Username"]),
                PasswordHash = Convert.ToString(r["PasswordHash"]),
                FullName = Convert.ToString(r["FullName"]),
                Role = Convert.ToString(r["Role"]),
                Phone = r["Phone"] == DBNull.Value ? string.Empty : Convert.ToString(r["Phone"]),
                IsActive = Convert.ToBoolean(r["IsActive"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
