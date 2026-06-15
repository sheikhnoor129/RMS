using RentalManagement.Core.Models;

namespace RentalManagement.Core.Interfaces
{
    public interface IAdminService
    {
        /// <summary>Validate credentials. Returns the matching AdminUser or null.</summary>
        AdminUser Authenticate(string username, string password);

        /// <summary>Return all registered administrators.</summary>
        System.Collections.Generic.List<AdminUser> GetAll();
    }
}
