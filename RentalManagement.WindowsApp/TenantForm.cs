using System;
using System.Windows.Forms;
using RentalManagement.Core.Models;
using RentalManagement.Core.Services;
using RentalManagement.Core.Interfaces;

namespace RentalManagement.WindowsApp
{
    public partial class TenantForm : Form
    {
        private readonly FormMode formMode;
        private readonly Tenant currentTenant;
        private readonly ITenantService tenantService;

        public TenantForm(FormMode mode, Tenant tenant = null)
        {
            InitializeComponent();
            this.formMode = mode;
            this.currentTenant = tenant;
            this.tenantService = ServiceFactory.GetTenantService();

            ConfigureFormLayout();
        }

        private void ConfigureFormLayout()
        {
            if (formMode == FormMode.Add)
            {
                this.Text = "Add Tenant";
                lblFormHeader.Text = "Add New Tenant";
            }
            else // Edit or View
            {
                if (currentTenant == null)
                {
                    MessageBox.Show("Tenant details not provided for loading.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                // Pre-fill fields
                txtFullName.Text = currentTenant.FullName;
                txtEmail.Text = currentTenant.Email;
                txtPhone.Text = currentTenant.Phone;
                txtCNIC.Text = currentTenant.CNIC;
                txtAddress.Text = currentTenant.Address;
                txtEmergencyContact.Text = currentTenant.EmergencyContact;

                if (formMode == FormMode.Edit)
                {
                    this.Text = "Edit Tenant";
                    lblFormHeader.Text = $"Edit Tenant: {currentTenant.FullName}";
                }
                else if (formMode == FormMode.View)
                {
                    this.Text = "View Tenant";
                    lblFormHeader.Text = $"Tenant: {currentTenant.FullName}";

                    // Disable inputs for read-only view
                    txtFullName.ReadOnly = true;
                    txtEmail.ReadOnly = true;
                    txtPhone.ReadOnly = true;
                    txtCNIC.ReadOnly = true;
                    txtAddress.ReadOnly = true;
                    txtEmergencyContact.ReadOnly = true;

                    // Hide save, reposition cancel as "Close"
                    btnSave.Visible = false;
                    btnCancel.Text = "Close";
                    btnCancel.Left = btnSave.Left; // Move close button to primary position
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                var tenant = new Tenant
                {
                    TenantId = formMode == FormMode.Add ? Guid.NewGuid().ToString() : currentTenant.TenantId,
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    CNIC = txtCNIC.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    EmergencyContact = txtEmergencyContact.Text.Trim()
                };

                if (formMode == FormMode.Add)
                {
                    tenantService.Add(tenant);
                }
                else if (formMode == FormMode.Edit)
                {
                    tenantService.Update(tenant);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the tenant: " + ex.Message, 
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
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                ShowWarning("Full Name is required.");
                txtFullName.Focus();
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                ShowWarning("Email address is required.");
                txtEmail.Focus();
                return false;
            }

            // Check if email contains '@' and '.'
            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowWarning("Please enter a valid email address (must contain '@' and '.').");
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                ShowWarning("Phone number is required.");
                txtPhone.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCNIC.Text))
            {
                ShowWarning("CNIC is required.");
                txtCNIC.Focus();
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
