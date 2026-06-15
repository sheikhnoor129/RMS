using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using RentalManagement.Core.Models;
using RentalManagement.Core.Services;
using RentalManagement.Core.Interfaces;

namespace RentalManagement.WindowsApp
{
    public partial class RentalAgreementForm : Form
    {
        private readonly FormMode formMode;
        private readonly RentalAgreement currentAgreement;
        private readonly IRentalAgreementService agreementService;
        private readonly IPropertyService propertyService;
        private readonly ITenantService tenantService;

        public RentalAgreementForm(FormMode mode, RentalAgreement agreement = null)
        {
            InitializeComponent();
            this.formMode = mode;
            this.currentAgreement = agreement;
            this.agreementService = ServiceFactory.GetRentalAgreementService();
            this.propertyService = ServiceFactory.GetPropertyService();
            this.tenantService = ServiceFactory.GetTenantService();
        }

        private void RentalAgreementForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDropdowns();
                ConfigureFormLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading agreement details form: " + ex.Message, 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void LoadDropdowns()
        {
            // 1. Load Tenants
            var tenants = tenantService.GetAll();
            if (!tenants.Any())
            {
                throw new ApplicationException("No tenants exist in the database. Please add a tenant first.");
            }
            cboTenant.DataSource = tenants;
            cboTenant.DisplayMember = "FullName";
            cboTenant.ValueMember = "TenantId";

            // 2. Load Properties based on mode
            List<Property> properties;
            if (formMode == FormMode.Add)
            {
                properties = propertyService.GetAll()
                    .Where(p => string.Equals(p.Status, "Available", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (!properties.Any())
                {
                    throw new ApplicationException("No properties are currently marked as 'Available'. Please add a property or free up an existing one first.");
                }
            }
            else // Edit or View
            {
                // In Edit/View, load Available properties plus the property bound to this specific agreement (even if it is 'Rented')
                properties = propertyService.GetAll()
                    .Where(p => string.Equals(p.Status, "Available", StringComparison.OrdinalIgnoreCase) || p.PropertyId == currentAgreement.PropertyId)
                    .ToList();
            }

            cboProperty.DataSource = properties;
            cboProperty.DisplayMember = "Title";
            cboProperty.ValueMember = "PropertyId";
        }

        private void ConfigureFormLayout()
        {
            cboStatus.SelectedIndex = 0; // Active default
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddYears(1); // Default 1 year lease

            if (formMode == FormMode.Add)
            {
                this.Text = "Add Rental Agreement";
                lblFormHeader.Text = "Create Rental Agreement";
            }
            else // Edit or View
            {
                if (currentAgreement == null)
                {
                    MessageBox.Show("Agreement details not provided for loading.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                // Select property and tenant
                cboProperty.SelectedValue = currentAgreement.PropertyId;
                cboTenant.SelectedValue = currentAgreement.TenantId;

                dtpStartDate.Value = currentAgreement.StartDate;
                dtpEndDate.Value = currentAgreement.EndDate;

                txtMonthlyRent.Text = currentAgreement.MonthlyRent.ToString("F2");
                txtSecurityDeposit.Text = currentAgreement.SecurityDeposit.ToString("F2");
                txtNotes.Text = currentAgreement.Notes;

                cboStatus.SelectedItem = currentAgreement.Status;

                if (formMode == FormMode.Edit)
                {
                    this.Text = "Edit Rental Agreement";
                    lblFormHeader.Text = $"Edit Agreement: {currentAgreement.AgreementId}";
                }
                else if (formMode == FormMode.View)
                {
                    this.Text = "View Rental Agreement";
                    lblFormHeader.Text = $"Rental Agreement Details";

                    // Disable inputs for read-only view
                    cboProperty.Enabled = false;
                    cboTenant.Enabled = false;
                    dtpStartDate.Enabled = false;
                    dtpEndDate.Enabled = false;
                    txtMonthlyRent.ReadOnly = true;
                    txtSecurityDeposit.ReadOnly = true;
                    txtNotes.ReadOnly = true;
                    cboStatus.Enabled = false;

                    // Hide save, reposition cancel as "Close"
                    btnSave.Visible = false;
                    btnCancel.Text = "Close";
                    btnCancel.Left = btnSave.Left; // Move close button to primary position
                }
            }
        }

        private void cboProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-fill monthly rent and default deposit on selection change (only in Add mode)
            if (formMode == FormMode.Add && cboProperty.SelectedItem is Property selectedProp)
            {
                txtMonthlyRent.Text = selectedProp.RentAmount.ToString("F2");
                txtSecurityDeposit.Text = (selectedProp.RentAmount * 2).ToString("F2"); // Default deposit = 2 months rent
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                var agreement = new RentalAgreement
                {
                    AgreementId = formMode == FormMode.Add ? Guid.NewGuid().ToString() : currentAgreement.AgreementId,
                    PropertyId = cboProperty.SelectedValue.ToString(),
                    TenantId = cboTenant.SelectedValue.ToString(),
                    StartDate = dtpStartDate.Value.Date,
                    EndDate = dtpEndDate.Value.Date,
                    MonthlyRent = decimal.Parse(txtMonthlyRent.Text.Trim()),
                    SecurityDeposit = decimal.Parse(txtSecurityDeposit.Text.Trim()),
                    Status = cboStatus.SelectedItem.ToString(),
                    Notes = txtNotes.Text.Trim()
                };

                if (formMode == FormMode.Add)
                {
                    agreementService.Add(agreement);
                }
                else if (formMode == FormMode.Edit)
                {
                    agreementService.Update(agreement);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the agreement: " + ex.Message, 
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInputs()
        {
            if (cboProperty.SelectedValue == null)
            {
                ShowWarning("Please select a Property.");
                cboProperty.Focus();
                return false;
            }

            if (cboTenant.SelectedValue == null)
            {
                ShowWarning("Please select a Tenant.");
                cboTenant.Focus();
                return false;
            }

            if (dtpEndDate.Value.Date <= dtpStartDate.Value.Date)
            {
                ShowWarning("Agreement End Date must be after the Start Date.");
                dtpEndDate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMonthlyRent.Text))
            {
                ShowWarning("Monthly Rent amount is required.");
                txtMonthlyRent.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMonthlyRent.Text.Trim(), out decimal rent) || rent <= 0)
            {
                ShowWarning("Monthly Rent must be a positive numeric decimal value.");
                txtMonthlyRent.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSecurityDeposit.Text))
            {
                ShowWarning("Security Deposit amount is required.");
                txtSecurityDeposit.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSecurityDeposit.Text.Trim(), out decimal deposit) || deposit < 0)
            {
                ShowWarning("Security Deposit must be a positive numeric decimal value (or zero).");
                txtSecurityDeposit.Focus();
                return false;
            }

            if (cboStatus.SelectedItem == null)
            {
                ShowWarning("Agreement status must be selected.");
                cboStatus.Focus();
                return false;
            }

            return true;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
