using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Services.Mocks
{
    public class MockPropertyService : IPropertyService
    {
        internal static readonly List<Property> Items = new List<Property>
        {
            // --- Apartments ---
            new Property { PropertyId = "prop-1",  Title = "Gulshan-e-Iqbal Apartment 4A",   Address = "House 14, Block 3, Gulshan-e-Iqbal, Karachi",       Type = "Apartment", RentAmount = 45000m,  Status = "Rented",      Description = "Spacious 3-bedroom apartment with backup generator and 24/7 security in Karachi's prime locality." },
            new Property { PropertyId = "prop-4",  Title = "Johar Town Studio Flat",         Address = "Flat 7B, Block E, Johar Town, Lahore",             Type = "Apartment", RentAmount = 28000m,  Status = "Maintenance", Description = "Cozy studio undergoing washroom and kitchen renovation. Available soon in Lahore." },
            new Property { PropertyId = "prop-6",  Title = "F-8 Markaz Penthouse",           Address = "Top Floor, F-8 Markaz, Islamabad",                Type = "Apartment", RentAmount = 120000m, Status = "Available",   Description = "Luxurious 4-bedroom penthouse with rooftop access and generator backup in Islamabad's top sector." },
            new Property { PropertyId = "prop-7",  Title = "Bahria Town Garden Flat",        Address = "Apartment 6C, Bahria Town Phase 7, Rawalpindi",   Type = "Apartment", RentAmount = 38000m,  Status = "Rented",      Description = "Well-maintained 2-bedroom flat in gated Bahria Town community with parks and security." },
            new Property { PropertyId = "prop-8",  Title = "DHA Karachi Luxury Apartment",   Address = "Block 8, DHA Phase 5, Karachi",                   Type = "Apartment", RentAmount = 75000m,  Status = "Available",   Description = "Modern 3-bedroom apartment in Defence Housing Authority with gym and swimming pool access." },

            // --- Houses ---
            new Property { PropertyId = "prop-2",  Title = "Model Town Family House",        Address = "House 45, Block G, Model Town, Lahore",           Type = "House",     RentAmount = 65000m,  Status = "Available",   Description = "Spacious 5-Marla double-storey house with a lawn, car porch, and servant quarters." },
            new Property { PropertyId = "prop-9",  Title = "G-10 Islamabad Bungalow",        Address = "Street 5, G-10/2, Islamabad",                     Type = "House",     RentAmount = 85000m,  Status = "Rented",      Description = "Charming 10-Marla bungalow in a peaceful Islamabad sector with generator and bore water." },
            new Property { PropertyId = "prop-10", Title = "Clifton Smart Bungalow",         Address = "Block 5, Clifton, Karachi",                       Type = "House",     RentAmount = 150000m, Status = "Available",   Description = "Ultra-modern 1-Kanal bungalow in Clifton with home automation, solar panels, and EV charging." },
            new Property { PropertyId = "prop-11", Title = "Faisalabad Residential House",   Address = "Canal Road, Susan Town, Faisalabad",              Type = "House",     RentAmount = 35000m,  Status = "Available",   Description = "Comfortable 5-Marla single-storey house in a quiet residential area near Canal Road." },

            // --- Villas ---
            new Property { PropertyId = "prop-12", Title = "DHA Lahore Pool Villa",          Address = "DHA Phase 6, Lahore",                             Type = "Villa",     RentAmount = 200000m, Status = "Rented",      Description = "Opulent 1-Kanal villa with a heated swimming pool, cinema room, and lush garden in DHA." },
            new Property { PropertyId = "prop-13", Title = "Murree Hill Villa",               Address = "Mall Road, Murree, Punjab",                       Type = "Villa",     RentAmount = 250000m, Status = "Available",   Description = "Exclusive hillside villa with panoramic mountain views, cozy fireplace, and private parking." },

            // --- Shops / Retail ---
            new Property { PropertyId = "prop-3",  Title = "Saddar Commercial Shop",         Address = "Shop 7, Saddar Bazaar, Karachi",                  Type = "Shop",      RentAmount = 80000m,  Status = "Available",   Description = "High-footfall ground-floor retail shop in Karachi's busiest commercial hub, Saddar." },
            new Property { PropertyId = "prop-5",  Title = "Liberty Market Shop Unit",       Address = "Shop 12, Liberty Market, Gulberg III, Lahore",   Type = "Shop",      RentAmount = 95000m,  Status = "Rented",      Description = "Prime retail unit in the heart of Liberty Market with large frontage and storage." },
            new Property { PropertyId = "prop-14", Title = "Blue Area Office-Cum-Shop",      Address = "Jinnah Avenue, Blue Area, Islamabad",             Type = "Shop",      RentAmount = 110000m, Status = "Available",   Description = "Versatile ground-floor shop/office unit on Islamabad's main commercial avenue." },

            // --- Offices ---
            new Property { PropertyId = "prop-15", Title = "Clifton Executive Office Suite",  Address = "7th Floor, Dolmen City, Clifton, Karachi",       Type = "Office",    RentAmount = 180000m, Status = "Rented",      Description = "Prestigious fully-furnished 2,500 sq ft executive office in Karachi's top corporate tower." },
            new Property { PropertyId = "prop-16", Title = "Gulberg Co-Working Space",        Address = "2nd Floor, MM Alam Road, Gulberg III, Lahore",   Type = "Office",    RentAmount = 90000m,  Status = "Available",   Description = "Modern open-plan co-working floor for 25+ desks with fiber internet and meeting rooms." },
            new Property { PropertyId = "prop-17", Title = "I-8 Markaz Tech Office Building", Address = "Plot 3, I-8 Markaz, Islamabad",                  Type = "Office",    RentAmount = 320000m, Status = "Maintenance", Description = "Large-scale office building undergoing HVAC and electrical upgrades. Suitable for tech companies." },
        };

        public List<Property> GetAll()
        {
            return Items.ToList();
        }

        public Property GetById(string id)
        {
            return Items.FirstOrDefault(p => p.PropertyId.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Property property)
        {
            if (property == null) throw new ArgumentNullException(nameof(property));
            if (string.IsNullOrEmpty(property.PropertyId))
            {
                int nextId = Items.Count > 0 ? Items.Max(p => {
                    if (p.PropertyId.StartsWith("prop-") && int.TryParse(p.PropertyId.Substring(5), out int num))
                        return num;
                    return 0;
                }) + 1 : 1;
                property.PropertyId = "prop-" + nextId;
            }
            if (Items.Any(p => p.PropertyId.Equals(property.PropertyId, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApplicationException("Property with ID already exists.");
            }
            Items.Add(property);
        }

        public void Update(Property property)
        {
            if (property == null) throw new ArgumentNullException(nameof(property));
            var existing = GetById(property.PropertyId);
            if (existing == null) throw new ApplicationException("Property not found.");
            
            existing.Title = property.Title;
            existing.Address = property.Address;
            existing.Type = property.Type;
            existing.RentAmount = property.RentAmount;
            existing.Status = property.Status;
            existing.Description = property.Description;
        }

        public void Delete(string id)
        {
            var existing = GetById(id);
            if (existing == null) throw new ApplicationException("Property not found.");
            
            // Check if there are active rental agreements referencing this property
            if (MockRentalAgreementService.Items.Any(a => a.PropertyId.Equals(id, StringComparison.OrdinalIgnoreCase) && a.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApplicationException("Cannot delete property. It is currently linked to an active rental agreement.");
            }
            
            Items.Remove(existing);
        }

        public Task<List<Property>> GetAllAsync()
        {
            return Task.FromResult(GetAll());
        }

        public List<Property> Search(string keyword, string statusFilter)
        {
            var query = Items.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => (p.Title != null && p.Title.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                         (p.Address != null && p.Address.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                         (p.PropertyId != null && p.PropertyId.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            if (!string.IsNullOrEmpty(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Status.Equals(statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }
    }
}
