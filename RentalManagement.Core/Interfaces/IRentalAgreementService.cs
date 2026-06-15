using System.Collections.Generic;
using System.Threading.Tasks;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Interfaces
{
    public interface IRentalAgreementService
    {
        List<RentalAgreement> GetAll();
        RentalAgreement GetById(string id);
        void Add(RentalAgreement agreement);
        void Update(RentalAgreement agreement);
        void Delete(string id);
        Task<List<RentalAgreement>> GetAllAsync();
        List<RentalAgreement> Search(string keyword, string statusFilter);
    }
}
