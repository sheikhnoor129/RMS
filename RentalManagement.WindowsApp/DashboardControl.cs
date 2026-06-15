using System;
using System.Linq;
using System.Windows.Forms;
using RentalManagement.Core.Services;
using RentalManagement.Core.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace RentalManagement.WindowsApp
{
    public partial class DashboardControl : UserControl
    {
        private readonly IPropertyService propertyService;
        private readonly ITenantService tenantService;
        private readonly IRentalAgreementService agreementService;

        public DashboardControl()
        {
            InitializeComponent();
            propertyService = ServiceFactory.GetPropertyService();
            tenantService = ServiceFactory.GetTenantService();
            agreementService = ServiceFactory.GetRentalAgreementService();
        }

        public void LoadDashboard()
        {
            try
            {
                // Fetch data from services
                var properties = propertyService.GetAll();
                var tenants = tenantService.GetAll();
                var agreements = agreementService.GetAll();

                // Compute counts
                int totalProperties = properties.Count;
                int availableCount = properties.Count(p => string.Equals(p.Status, "Available", StringComparison.OrdinalIgnoreCase));
                int rentedCount = properties.Count(p => string.Equals(p.Status, "Rented", StringComparison.OrdinalIgnoreCase));
                int maintenanceCount = properties.Count(p => string.Equals(p.Status, "Maintenance", StringComparison.OrdinalIgnoreCase));

                int totalTenants = tenants.Count;

                int activeCount = agreements.Count(a => string.Equals(a.Status, "Active", StringComparison.OrdinalIgnoreCase));
                int expiredCount = agreements.Count(a => string.Equals(a.Status, "Expired", StringComparison.OrdinalIgnoreCase));
                int terminatedCount = agreements.Count(a => string.Equals(a.Status, "Terminated", StringComparison.OrdinalIgnoreCase));

                // Update summary labels
                lblTotalProperties.Text = totalProperties.ToString();
                lblAvailableProperties.Text = availableCount.ToString();
                lblTotalTenants.Text = totalTenants.ToString();
                lblActiveAgreements.Text = activeCount.ToString();

                // Update Cartesian Chart: Properties by Status
                cartesianChart1.Series = new ISeries[]
                {
                    new ColumnSeries<int>
                    {
                        Name = "Count",
                        Values = new[] { availableCount, rentedCount, maintenanceCount },
                        Fill = new SolidColorPaint(SKColors.SteelBlue)
                    }
                };
                cartesianChart1.XAxes = new Axis[]
                {
                    new Axis { Labels = new[] { "Available", "Rented", "Maintenance" } }
                };

                // Update Pie Chart: Agreement Status Distribution
                pieChart1.Series = new ISeries[]
                {
                    new PieSeries<int> { Name = "Active",     Values = new[] { activeCount },     Fill = new SolidColorPaint(SKColors.SeaGreen) },
                    new PieSeries<int> { Name = "Expired",    Values = new[] { expiredCount },    Fill = new SolidColorPaint(SKColors.Tomato) },
                    new PieSeries<int> { Name = "Terminated", Values = new[] { terminatedCount }, Fill = new SolidColorPaint(SKColors.SlateGray) }
                };

                // Update main form status bar
                int grandTotal = totalProperties + totalTenants + agreements.Count;
                MainForm.Instance.UpdateStatus("Dashboard refreshed successfully.", grandTotal);
            }
            catch (Exception ex)
            {
                MainForm.Instance.UpdateStatus("Error refreshing dashboard data.");
                MainForm.Instance.ShowErrorMessage("Dashboard Load Error", 
                    "Could not load dashboard statistics: " + ex.Message);
            }
        }
    }
}
