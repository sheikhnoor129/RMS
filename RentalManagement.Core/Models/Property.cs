namespace RentalManagement.Core.Models
{
    public class Property
    {
        public string PropertyId { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }        // 'Apartment', 'House', 'Shop'
        public decimal RentAmount { get; set; }
        public string Status { get; set; }      // 'Available', 'Rented', 'Maintenance'
        public string Description { get; set; }
    }
}
