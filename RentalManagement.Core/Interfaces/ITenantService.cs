using System.Collections.Generic;
using System.Threading.Tasks;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Interfaces
{
    public interface ITenantService
    {
        List<Tenant> GetAll();
        Tenant GetById(string id);
        void Add(Tenant tenant);
        void Update(Tenant tenant);
        void Delete(string id);
        Task<List<Tenant>> GetAllAsync();
        List<Tenant> Search(string keyword, string searchField);
    }
}
