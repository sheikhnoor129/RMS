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
    public partial class PropertiesControl : UserControl
    {
        private readonly IPropertyService propertyService;
        private List<Property> propertiesList;
        private string sortedColumn = "Title";
        private bool isAscending = true;

        public PropertiesControl()
        {
            InitializeComponent();
            propertyService = ServiceFactory.GetPropertyService();
            propertiesList = new List<Property>();
        }

        private void PropertiesControl_Load(object sender, EventArgs e)
        {
            cboStatusFilter.SelectedIndex = 0; // Select 'All'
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
                // Fetch list from database asynchronously
                propertiesList = await propertyService.GetAllAsync();
                ApplyFiltersAndSorting();
            }
            catch (Exception ex)
            {
                MainForm.Instance.UpdateStatus("Error loading properties.");
                MainForm.Instance.ShowErrorMessage("Load Error", "Failed to retrieve properties: " + ex.Message);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            lblLoading.Visible = isLoading;
            dgvProperties.Visible = !isLoading;

            // Enable or disable actions
            btnAdd.Enabled = !isLoading;
            btnEdit.Enabled = !isLoading;
            btnView.Enabled = !isLoading;
            btnDelete.Enabled = !isLoading;
            btnRefresh.Enabled = !isLoading;
            txtSearch.Enabled = !isLoading;
            cboStatusFilter.Enabled = !isLoading;
            btnSearch.Enabled = !isLoading;
        }

        private void ApplyFiltersAndSorting()
        {
            string keyword = txtSearch.Text.Trim();
            string statusFilter = cboStatusFilter.SelectedItem?.ToString() ?? "All";

            // Use the service's search method
            var filtered = propertyService.Search(keyword, statusFilter);

            // Apply LINQ sorting
            if (!string.IsNullOrEmpty(sortedColumn) && filtered.Any())
            {
                var propertyInfo = typeof(Property).GetProperty(sortedColumn);
                if (propertyInfo != null)
                {
                    filtered = isAscending
                        ? filtered.OrderBy(p => propertyInfo.GetValue(p, null)).ToList()
                        : filtered.OrderByDescending(p => propertyInfo.GetValue(p, null)).ToList();
                }
            }

            // Update UI
            bindingSourceProperties.DataSource = filtered;
            lblRecordCount.Text = $"Showing {filtered.Count} records";
            MainForm.Instance.UpdateStatus("Properties loaded.", filtered.Count);
        }

        // Toolbar Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new PropertyForm(FormMode.Add))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("New property added successfully.");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProperty();
            if (selected == null) return;

            using (var form = new PropertyForm(FormMode.Edit, selected))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("Property details updated successfully.");
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProperty();
            if (selected == null) return;

            using (var form = new PropertyForm(FormMode.View, selected))
            {
                form.ShowDialog();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedProperty();
            if (selected == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{selected.Title}'? This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    propertyService.Delete(selected.PropertyId);
                    LoadData();
                    MainForm.Instance.UpdateStatus($"Property '{selected.Title}' deleted.");
                }
                catch (Exception ex)
                {
                    MainForm.Instance.ShowErrorMessage("Delete Error", "Could not delete property: " + ex.Message);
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

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSorting();
        }

        // Grid Sorting
        private void dgvProperties_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = dgvProperties.Columns[e.ColumnIndex];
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
        private Property GetSelectedProperty()
        {
            if (dgvProperties.SelectedRows.Count > 0)
            {
                return dgvProperties.SelectedRows[0].DataBoundItem as Property;
            }
            
            MessageBox.Show("Please select a property from the list.", "No Selection", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
    }
}
