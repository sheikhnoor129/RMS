using System;
using System.Configuration;
using RentalManagement.Core.Interfaces;
using RentalManagement.Core.Services.Mocks;

namespace RentalManagement.Core.Services
{
    public static class ServiceFactory
    {
        private static readonly bool UseMock = ConfigurationManager.AppSettings["UseMockDatabase"] == "true";

        private static readonly IPropertyService _propertyService;
        private static readonly ITenantService _tenantService;
        private static readonly IRentalAgreementService _agreementService;
        private static readonly IAdminService _adminService = new MockAdminService();

        static ServiceFactory()
        {
            if (UseMock)
            {
                var mockProp = new MockPropertyService();
                var mockTenant = new MockTenantService();
                
                _propertyService = mockProp;
                _tenantService = mockTenant;
                _agreementService = new MockRentalAgreementService(mockProp, mockTenant);
            }
            else
            {
                _propertyService = new PropertyService();
                _tenantService = new TenantService();
                _agreementService = new RentalAgreementService();
            }
        }

        public static IPropertyService GetPropertyService()
        {
            return _propertyService;
        }

        public static ITenantService GetTenantService()
        {
            return _tenantService;
        }

        public static IRentalAgreementService GetRentalAgreementService()
        {
            return _agreementService;
        }

        public static IAdminService GetAdminService()
        {
            return _adminService;
        }
    }
}
