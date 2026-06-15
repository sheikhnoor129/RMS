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
    public partial class AgreementsControl : UserControl
    {
        private readonly IRentalAgreementService agreementService;
        private List<RentalAgreement> agreementsList;
        private string sortedColumn = "StartDate";
        private bool isAscending = false; // Sort descending by default (newest first)

        public AgreementsControl()
        {
            InitializeComponent();
            agreementService = ServiceFactory.GetRentalAgreementService();
            agreementsList = new List<RentalAgreement>();
        }

        private void AgreementsControl_Load(object sender, EventArgs e)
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
                agreementsList = await agreementService.GetAllAsync();
                ApplyFiltersAndSorting();
            }
            catch (Exception ex)
            {
                MainForm.Instance.UpdateStatus("Error loading agreements.");
                MainForm.Instance.ShowErrorMessage("Load Error", "Failed to retrieve rental agreements: " + ex.Message);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            lblLoading.Visible = isLoading;
            dgvAgreements.Visible = !isLoading;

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
            var filtered = agreementService.Search(keyword, statusFilter);

            // Apply LINQ sorting
            if (!string.IsNullOrEmpty(sortedColumn) && filtered.Any())
            {
                var propertyInfo = typeof(RentalAgreement).GetProperty(sortedColumn);
                if (propertyInfo != null)
                {
                    filtered = isAscending
                        ? filtered.OrderBy(a => propertyInfo.GetValue(a, null)).ToList()
                        : filtered.OrderByDescending(a => propertyInfo.GetValue(a, null)).ToList();
                }
            }

            // Update UI
            bindingSourceAgreements.DataSource = filtered;
            lblRecordCount.Text = $"Showing {filtered.Count} records";
            MainForm.Instance.UpdateStatus("Agreements loaded.", filtered.Count);
        }

        // Toolbar Events
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new RentalAgreementForm(FormMode.Add))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("New agreement created successfully.");
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedAgreement();
            if (selected == null) return;

            using (var form = new RentalAgreementForm(FormMode.Edit, selected))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MainForm.Instance.UpdateStatus("Agreement details updated successfully.");
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedAgreement();
            if (selected == null) return;

            using (var form = new RentalAgreementForm(FormMode.View, selected))
            {
                form.ShowDialog();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = GetSelectedAgreement();
            if (selected == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete this agreement for '{selected.PropertyTitle}'? This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    agreementService.Delete(selected.AgreementId);
                    LoadData();
                    MainForm.Instance.UpdateStatus($"Agreement '{selected.AgreementId}' deleted.");
                }
                catch (Exception ex)
                {
                    MainForm.Instance.ShowErrorMessage("Delete Error", "Could not delete rental agreement: " + ex.Message);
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
        private void dgvAgreements_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = dgvAgreements.Columns[e.ColumnIndex];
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
        private RentalAgreement GetSelectedAgreement()
        {
            if (dgvAgreements.SelectedRows.Count > 0)
            {
                return dgvAgreements.SelectedRows[0].DataBoundItem as RentalAgreement;
            }

            MessageBox.Show("Please select a rental agreement from the list.", "No Selection", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }
    }
}
