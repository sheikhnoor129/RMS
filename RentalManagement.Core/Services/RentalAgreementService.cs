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
    public class RentalAgreementService : IRentalAgreementService
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["RentalDB"].ConnectionString;

        public List<RentalAgreement> GetAll()
        {
            try
            {
                var list = new List<RentalAgreement>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
                        SELECT a.*, p.Title AS PropertyTitle, t.FullName AS TenantName
                        FROM RentalAgreements a
                        JOIN Properties p ON a.PropertyId = p.PropertyId
                        JOIN Tenants t ON a.TenantId = t.TenantId
                        ORDER BY a.StartDate DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapRentalAgreement(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error fetching rental agreements: " + ex.Message, ex);
            }
        }

        public RentalAgreement GetById(string id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
                        SELECT a.*, p.Title AS PropertyTitle, t.FullName AS TenantName
                        FROM RentalAgreements a
                        JOIN Properties p ON a.PropertyId = p.PropertyId
                        JOIN Tenants t ON a.TenantId = t.TenantId
                        WHERE a.AgreementId = @Id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapRentalAgreement(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException($"Error retrieving rental agreement '{id}': " + ex.Message, ex);
            }
        }

        public void Add(RentalAgreement agreement)
        {
            if (string.IsNullOrEmpty(agreement.AgreementId))
            {
                agreement.AgreementId = Guid.NewGuid().ToString();
            }

            SqlConnection conn = new SqlConnection(connStr);
            SqlTransaction transaction = null;

            try
            {
                conn.Open();
                transaction = conn.BeginTransaction();

                // 1. Insert the Rental Agreement
                string insertSql = @"
                    INSERT INTO RentalAgreements (AgreementId, PropertyId, TenantId, StartDate, EndDate, MonthlyRent, SecurityDeposit, Status, Notes) 
                    VALUES (@Id, @PropertyId, @TenantId, @StartDate, @EndDate, @MonthlyRent, @SecurityDeposit, @Status, @Notes)";

                using (SqlCommand cmd = new SqlCommand(insertSql, conn, transaction))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = agreement.AgreementId;
                    cmd.Parameters.Add("@PropertyId", SqlDbType.NVarChar, 50).Value = agreement.PropertyId;
                    cmd.Parameters.Add("@TenantId", SqlDbType.NVarChar, 50).Value = agreement.TenantId;
                    cmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = agreement.StartDate;
                    cmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = agreement.EndDate;
                    cmd.Parameters.Add("@MonthlyRent", SqlDbType.Decimal).Value = agreement.MonthlyRent;
                    cmd.Parameters.Add("@SecurityDeposit", SqlDbType.Decimal).Value = agreement.SecurityDeposit;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = agreement.Status ?? "Active";
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = (object)agreement.Notes ?? DBNull.Value;

                    cmd.ExecuteNonQuery();
                }

                // 2. Update the linked property status to 'Rented'
                string updatePropSql = "UPDATE Properties SET Status = 'Rented' WHERE PropertyId = @PropertyId";
                using (SqlCommand cmd = new SqlCommand(updatePropSql, conn, transaction))
                {
                    cmd.Parameters.Add("@PropertyId", SqlDbType.NVarChar, 50).Value = agreement.PropertyId;
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction?.Rollback();
                throw new ApplicationException("Error saving new rental agreement: " + ex.Message, ex);
            }
            finally
            {
                transaction?.Dispose();
                conn.Dispose();
            }
        }

        public void Update(RentalAgreement agreement)
        {
            SqlConnection conn = new SqlConnection(connStr);
            SqlTransaction transaction = null;

            try
            {
                conn.Open();
                transaction = conn.BeginTransaction();

                // 1. Fetch current agreement state to identify differences
                string selectSql = "SELECT PropertyId, Status FROM RentalAgreements WHERE AgreementId = @Id";
                string oldPropertyId = null;
                string oldStatus = null;

                using (SqlCommand cmd = new SqlCommand(selectSql, conn, transaction))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = agreement.AgreementId;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            oldPropertyId = reader["PropertyId"].ToString();
                            oldStatus = reader["Status"].ToString();
                        }
                    }
                }

                if (oldPropertyId == null)
                {
                    throw new ApplicationException($"Agreement with ID '{agreement.AgreementId}' not found.");
                }

                // 2. Update the Rental Agreement
                string updateSql = @"
                    UPDATE RentalAgreements 
                    SET PropertyId = @PropertyId, TenantId = @TenantId, StartDate = @StartDate, EndDate = @EndDate, 
                        MonthlyRent = @MonthlyRent, SecurityDeposit = @SecurityDeposit, Status = @Status, Notes = @Notes 
                    WHERE AgreementId = @Id";

                using (SqlCommand cmd = new SqlCommand(updateSql, conn, transaction))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = agreement.AgreementId;
                    cmd.Parameters.Add("@PropertyId", SqlDbType.NVarChar, 50).Value = agreement.PropertyId;
                    cmd.Parameters.Add("@TenantId", SqlDbType.NVarChar, 50).Value = agreement.TenantId;
                    cmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = agreement.StartDate;
                    cmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = agreement.EndDate;
                    cmd.Parameters.Add("@MonthlyRent", SqlDbType.Decimal).Value = agreement.MonthlyRent;
                    cmd.Parameters.Add("@SecurityDeposit", SqlDbType.Decimal).Value = agreement.SecurityDeposit;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = agreement.Status ?? "Active";
                    cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = (object)agreement.Notes ?? DBNull.Value;

                    cmd.ExecuteNonQuery();
                }

                // 3. Maintain Property Status Integrity
                if (oldPropertyId != agreement.PropertyId)
                {
                    // Property changed: old property becomes Available, new property becomes Rented (if agreement is active)
                    string releaseOldSql = "UPDATE Properties SET Status = 'Available' WHERE PropertyId = @OldPropertyId";
                    using (SqlCommand cmd = new SqlCommand(releaseOldSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@OldPropertyId", SqlDbType.NVarChar, 50).Value = oldPropertyId;
                        cmd.ExecuteNonQuery();
                    }

                    string occupyNewSql = "UPDATE Properties SET Status = @Status WHERE PropertyId = @NewPropertyId";
                    using (SqlCommand cmd = new SqlCommand(occupyNewSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@NewPropertyId", SqlDbType.NVarChar, 50).Value = agreement.PropertyId;
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (agreement.Status == "Active") ? "Rented" : "Available";
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (oldStatus != agreement.Status)
                {
                    // Same property, status changed
                    string updatePropSql = "UPDATE Properties SET Status = @Status WHERE PropertyId = @PropertyId";
                    using (SqlCommand cmd = new SqlCommand(updatePropSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@PropertyId", SqlDbType.NVarChar, 50).Value = agreement.PropertyId;
                        cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = (agreement.Status == "Active") ? "Rented" : "Available";
                        cmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction?.Rollback();
                throw new ApplicationException("Error updating rental agreement: " + ex.Message, ex);
            }
            finally
            {
                transaction?.Dispose();
                conn.Dispose();
            }
        }

        public void Delete(string id)
        {
            SqlConnection conn = new SqlConnection(connStr);
            SqlTransaction transaction = null;

            try
            {
                conn.Open();
                transaction = conn.BeginTransaction();

                // 1. Fetch PropertyId of the agreement before deleting it
                string selectSql = "SELECT PropertyId FROM RentalAgreements WHERE AgreementId = @Id";
                string propertyId = null;

                using (SqlCommand cmd = new SqlCommand(selectSql, conn, transaction))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        propertyId = result.ToString();
                    }
                }

                if (propertyId != null)
                {
                    // 2. Delete the Rental Agreement
                    string deleteSql = "DELETE FROM RentalAgreements WHERE AgreementId = @Id";
                    using (SqlCommand cmd = new SqlCommand(deleteSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 50).Value = id;
                        cmd.ExecuteNonQuery();
                    }

                    // 3. Set Property Status back to 'Available'
                    string updatePropSql = "UPDATE Properties SET Status = 'Available' WHERE PropertyId = @PropertyId";
                    using (SqlCommand cmd = new SqlCommand(updatePropSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@PropertyId", SqlDbType.NVarChar, 50).Value = propertyId;
                        cmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch (SqlException ex)
            {
                transaction?.Rollback();
                throw new ApplicationException("Error deleting rental agreement: " + ex.Message, ex);
            }
            finally
            {
                transaction?.Dispose();
                conn.Dispose();
            }
        }

        public async Task<List<RentalAgreement>> GetAllAsync()
        {
            return await Task.Run(() => GetAll());
        }

        public List<RentalAgreement> Search(string keyword, string statusFilter)
        {
            try
            {
                var list = new List<RentalAgreement>();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
                        SELECT a.*, p.Title AS PropertyTitle, t.FullName AS TenantName
                        FROM RentalAgreements a
                        JOIN Properties p ON a.PropertyId = p.PropertyId
                        JOIN Tenants t ON a.TenantId = t.TenantId
                        WHERE (@Keyword = '' OR p.Title LIKE '%' + @Keyword + '%' OR t.FullName LIKE '%' + @Keyword + '%' OR a.Notes LIKE '%' + @Keyword + '%')
                          AND (@StatusFilter = 'All' OR a.Status = @StatusFilter)
                        ORDER BY a.StartDate DESC";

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
                                list.Add(MapRentalAgreement(reader));
                            }
                        }
                    }
                }
                return list;
            }
            catch (SqlException ex)
            {
                throw new ApplicationException("Error searching rental agreements: " + ex.Message, ex);
            }
        }

        private RentalAgreement MapRentalAgreement(SqlDataReader reader)
        {
            return new RentalAgreement
            {
                AgreementId = reader["AgreementId"].ToString(),
                PropertyId = reader["PropertyId"].ToString(),
                TenantId = reader["TenantId"].ToString(),
                StartDate = Convert.ToDateTime(reader["StartDate"]),
                EndDate = Convert.ToDateTime(reader["EndDate"]),
                MonthlyRent = Convert.ToDecimal(reader["MonthlyRent"]),
                SecurityDeposit = Convert.ToDecimal(reader["SecurityDeposit"]),
                Status = reader["Status"].ToString(),
                Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString(),
                PropertyTitle = reader["PropertyTitle"].ToString(),
                TenantName = reader["TenantName"].ToString()
            };
        }
    }
}
