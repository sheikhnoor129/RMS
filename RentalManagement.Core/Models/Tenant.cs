namespace RentalManagement.Core.Models
{
    public class Tenant
    {
        public string TenantId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CNIC { get; set; }
        public string Address { get; set; }
        public string EmergencyContact { get; set; }
    }
}
