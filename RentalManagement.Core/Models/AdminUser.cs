namespace RentalManagement.Core.Models
{
    public class AdminUser
    {
        public string AdminId   { get; set; }
        public string FullName  { get; set; }
        public string Username  { get; set; }
        public string Password  { get; set; }   // plain-text for mock; hash in production
        public string Role      { get; set; }   // e.g. "Administrator"
    }
}
