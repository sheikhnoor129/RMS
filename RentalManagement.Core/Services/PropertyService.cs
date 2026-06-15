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
    public class PropertyService : IPropertyService
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["RentalDB"].ConnectionString;

        public List<Property> GetAll()
        {
            try
            {
                var list = new List<Property>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Properties ORDER BY Title";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapProperty(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error fetching properties from the database: " + ex.Message, ex);
            }
        }

        public Property GetById(string id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Properties WHERE PropertyId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapProperty(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Error retrieving property details for ID '{id}': " + ex.Message, ex);
            }
        }

        public void Add(Property property)
        {
            try
            {
                if (string.IsNullOrEmpty(property.PropertyId))
                {
                    property.PropertyId = Guid.NewGuid().ToString();
                }

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"INSERT INTO Properties (PropertyId, Title, Address, Type, RentAmount, Status, Description) 
                                   VALUES (@Id, @Title, @Address, @Type, @Rent, @Status, @Desc)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = property.PropertyId;
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = property.Title ?? "";
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = property.Address ?? "";
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = property.Type ?? "Apartment";
                        cmd.Parameters.Add("@Rent", SqlDbType.Decimal).Value = property.RentAmount;
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = property.Status ?? "Available";
                        cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = (object)property.Description ?? DBNull.Value;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error saving new property: " + ex.Message, ex);
            }
        }

        public void Update(Property property)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"UPDATE Properties 
                                   SET Title = @Title, Address = @Address, Type = @Type, 
                                       RentAmount = @Rent, Status = @Status, Description = @Desc 
                                   WHERE PropertyId = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = property.PropertyId;
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = property.Title ?? "";
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 200).Value = property.Address ?? "";
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = property.Type ?? "Apartment";
                        cmd.Parameters.Add("@Rent", SqlDbType.Decimal).Value = property.RentAmount;
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = property.Status ?? "Available";
                        cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = (object)property.Description ?? DBNull.Value;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Error updating property '{property.Title}': " + ex.Message, ex);
            }
        }

        public void Delete(string id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "DELETE FROM Properties WHERE PropertyId = @Id";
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
                throw new ApplicationException("Error deleting property from database: " + ex.Message, ex);
            }
        }

        public async Task<List<Property>> GetAllAsync()
        {
            return await Task.Run(() => GetAll());
        }

        public List<Property> Search(string keyword, string statusFilter)
        {
            try
            {
                var list = new List<Property>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"SELECT * FROM Properties 
                                   WHERE (@Keyword = '' OR Title LIKE '%' + @Keyword + '%' OR Address LIKE '%' + @Keyword + '%')
                                     AND (@StatusFilter = 'All' OR Status = @StatusFilter)
                                   ORDER BY Title";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = keyword ?? "";
                        cmd.Parameters.Add("@StatusFilter", SqlDbType.NVarChar, 50).Value = 
                            string.IsNullOrEmpty(statusFilter) ? "All" : statusFilter;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapProperty(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error filtering properties: " + ex.Message, ex);
            }
        }

        private Property MapProperty(SqlDataReader reader)
        {
            return new Property
            {
                PropertyId = reader["PropertyId"].ToString(),
                Title = reader["Title"].ToString(),
                Address = reader["Address"].ToString(),
                Type = reader["Type"].ToString(),
                RentAmount = Convert.ToDecimal(reader["RentAmount"]),
                Status = reader["Status"].ToString(),
                Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString()
            };
        }
    }
}
