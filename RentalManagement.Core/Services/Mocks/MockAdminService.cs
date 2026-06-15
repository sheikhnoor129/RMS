using System;
using System.Collections.Generic;
using System.Linq;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Models;

namespace RentalManagement.Core.Services.Mocks
{
    public class MockAdminService : IAdminService
    {
        // ----------------------------------------------------------------
        //  Pre-seeded administrators
        //  Default password for every account: Admin@123
        //  Usernames are first-name based (lowercase, no spaces)
        // ----------------------------------------------------------------
        private static readonly List<AdminUser> _admins = new List<AdminUser>
        {
            new AdminUser
            {
                AdminId  = "admin-1",
                FullName = "Sheikh Noor Elahi",
                Username = "sheikh",
                Password = "Admin@123",
                Role     = "Administrator"
            },
            new AdminUser
            {
                AdminId  = "admin-2",
                FullName = "Taimoor Azhar",
                Username = "taimoor",
                Password = "Admin@123",
                Role     = "Administrator"
            },
            new AdminUser
            {
                AdminId  = "admin-3",
                FullName = "Shoaib Mustafa",
                Username = "shoaib",
                Password = "Admin@123",
                Role     = "Administrator"
            }
        };

        public AdminUser Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return _admins.FirstOrDefault(a =>
                a.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) &&
                a.Password == password);
        }

        public List<AdminUser> GetAll() => _admins.ToList();
    }
}
