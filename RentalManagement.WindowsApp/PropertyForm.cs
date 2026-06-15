using System;
using System.Windows.Forms;
using RentalManagement.Core.Models;
using RentalManagement.Core.Services;
using RentalManagement.Core.Interfaces;

namespace RentalManagement.WindowsApp
{
    public partial class PropertyForm : Form
    {
        private readonly FormMode formMode;
        private readonly Property currentProperty;
        private readonly IPropertyService propertyService;

        public PropertyForm(FormMode mode, Property property = null)
        {
            InitializeComponent();
            this.formMode = mode;
            this.currentProperty = property;
            this.propertyService = ServiceFactory.GetPropertyService();

            ConfigureFormLayout();
        }

        private void ConfigureFormLayout()
        {
            // Populate defaults
            cboType.SelectedIndex = 0; // Apartment
            cboStatus.SelectedIndex = 0; // Available

            if (formMode == FormMode.Add)
            {
                this.Text = "Add Property";
                lblFormHeader.Text = "Add New Property";
            }
            else // Edit or View
            {
                if (currentProperty == null)
                {
                    MessageBox.Show("Property details not provided for loading.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                // Pre-fill fields
                txtTitle.Text = currentProperty.Title;
                txtAddress.Text = currentProperty.Address;
                txtDescription.Text = currentProperty.Description;
                txtRentAmount.Text = currentProperty.RentAmount.ToString("F2");

                cboType.SelectedItem = currentProperty.Type;
                cboStatus.SelectedItem = currentProperty.Status;

                if (formMode == FormMode.Edit)
                {
                    this.Text = "Edit Property";
                    lblFormHeader.Text = $"Edit Property: {currentProperty.Title}";
                }
                else if (formMode == FormMode.View)
                {
                    this.Text = "View Property";
                    lblFormHeader.Text = $"Property: {currentProperty.Title}";

                    // Disable inputs for read-only view
                    txtTitle.ReadOnly = true;
                    txtAddress.ReadOnly = true;
                    txtDescription.ReadOnly = true;
                    txtRentAmount.ReadOnly = true;
                    cboType.Enabled = false;
                    cboStatus.Enabled = false;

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
                var property = new Property
                {
                    PropertyId = formMode == FormMode.Add ? Guid.NewGuid().ToString() : currentProperty.PropertyId,
                    Title = txtTitle.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    Type = cboType.SelectedItem.ToString(),
                    RentAmount = decimal.Parse(txtRentAmount.Text.Trim()),
                    Status = cboStatus.SelectedItem.ToString(),
                    Description = txtDescription.Text.Trim()
                };

                if (formMode == FormMode.Add)
                {
                    propertyService.Add(property);
                }
                else if (formMode == FormMode.Edit)
                {
                    propertyService.Update(property);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving the property: " + ex.Message, 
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
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ShowWarning("Property Title is required.");
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                ShowWarning("Property Address is required.");
                txtAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRentAmount.Text))
            {
                ShowWarning("Rent Amount is required.");
                txtRentAmount.Focus();
                return false;
            }

            if (!decimal.TryParse(txtRentAmount.Text.Trim(), out decimal rent) || rent <= 0)
            {
                ShowWarning("Rent Amount must be a positive numeric decimal value.");
                txtRentAmount.Focus();
                return false;
            }

            if (cboType.SelectedItem == null)
            {
                ShowWarning("Property Type must be selected.");
                cboType.Focus();
                return false;
            }

            if (cboStatus.SelectedItem == null)
            {
                ShowWarning("Property Status must be selected.");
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
