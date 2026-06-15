using System;
using System.Drawing;
using System.Windows.Forms;

namespace RentalManagement.WindowsApp
{
    public partial class MainForm : Form
    {
        private DashboardControl dashboardControl;
        private PropertiesControl propertiesControl;
        private TenantsControl tenantsControl;
        private AgreementsControl agreementsControl;

        // Static reference to allow controls to update the status bar easily
        public static MainForm Instance { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            Instance = this;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Instantiate UserControls
                dashboardControl = new DashboardControl();
                propertiesControl = new PropertiesControl();
                tenantsControl = new TenantsControl();
                agreementsControl = new AgreementsControl();

                // Load Dashboard on startup
                ShowControl(dashboardControl, "Dashboard");
                SetActiveButton(btnDashboard);
                UpdateDateTimeLabel();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Initialization Error", "An error occurred during application startup: " + ex.Message);
            }
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeLabel();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowControl(dashboardControl, "Dashboard");
            SetActiveButton(btnDashboard);
        }

        private void btnProperties_Click(object sender, EventArgs e)
        {
            ShowControl(propertiesControl, "Properties");
            SetActiveButton(btnProperties);
        }

        private void btnTenants_Click(object sender, EventArgs e)
        {
            ShowControl(tenantsControl, "Tenants");
            SetActiveButton(btnTenants);
        }

        private void btnAgreements_Click(object sender, EventArgs e)
        {
            ShowControl(agreementsControl, "Agreements");
            SetActiveButton(btnAgreements);
        }

        // Swaps user controls in the right-side content panel
        private void ShowControl(UserControl control, string viewName)
        {
            try
            {
                contentPanel.Controls.Clear();
                control.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(control);

                lblViewName.Text = $"View: {viewName}";

                // Trigger a refresh/load method on the control if applicable
                if (control is DashboardControl dbCtrl)
                {
                    dbCtrl.LoadDashboard();
                }
                else if (control is PropertiesControl propCtrl)
                {
                    propCtrl.LoadData();
                }
                else if (control is TenantsControl tenCtrl)
                {
                    tenCtrl.LoadData();
                }
                else if (control is AgreementsControl agreeCtrl)
                {
                    agreeCtrl.LoadData();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Navigation Error", $"Failed to load view '{viewName}': {ex.Message}");
            }
        }

        // Highlights the active sidebar navigation button
        private void SetActiveButton(Button activeBtn)
        {
            btnDashboard.BackColor = Color.FromArgb(26, 43, 74);
            btnProperties.BackColor = Color.FromArgb(26, 43, 74);
            btnTenants.BackColor = Color.FromArgb(26, 43, 74);
            btnAgreements.BackColor = Color.FromArgb(26, 43, 74);

            activeBtn.BackColor = Color.FromArgb(37, 56, 92);
        }

        // Helper to update status message and count
        public void UpdateStatus(string actionText, int recordCount = -1)
        {
            lblLastAction.Text = actionText;
            if (recordCount >= 0)
            {
                lblRecordCount.Text = $"Total Records: {recordCount}";
            }
        }

        // Helper to show errors safely without crashing the main form
        public void ShowErrorMessage(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void UpdateDateTimeLabel()
        {
            lblDateTime.Text = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
        }
    }
}
