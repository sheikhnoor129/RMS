using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Services
{
    public class TenantService : ITenantService
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["RentalDB"].ConnectionString;

        public List<Tenant> GetAll()
        {
            try
            {
                var list = new List<Tenant>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Tenants ORDER BY FullName";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapTenant(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error fetching tenants from the database: " + ex.Message, ex);
            }
        }

        public Tenant GetById(string id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Tenants WHERE TenantId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapTenant(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Error retrieving tenant details for ID '{id}': " + ex.Message, ex);
            }
        }

        public void Add(Tenant tenant)
        {
            try
            {
                if (string.IsNullOrEmpty(tenant.TenantId))
                {
                    tenant.TenantId = Guid.NewGuid().ToString();
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"INSERT INTO Tenants (TenantId, FullName, Email, Phone, CNIC, Address, EmergencyContact) 
                                   VALUES (@Id, @FullName, @Email, @Phone, @CNIC, @Address, @EmergencyContact)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = tenant.TenantId;
                        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = tenant.FullName ?? "";
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = tenant.Email ?? "";
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = tenant.Phone ?? "";
                        cmd.Parameters.Add("@CNIC", SqlDbType.NVarChar, 20).Value = tenant.CNIC ?? "";
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = (object)tenant.Address ?? DBNull.Value;
                        cmd.Parameters.Add("@EmergencyContact", SqlDbType.NVarChar, 100).Value = (object)tenant.EmergencyContact ?? DBNull.Value;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error saving new tenant: " + ex.Message, ex);
            }
        }

        public void Update(Tenant tenant)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"UPDATE Tenants 
                                   SET FullName = @FullName, Email = @Email, Phone = @Phone, 
                                       CNIC = @CNIC, Address = @Address, EmergencyContact = @EmergencyContact 
                                   WHERE TenantId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = tenant.TenantId;
                        cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = tenant.FullName ?? "";
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = tenant.Email ?? "";
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = tenant.Phone ?? "";
                        cmd.Parameters.Add("@CNIC", SqlDbType.NVarChar, 20).Value = tenant.CNIC ?? "";
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = (object)tenant.Address ?? DBNull.Value;
                        cmd.Parameters.Add("@EmergencyContact", SqlDbType.NVarChar, 100).Value = (object)tenant.EmergencyContact ?? DBNull.Value;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Error updating tenant '{tenant.FullName}': " + ex.Message, ex);
            }
        }

        public void Delete(string id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "DELETE FROM Tenants WHERE TenantId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error deleting tenant from database: " + ex.Message, ex);
            }
        }

        public async Task<List<Tenant>> GetAllAsync()
        {
            return await Task.Run(() => GetAll());
        }

        public List<Tenant> Search(string keyword, string searchField)
        {
            try
            {
                var list = new List<Tenant>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"SELECT * FROM Tenants 
                                   WHERE (@Keyword = '') OR 
                                         (@SearchField = 'All' AND (FullName LIKE '%' + @Keyword + '%' OR Email LIKE '%' + @Keyword + '%' OR Phone LIKE '%' + @Keyword + '%' OR CNIC LIKE '%' + @Keyword + '%')) OR
                                         (@SearchField = 'FullName' AND FullName LIKE '%' + @Keyword + '%') OR
                                         (@SearchField = 'Email' AND Email LIKE '%' + @Keyword + '%') OR
                                         (@SearchField = 'Phone' AND Phone LIKE '%' + @Keyword + '%') OR
                                         (@SearchField = 'CNIC' AND CNIC LIKE '%' + @Keyword + '%')
                                   ORDER BY FullName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = keyword ?? "";
                        cmd.Parameters.Add("@SearchField", SqlDbType.NVarChar, 50).Value = 
                            string.IsNullOrEmpty(searchField) ? "All" : searchField;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapTenant(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error filtering tenants: " + ex.Message, ex);
            }
        }

        private Tenant MapTenant(SqlDataReader reader)
        {
            return new Tenant
            {
                TenantId = reader["TenantId"].ToString(),
                FullName = reader["FullName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString(),
                CNIC = reader["CNIC"].ToString(),
                Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                EmergencyContact = reader["EmergencyContact"] == DBNull.Value ? null : reader["EmergencyContact"].ToString()
            };
        }
    }
}
