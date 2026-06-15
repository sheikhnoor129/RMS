using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Services.Mocks
{
    public class MockRentalAgreementService : IRentalAgreementService
    {
        internal static readonly List<RentalAgreement> Items = new List<RentalAgreement>
        {
            new RentalAgreement
            {
                AgreementId     = "agree-1",
                PropertyId      = "prop-1",
                TenantId        = "tenant-1",
                StartDate       = new DateTime(2025, 1, 1),
                EndDate         = new DateTime(2026, 1, 1),
                MonthlyRent     = 45000m,
                SecurityDeposit = 90000m,
                Status          = "Active",
                Notes           = "Ek saal ka standard kiraya namah. Security deposit puri tarah ada kar di gayi hai."
            },
            new RentalAgreement
            {
                AgreementId     = "agree-2",
                PropertyId      = "prop-5",
                TenantId        = "tenant-2",
                StartDate       = new DateTime(2025, 3, 1),
                EndDate         = new DateTime(2026, 3, 1),
                MonthlyRent     = 95000m,
                SecurityDeposit = 190000m,
                Status          = "Active",
                Notes           = "Liberty Market shop ka tijaarti kiraya namah. Har teen mahine mein maintenance review lazmi hai."
            },
            new RentalAgreement
            {
                AgreementId     = "agree-3",
                PropertyId      = "prop-9",
                TenantId        = "tenant-3",
                StartDate       = new DateTime(2025, 6, 1),
                EndDate         = new DateTime(2026, 6, 1),
                MonthlyRent     = 85000m,
                SecurityDeposit = 170000m,
                Status          = "Active",
                Notes           = "G-10 Islamabad banglow — rehaishi kiraya namah, maalikan ki izaazat ke baghair subkiraaya mana hai."
            },
            new RentalAgreement
            {
                AgreementId     = "agree-4",
                PropertyId      = "prop-7",
                TenantId        = "tenant-4",
                StartDate       = new DateTime(2024, 7, 1),
                EndDate         = new DateTime(2025, 7, 1),
                MonthlyRent     = 38000m,
                SecurityDeposit = 76000m,
                Status          = "Active",
                Notes           = "Bahria Town flat — kiraya namah Rawalpindi mein registered hai. Tenant waqt par kiraya ada kar raha hai."
            },
            new RentalAgreement
            {
                AgreementId     = "agree-5",
                PropertyId      = "prop-12",
                TenantId        = "tenant-5",
                StartDate       = new DateTime(2024, 1, 1),
                EndDate         = new DateTime(2025, 1, 1),
                MonthlyRent     = 200000m,
                SecurityDeposit = 400000m,
                Status          = "Active",
                Notes           = "DHA Lahore villa kiraya namah — swimming pool aur garden maintenance maalikan ki zimmedari hai."
            },
            new RentalAgreement
            {
                AgreementId     = "agree-6",
                PropertyId      = "prop-15",
                TenantId        = "tenant-6",
                StartDate       = new DateTime(2023, 4, 1),
                EndDate         = new DateTime(2024, 4, 1),
                MonthlyRent     = 180000m,
                SecurityDeposit = 360000m,
                Status          = "Expired",
                Notes           = "Clifton office suite ka kiraya namah khatam ho gaya. Tenant ne khush-aslobi se jagah khali kar di."
            },
        };

        private readonly IPropertyService _propertyService;
        private readonly ITenantService _tenantService;

        public MockRentalAgreementService(IPropertyService propertyService, ITenantService tenantService)
        {
            _propertyService = propertyService;
            _tenantService = tenantService;
        }

        private void PopulateJoinFields(RentalAgreement agreement)
        {
            if (agreement == null) return;
            var prop = _propertyService.GetById(agreement.PropertyId);
            agreement.PropertyTitle = prop != null ? prop.Title : "Unknown Property";
            
            var tenant = _tenantService.GetById(agreement.TenantId);
            agreement.TenantName = tenant != null ? tenant.FullName : "Unknown Tenant";
        }

        public List<RentalAgreement> GetAll()
        {
            var list = Items.ToList();
            foreach (var item in list)
            {
                PopulateJoinFields(item);
            }
            return list;
        }

        public RentalAgreement GetById(string id)
        {
            var item = Items.FirstOrDefault(a => a.AgreementId.Equals(id, StringComparison.OrdinalIgnoreCase));
            PopulateJoinFields(item);
            return item;
        }

        public void Add(RentalAgreement agreement)
        {
            if (agreement == null) throw new ArgumentNullException(nameof(agreement));
            
            if (string.IsNullOrEmpty(agreement.AgreementId))
            {
                int nextId = Items.Count > 0 ? Items.Max(a => {
                    if (a.AgreementId.StartsWith("agree-") && int.TryParse(a.AgreementId.Substring(6), out int num))
                        return num;
                    return 0;
                }) + 1 : 1;
                agreement.AgreementId = "agree-" + nextId;
            }

            if (Items.Any(a => a.AgreementId.Equals(agreement.AgreementId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApplicationException("Rental Agreement with ID already exists.");
            }

            // Verify property exists and is available
            var prop = _propertyService.GetById(agreement.PropertyId);
            if (prop == null) throw new ApplicationException("Property not found.");
            
            // Allow linking to the property if the agreement status is not Active, or if the property is already rented to this agreement.
            if (agreement.Status.Equals("Active", System.StringComparison.OrdinalIgnoreCase))
            {
                if (prop.Status.Equals("Rented", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ApplicationException("Selected property is already rented.");
                }
                if (prop.Status.Equals("Maintenance", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ApplicationException("Selected property is under maintenance.");
                }
                
                // Update property status
                prop.Status = "Rented";
                _propertyService.Update(prop);
            }

            Items.Add(agreement);
            PopulateJoinFields(agreement);
        }

        public void Update(RentalAgreement agreement)
        {
            if (agreement == null) throw new ArgumentNullException(nameof(agreement));
            
            var existing = Items.FirstOrDefault(a => a.AgreementId.Equals(agreement.AgreementId, StringComparison.OrdinalIgnoreCase));
            if (existing == null) throw new ApplicationException("Rental Agreement not found.");

            string oldPropId = existing.PropertyId;
            string newPropId = agreement.PropertyId;
            string oldStatus = existing.Status;
            string newStatus = agreement.Status;

            // Handle property change / status change updates
            if (!oldPropId.Equals(newPropId, StringComparison.OrdinalIgnoreCase))
            {
                // Property changed! Release old property
                var oldProp = _propertyService.GetById(oldPropId);
                if (oldProp != null)
                {
                    oldProp.Status = "Available";
                    _propertyService.Update(oldProp);
                }

                // Reserve new property if new agreement is Active
                var newProp = _propertyService.GetById(newPropId);
                if (newProp != null)
                {
                    if (newStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                    {
                        if (newProp.Status.Equals("Rented", StringComparison.OrdinalIgnoreCase))
                            throw new ApplicationException("New selected property is already rented.");
                        if (newProp.Status.Equals("Maintenance", StringComparison.OrdinalIgnoreCase))
                            throw new ApplicationException("New selected property is under maintenance.");
                        
                        newProp.Status = "Rented";
                    }
                    _propertyService.Update(newProp);
                }
            }
            else
            {
                // Same property, but status changed
                if (!oldStatus.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    var prop = _propertyService.GetById(newPropId);
                    if (prop != null)
                    {
                        if (newStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                        {
                            if (prop.Status.Equals("Rented", StringComparison.OrdinalIgnoreCase))
                                throw new ApplicationException("Property is already rented.");
                            if (prop.Status.Equals("Maintenance", StringComparison.OrdinalIgnoreCase))
                                throw new ApplicationException("Property is under maintenance.");
                            
                            prop.Status = "Rented";
                        }
                        else
                        {
                            // Status changed to Expired or Terminated
                            prop.Status = "Available";
                        }
                        _propertyService.Update(prop);
                    }
                }
            }

            existing.PropertyId = agreement.PropertyId;
            existing.TenantId = agreement.TenantId;
            existing.StartDate = agreement.StartDate;
            existing.EndDate = agreement.EndDate;
            existing.MonthlyRent = agreement.MonthlyRent;
            existing.SecurityDeposit = agreement.SecurityDeposit;
            existing.Status = agreement.Status;
            existing.Notes = agreement.Notes;

            PopulateJoinFields(existing);
        }

        public void Delete(string id)
        {
            var existing = Items.FirstOrDefault(a => a.AgreementId.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (existing == null) throw new ApplicationException("Rental Agreement not found.");

            // Release property
            var prop = _propertyService.GetById(existing.PropertyId);
            if (prop != null)
            {
                prop.Status = "Available";
                _propertyService.Update(prop);
            }

            Items.Remove(existing);
        }

        public Task<List<RentalAgreement>> GetAllAsync()
        {
            return Task.FromResult(GetAll());
        }

        public List<RentalAgreement> Search(string keyword, string statusFilter)
        {
            var list = GetAll();
            var query = list.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(a => (a.PropertyTitle != null && a.PropertyTitle.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                         (a.TenantName != null && a.TenantName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                         (a.AgreementId != null && a.AgreementId.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            if (!string.IsNullOrEmpty(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(a => a.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }
    }
}
