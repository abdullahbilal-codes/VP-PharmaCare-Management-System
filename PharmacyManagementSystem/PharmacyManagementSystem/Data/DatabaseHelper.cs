using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PharmacyManagementSystem.Data
{
    public static class DatabaseHelper
    {
        private static string _customConnectionString;

        public static string ConnectionString
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_customConnectionString))
                {
                    return _customConnectionString;
                }

                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["PharmacyDB"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    return setting.ConnectionString;
                }

                return @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PharmacyManagementDB;Integrated Security=True;Connect Timeout=15;";
            }
            set
            {
                _customConnectionString = value;
            }
        }

        public static string GetMasterConnectionString(string targetConnectionString = null)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(targetConnectionString ?? ConnectionString);
            builder.InitialCatalog = "master";
            return builder.ConnectionString;
        }

        public static string GetDatabaseName()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
            return string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "PharmacyManagementDB" : builder.InitialCatalog;
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(string connectionString, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection conn = new SqlConnection(GetMasterConnectionString(connectionString)))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteDataTable(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
