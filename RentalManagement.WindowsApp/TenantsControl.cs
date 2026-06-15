using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RentalManagement.Core.Models;
using RentalManagement.Core.Services;
using RentalManagement.Core.Interfaces;

namespace RentalManagement.WindowsApp
{
    public partial class TenantsControl : UserControl
    {
        private readonly ITenantService tenantService;
        private List<Tenant> tenantsList;
        private string sortedColumn = "FullName";
        private bool isAscending = true;

        public TenantsControl()
        {
            InitializeComponent();
            tenantService = ServiceFactory.GetTenantService();
            tenantsList = new List<Tenant>();
        }

        private void TenantsControl_Load(object sender, EventArgs e)
        {
            cboSearchField.SelectedIndex = 0; // Select 'All'
            LoadData();
        }

        public async void LoadData()
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            SetLoadingState(true);
            try
            {
                tenantsList = await tenantService.GetAllAsync();
                ApplyFiltersAndSorting();
            }
            catch (Exception ex)
            {
                MainForm.Instance.UpdateStatus("Error loading tenants.");
                MainForm.Instance.ShowErrorMessage("Load Error", "Failed to retrieve tenants: " + ex.Message);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            lblLoading.Visible = isLoading;
            dgvTenants.Visible = !isLoading;

            // Enable or disable actions
            btnAdd.Enabled = !isLoading;
            btnEdit.Enabled = !isLoading;
            btnView.Enabled = !isLoading;
            btnDelete.Enabled = !isLoading;
            btnRefresh.Enabled = !isLoading;
            txtSearch.Enabled = !isLoading;
            cboSearchField.Enabled = !isLoading;
            btnSearch.Enabled = !isLoading;
        }

        private void ApplyFiltersAndSorting()
        {
            string keyword = txtSearch.Text.Trim();
            string filterField = cboSearchField.SelectedItem?.ToString() ?? "All";

            // Use the service's search method
            var filtered = tenantService.Search(keyword, filterField);

            // Apply LINQ sorting
            if (!string.IsNullOrEmpty(sortedColumn) && filtered.Any())
            {
                var propertyInfo = typeof(Tenant).GetProperty(sortedColumn);
                if (propertyInfo != null)
                {
                    filtered = isAscending
                        ? filtered.OrderBy(t => propertyInfo.GetValue(t, null)).ToList()
                        : filtered.OrderByDescending(t => propertyInfo.GetValue(t, null)).ToList();
                }
            }

            // Update UI
            bindingSourceTenants.DataSource = filtered;
            lblRecordCount.Text = $"Showing {filtered.Count} records";
            MainForm.Instance.UpdateStatus("Tenants loaded.", filtered.Count);
        }

        // Toolbar Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new TenantForm(FormMode.Add))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("New tenant added successfully.");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedTenant();
            if (selected == null) return;

            using (var form = new TenantForm(FormMode.Edit, selected))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("Tenant details updated successfully.");
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedTenant();
            if (selected == null) return;

            using (var form = new TenantForm(FormMode.View, selected))
            {
                form.ShowDialog();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedTenant();
            if (selected == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete tenant '{selected.FullName}'? This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    tenantService.Delete(selected.TenantId);
                    LoadData();
                    MainForm.Instance.UpdateStatus($"Tenant '{selected.FullName}' deleted.");
                }
                catch (Exception ex)
                {
                    MainForm.Instance.ShowErrorMessage("Delete Error", "Could not delete tenant: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // Search Events
        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFiltersAndSorting();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            debounceTimer.Start();
        }

        private void debounceTimer_Tick(object sender, EventArgs e)
        {
            debounceTimer.Stop();
            ApplyFiltersAndSorting();
        }

        private void cboSearchField_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSorting();
        }

        // Grid Sorting
        private void dgvTenants_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = dgvTenants.Columns[e.ColumnIndex];
            string propertyName = column.DataPropertyName;

            if (string.IsNullOrEmpty(propertyName)) return;

            if (sortedColumn == propertyName)
            {
                isAscending = !isAscending;
            }
            else
            {
                sortedColumn = propertyName;
                isAscending = true;
            }

            ApplyFiltersAndSorting();
        }

        // Helper to get selected grid item
        private Tenant GetSelectedTenant()
        {
            if (dgvTenants.SelectedRows.Count > 0)
            {
                return dgvTenants.SelectedRows[0].DataBoundItem as Tenant;
            }

            MessageBox.Show("Please select a tenant from the list.", "No Selection", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
    }
}
