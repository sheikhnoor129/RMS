using System;

namespace RentalManagement.Core.Models
{
    public class RentalAgreement
    {
        public string AgreementId { get; set; }
        public string PropertyId { get; set; }
        public string TenantId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal SecurityDeposit { get; set; }
        public string Status { get; set; }        // 'Active', 'Expired', 'Terminated'
        public string Notes { get; set; }

        // Navigation display properties (not stored in DB, populated via JOIN)
        public string PropertyTitle { get; set; }
        public string TenantName { get; set; }
    }
}
