using System.Collections.Generic;
using System.Threading.Tasks;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Interfaces
{
    public interface IPropertyService
    {
        List<Property> GetAll();
        Property GetById(string id);
        void Add(Property property);
        void Update(Property property);
        void Delete(string id);
        Task<List<Property>> GetAllAsync();
        List<Property> Search(string keyword, string statusFilter);
    }
}
