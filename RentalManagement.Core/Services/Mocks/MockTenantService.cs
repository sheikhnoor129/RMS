using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Services.Mocks
{
    public class MockTenantService : ITenantService
    {
        internal static readonly List<Tenant> Items = new List<Tenant>
        {
            new Tenant { TenantId = "tenant-1",  FullName = "Muhammad Usman Tariq",  Email = "usman.tariq@gmail.com",     Phone = "+92-300-1234567", CNIC = "42101-1234567-1", Address = "House 14, St 6, Gulshan-e-Iqbal, Karachi",         EmergencyContact = "Ali Tariq (+92-300-7654321)" },
            new Tenant { TenantId = "tenant-2",  FullName = "Ayesha Siddiqui",        Email = "ayesha.siddiqui@yahoo.com", Phone = "+92-321-9876543", CNIC = "35202-9876543-2", Address = "Flat 3B, Block F, Johar Town, Lahore",              EmergencyContact = "Nadia Siddiqui (+92-321-1112233)" },
            new Tenant { TenantId = "tenant-3",  FullName = "Fahad Mahmood Khan",     Email = "fahad.khan@hotmail.com",    Phone = "+92-333-5556677", CNIC = "61101-5556677-3", Address = "Plot 22, Sector G-9/4, Islamabad",                EmergencyContact = "Zaid Mahmood (+92-333-4445566)" },
            new Tenant { TenantId = "tenant-4",  FullName = "Sana Iqbal Chaudhry",   Email = "sana.chaudhry@gmail.com",   Phone = "+92-345-2223344", CNIC = "35101-2223344-4", Address = "House 7, Lane 3, DHA Phase 5, Lahore",            EmergencyContact = "Imran Chaudhry (+92-345-8889900)" },
            new Tenant { TenantId = "tenant-5",  FullName = "Bilal Ahmed Qureshi",   Email = "bilal.qureshi@gmail.com",   Phone = "+92-311-7778899", CNIC = "42201-7778899-5", Address = "A-45, Block 13-D, Gulshan-e-Iqbal, Karachi",     EmergencyContact = "Hassan Qureshi (+92-311-1234567)" },
            new Tenant { TenantId = "tenant-6",  FullName = "Zainab Fatima Rizvi",   Email = "zainab.rizvi@outlook.com",  Phone = "+92-332-4445566", CNIC = "61201-4445566-6", Address = "House 3, Street 12, F-7/2, Islamabad",           EmergencyContact = "Zara Rizvi (+92-332-9998877)" },
            new Tenant { TenantId = "tenant-7",  FullName = "Asad Mehmood Butt",     Email = "asad.butt@gmail.com",       Phone = "+92-300-6667788", CNIC = "35301-6667788-7", Address = "Flat 502, Faisal Town, Lahore",                  EmergencyContact = "Kamran Butt (+92-300-1112222)" },
            new Tenant { TenantId = "tenant-8",  FullName = "Nadia Pervaiz Sheikh",  Email = "nadia.sheikh@gmail.com",    Phone = "+92-323-3334455", CNIC = "42301-3334455-8", Address = "House 88, Phase 2, DHA Karachi",                  EmergencyContact = "Omer Sheikh (+92-323-6677889)" },
            new Tenant { TenantId = "tenant-9",  FullName = "Hamza Khalid Niazi",    Email = "hamza.niazi@yahoo.com",     Phone = "+92-315-8889900", CNIC = "61301-8889900-9", Address = "House 19, Street 4, G-10 Markaz, Islamabad",     EmergencyContact = "Umar Niazi (+92-315-2233445)" },
            new Tenant { TenantId = "tenant-10", FullName = "Maham Arshad Malik",    Email = "maham.malik@gmail.com",     Phone = "+92-344-1112233", CNIC = "35401-1112233-1", Address = "Apt 6C, Bahria Town Phase 7, Rawalpindi",         EmergencyContact = "Sara Arshad (+92-344-5566778)" },
            new Tenant { TenantId = "tenant-11", FullName = "Junaid Raza Abbasi",    Email = "junaid.abbasi@hotmail.com", Phone = "+92-321-5556644", CNIC = "42401-5556644-2", Address = "House 55, Clifton Block 2, Karachi",              EmergencyContact = "Adil Raza (+92-321-9900112)" },
            new Tenant { TenantId = "tenant-12", FullName = "Rabia Tariq Hussain",   Email = "rabia.hussain@gmail.com",   Phone = "+92-333-9990011", CNIC = "61401-9990011-3", Address = "Flat 12, Sector E-11, Islamabad",                EmergencyContact = "Tariq Hussain (+92-333-3344556)" },
        };

        public List<Tenant> GetAll()
        {
            return Items.ToList();
        }

        public Tenant GetById(string id)
        {
            return Items.FirstOrDefault(t => t.TenantId.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Tenant tenant)
        {
            if (tenant == null) throw new ArgumentNullException(nameof(tenant));
            if (string.IsNullOrEmpty(tenant.TenantId))
            {
                int nextId = Items.Count > 0 ? Items.Max(t => {
                    if (t.TenantId.StartsWith("tenant-") && int.TryParse(t.TenantId.Substring(7), out int num))
                        return num;
                    return 0;
                }) + 1 : 1;
                tenant.TenantId = "tenant-" + nextId;
            }
            if (Items.Any(t => t.TenantId.Equals(tenant.TenantId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApplicationException("Tenant with ID already exists.");
            }
            Items.Add(tenant);
        }

        public void Update(Tenant tenant)
        {
            if (tenant == null) throw new ArgumentNullException(nameof(tenant));
            var existing = GetById(tenant.TenantId);
            if (existing == null) throw new ApplicationException("Tenant not found.");

            existing.FullName = tenant.FullName;
            existing.Email = tenant.Email;
            existing.Phone = tenant.Phone;
            existing.CNIC = tenant.CNIC;
            existing.Address = tenant.Address;
            existing.EmergencyContact = tenant.EmergencyContact;
        }

        public void Delete(string id)
        {
            var existing = GetById(id);
            if (existing == null) throw new ApplicationException("Tenant not found.");

            // Check if there are active rental agreements referencing this tenant
            if (MockRentalAgreementService.Items.Any(a => a.TenantId.Equals(id, StringComparison.OrdinalIgnoreCase) && a.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApplicationException("Cannot delete tenant. They currently have an active rental agreement.");
            }

            Items.Remove(existing);
        }

        public Task<List<Tenant>> GetAllAsync()
        {
            return Task.FromResult(GetAll());
        }

        public List<Tenant> Search(string keyword, string searchField)
        {
            var query = Items.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                if (string.IsNullOrEmpty(searchField) || 
                    searchField.Equals("All", StringComparison.OrdinalIgnoreCase) || 
                    searchField.Equals("All Fields", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => (t.FullName != null && t.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                             (t.Phone != null && t.Phone.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                             (t.Email != null && t.Email.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                             (t.CNIC != null && t.CNIC.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
                }
                else if (searchField.Equals("FullName", StringComparison.OrdinalIgnoreCase) || 
                         searchField.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.FullName != null && t.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                else if (searchField.Equals("Phone", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Phone != null && t.Phone.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                else if (searchField.Equals("Email", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.Email != null && t.Email.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                else if (searchField.Equals("CNIC", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(t => t.CNIC != null && t.CNIC.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                }
            }

            return query.ToList();
        }
    }
}
