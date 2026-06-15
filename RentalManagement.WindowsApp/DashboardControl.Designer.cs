namespace RentalManagement.WindowsApp
{
    partial class DashboardControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanelCards = new System.Windows.Forms.TableLayoutPanel();
            this.panelActiveAgreements = new System.Windows.Forms.Panel();
            this.lblActiveAgreements = new System.Windows.Forms.Label();
            this.labelActiveAgreementsTitle = new System.Windows.Forms.Label();
            this.panelTotalTenants = new System.Windows.Forms.Panel();
            this.lblTotalTenants = new System.Windows.Forms.Label();
            this.labelTotalTenantsTitle = new System.Windows.Forms.Label();
            this.panelAvailableProperties = new System.Windows.Forms.Panel();
            this.lblAvailableProperties = new System.Windows.Forms.Label();
            this.labelAvailablePropertiesTitle = new System.Windows.Forms.Label();
            this.panelTotalProperties = new System.Windows.Forms.Panel();
            this.lblTotalProperties = new System.Windows.Forms.Label();
            this.labelTotalPropertiesTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanelCharts = new System.Windows.Forms.TableLayoutPanel();
            this.panelChartBar = new System.Windows.Forms.Panel();
            this.labelBarTitle = new System.Windows.Forms.Label();
            this.cartesianChart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            this.panelChartPie = new System.Windows.Forms.Panel();
            this.labelPieTitle = new System.Windows.Forms.Label();
            this.pieChart1 = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            this.lblDashboardHeader = new System.Windows.Forms.Label();
            this.tableLayoutPanelCards.SuspendLayout();
            this.panelActiveAgreements.SuspendLayout();
            this.panelTotalTenants.SuspendLayout();
            this.panelAvailableProperties.SuspendLayout();
            this.panelTotalProperties.SuspendLayout();
            this.tableLayoutPanelCharts.SuspendLayout();
            this.panelChartBar.SuspendLayout();
            this.panelChartPie.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanelCards
            // 
            this.tableLayoutPanelCards.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanelCards.ColumnCount = 4;
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanelCards.Controls.Add(this.panelActiveAgreements, 3, 0);
            this.tableLayoutPanelCards.Controls.Add(this.panelTotalTenants, 2, 0);
            this.tableLayoutPanelCards.Controls.Add(this.panelAvailableProperties, 1, 0);
            this.tableLayoutPanelCards.Controls.Add(this.panelTotalProperties, 0, 0);
            this.tableLayoutPanelCards.Location = new System.Drawing.Point(20, 50);
            this.tableLayoutPanelCards.Name = "tableLayoutPanelCards";
            this.tableLayoutPanelCards.RowCount = 1;
            this.tableLayoutPanelCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelCards.Size = new System.Drawing.Size(944, 120);
            this.tableLayoutPanelCards.TabIndex = 0;
            // 
            // panelActiveAgreements
            // 
            this.panelActiveAgreements.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.panelActiveAgreements.Controls.Add(this.lblActiveAgreements);
            this.panelActiveAgreements.Controls.Add(this.labelActiveAgreementsTitle);
            this.panelActiveAgreements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActiveAgreements.Location = new System.Drawing.Point(718, 5);
            this.panelActiveAgreements.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelActiveAgreements.Name = "panelActiveAgreements";
            this.panelActiveAgreements.Size = new System.Drawing.Size(216, 110);
            this.panelActiveAgreements.TabIndex = 3;
            // 
            // lblActiveAgreements
            // 
            this.lblActiveAgreements.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblActiveAgreements.AutoSize = true;
            this.lblActiveAgreements.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveAgreements.ForeColor = System.Drawing.Color.White;
            this.lblActiveAgreements.Location = new System.Drawing.Point(10, 35);
            this.lblActiveAgreements.Name = "lblActiveAgreements";
            this.lblActiveAgreements.Size = new System.Drawing.Size(60, 72);
            this.lblActiveAgreements.TabIndex = 1;
            this.lblActiveAgreements.Text = "0";
            // 
            // labelActiveAgreementsTitle
            // 
            this.labelActiveAgreementsTitle.AutoSize = true;
            this.labelActiveAgreementsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelActiveAgreementsTitle.ForeColor = System.Drawing.Color.White;
            this.labelActiveAgreementsTitle.Location = new System.Drawing.Point(12, 12);
            this.labelActiveAgreementsTitle.Name = "labelActiveAgreementsTitle";
            this.labelActiveAgreementsTitle.Size = new System.Drawing.Size(155, 23);
            this.labelActiveAgreementsTitle.TabIndex = 0;
            this.labelActiveAgreementsTitle.Text = "Active Agreements";
            // 
            // panelTotalTenants
            // 
            this.panelTotalTenants.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.panelTotalTenants.Controls.Add(this.lblTotalTenants);
            this.panelTotalTenants.Controls.Add(this.labelTotalTenantsTitle);
            this.panelTotalTenants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalTenants.Location = new System.Drawing.Point(482, 5);
            this.panelTotalTenants.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelTotalTenants.Name = "panelTotalTenants";
            this.panelTotalTenants.Size = new System.Drawing.Size(216, 110);
            this.panelTotalTenants.TabIndex = 2;
            // 
            // lblTotalTenants
            // 
            this.lblTotalTenants.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalTenants.AutoSize = true;
            this.lblTotalTenants.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTenants.ForeColor = System.Drawing.Color.White;
            this.lblTotalTenants.Location = new System.Drawing.Point(10, 35);
            this.lblTotalTenants.Name = "lblTotalTenants";
            this.lblTotalTenants.Size = new System.Drawing.Size(60, 72);
            this.lblTotalTenants.TabIndex = 1;
            this.lblTotalTenants.Text = "0";
            // 
            // labelTotalTenantsTitle
            // 
            this.labelTotalTenantsTitle.AutoSize = true;
            this.labelTotalTenantsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalTenantsTitle.ForeColor = System.Drawing.Color.White;
            this.labelTotalTenantsTitle.Location = new System.Drawing.Point(12, 12);
            this.labelTotalTenantsTitle.Name = "labelTotalTenantsTitle";
            this.labelTotalTenantsTitle.Size = new System.Drawing.Size(109, 23);
            this.labelTotalTenantsTitle.TabIndex = 0;
            this.labelTotalTenantsTitle.Text = "Total Tenants";
            // 
            // panelAvailableProperties
            // 
            this.panelAvailableProperties.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.panelAvailableProperties.Controls.Add(this.lblAvailableProperties);
            this.panelAvailableProperties.Controls.Add(this.labelAvailablePropertiesTitle);
            this.panelAvailableProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAvailableProperties.Location = new System.Drawing.Point(246, 5);
            this.panelAvailableProperties.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelAvailableProperties.Name = "panelAvailableProperties";
            this.panelAvailableProperties.Size = new System.Drawing.Size(216, 110);
            this.panelAvailableProperties.TabIndex = 1;
            // 
            // lblAvailableProperties
            // 
            this.lblAvailableProperties.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAvailableProperties.AutoSize = true;
            this.lblAvailableProperties.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableProperties.ForeColor = System.Drawing.Color.White;
            this.lblAvailableProperties.Location = new System.Drawing.Point(10, 35);
            this.lblAvailableProperties.Name = "lblAvailableProperties";
            this.lblAvailableProperties.Size = new System.Drawing.Size(60, 72);
            this.lblAvailableProperties.TabIndex = 1;
            this.lblAvailableProperties.Text = "0";
            // 
            // labelAvailablePropertiesTitle
            // 
            this.labelAvailablePropertiesTitle.AutoSize = true;
            this.labelAvailablePropertiesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAvailablePropertiesTitle.ForeColor = System.Drawing.Color.White;
            this.labelAvailablePropertiesTitle.Location = new System.Drawing.Point(12, 12);
            this.labelAvailablePropertiesTitle.Name = "labelAvailablePropertiesTitle";
            this.labelAvailablePropertiesTitle.Size = new System.Drawing.Size(162, 23);
            this.labelAvailablePropertiesTitle.TabIndex = 0;
            this.labelAvailablePropertiesTitle.Text = "Available Properties";
            // 
            // panelTotalProperties
            // 
            this.panelTotalProperties.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.panelTotalProperties.Controls.Add(this.lblTotalProperties);
            this.panelTotalProperties.Controls.Add(this.labelTotalPropertiesTitle);
            this.panelTotalProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTotalProperties.Location = new System.Drawing.Point(10, 5);
            this.panelTotalProperties.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.panelTotalProperties.Name = "panelTotalProperties";
            this.panelTotalProperties.Size = new System.Drawing.Size(216, 110);
            this.panelTotalProperties.TabIndex = 0;
            // 
            // lblTotalProperties
            // 
            this.lblTotalProperties.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalProperties.AutoSize = true;
            this.lblTotalProperties.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalProperties.ForeColor = System.Drawing.Color.White;
            this.lblTotalProperties.Location = new System.Drawing.Point(10, 35);
            this.lblTotalProperties.Name = "lblTotalProperties";
            this.lblTotalProperties.Size = new System.Drawing.Size(60, 72);
            this.lblTotalProperties.TabIndex = 1;
            this.lblTotalProperties.Text = "0";
            // 
            // labelTotalPropertiesTitle
            // 
            this.labelTotalPropertiesTitle.AutoSize = true;
            this.labelTotalPropertiesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalPropertiesTitle.ForeColor = System.Drawing.Color.White;
            this.labelTotalPropertiesTitle.Location = new System.Drawing.Point(12, 12);
            this.labelTotalPropertiesTitle.Name = "labelTotalPropertiesTitle";
            this.labelTotalPropertiesTitle.Size = new System.Drawing.Size(128, 23);
            this.labelTotalPropertiesTitle.TabIndex = 0;
            this.labelTotalPropertiesTitle.Text = "Total Properties";
            // 
            // tableLayoutPanelCharts
            // 
            this.tableLayoutPanelCharts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanelCharts.ColumnCount = 2;
            this.tableLayoutPanelCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelCharts.Controls.Add(this.panelChartBar, 0, 0);
            this.tableLayoutPanelCharts.Controls.Add(this.panelChartPie, 1, 0);
            this.tableLayoutPanelCharts.Location = new System.Drawing.Point(20, 190);
            this.tableLayoutPanelCharts.Name = "tableLayoutPanelCharts";
            this.tableLayoutPanelCharts.RowCount = 1;
            this.tableLayoutPanelCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelCharts.Size = new System.Drawing.Size(944, 490);
            this.tableLayoutPanelCharts.TabIndex = 1;
            // 
            // panelChartBar
            // 
            this.panelChartBar.BackColor = System.Drawing.Color.White;
            this.panelChartBar.Controls.Add(this.labelBarTitle);
            this.panelChartBar.Controls.Add(this.cartesianChart1);
            this.panelChartBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartBar.Location = new System.Drawing.Point(10, 10);
            this.panelChartBar.Margin = new System.Windows.Forms.Padding(10);
            this.panelChartBar.Name = "panelChartBar";
            this.panelChartBar.Padding = new System.Windows.Forms.Padding(15);
            this.panelChartBar.Size = new System.Drawing.Size(452, 470);
            this.panelChartBar.TabIndex = 0;
            // 
            // labelBarTitle
            // 
            this.labelBarTitle.AutoSize = true;
            this.labelBarTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBarTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.labelBarTitle.Location = new System.Drawing.Point(15, 15);
            this.labelBarTitle.Name = "labelBarTitle";
            this.labelBarTitle.Size = new System.Drawing.Size(187, 28);
            this.labelBarTitle.TabIndex = 1;
            this.labelBarTitle.Text = "Properties by Status";
            // 
            // cartesianChart1
            // 
            this.cartesianChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cartesianChart1.Location = new System.Drawing.Point(15, 60);
            this.cartesianChart1.Name = "cartesianChart1";
            this.cartesianChart1.Size = new System.Drawing.Size(422, 385);
            this.cartesianChart1.TabIndex = 0;
            // 
            // panelChartPie
            // 
            this.panelChartPie.BackColor = System.Drawing.Color.White;
            this.panelChartPie.Controls.Add(this.labelPieTitle);
            this.panelChartPie.Controls.Add(this.pieChart1);
            this.panelChartPie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChartPie.Location = new System.Drawing.Point(482, 10);
            this.panelChartPie.Margin = new System.Windows.Forms.Padding(10);
            this.panelChartPie.Name = "panelChartPie";
            this.panelChartPie.Padding = new System.Windows.Forms.Padding(15);
            this.panelChartPie.Size = new System.Drawing.Size(452, 470);
            this.panelChartPie.TabIndex = 1;
            // 
            // labelPieTitle
            // 
            this.labelPieTitle.AutoSize = true;
            this.labelPieTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPieTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.labelPieTitle.Location = new System.Drawing.Point(15, 15);
            this.labelPieTitle.Name = "labelPieTitle";
            this.labelPieTitle.Size = new System.Drawing.Size(296, 28);
            this.labelPieTitle.TabIndex = 1;
            this.labelPieTitle.Text = "Agreement Status Distribution";
            // 
            // pieChart1
            // 
            this.pieChart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pieChart1.Location = new System.Drawing.Point(15, 60);
            this.pieChart1.Name = "pieChart1";
            this.pieChart1.Size = new System.Drawing.Size(422, 385);
            this.pieChart1.TabIndex = 0;
            // 
            // lblDashboardHeader
            // 
            this.lblDashboardHeader.AutoSize = true;
            this.lblDashboardHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDashboardHeader.Location = new System.Drawing.Point(20, 10);
            this.lblDashboardHeader.Name = "lblDashboardHeader";
            this.lblDashboardHeader.Size = new System.Drawing.Size(299, 37);
            this.lblDashboardHeader.TabIndex = 2;
            this.lblDashboardHeader.Text = "Real Estate Dashboard";
            // 
            // DashboardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.lblDashboardHeader);
            this.Controls.Add(this.tableLayoutPanelCharts);
            this.Controls.Add(this.tableLayoutPanelCards);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(984, 699);
            this.tableLayoutPanelCards.ResumeLayout(false);
            this.panelActiveAgreements.ResumeLayout(false);
            this.panelActiveAgreements.PerformLayout();
            this.panelTotalTenants.ResumeLayout(false);
            this.panelTotalTenants.PerformLayout();
            this.panelAvailableProperties.ResumeLayout(false);
            this.panelAvailableProperties.PerformLayout();
            this.panelTotalProperties.ResumeLayout(false);
            this.panelTotalProperties.PerformLayout();
            this.tableLayoutPanelCharts.ResumeLayout(false);
            this.panelChartBar.ResumeLayout(false);
            this.panelChartBar.PerformLayout();
            this.panelChartPie.ResumeLayout(false);
            this.panelChartPie.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelCards;
        private System.Windows.Forms.Panel panelTotalProperties;
        private System.Windows.Forms.Label lblTotalProperties;
        private System.Windows.Forms.Label labelTotalPropertiesTitle;
        private System.Windows.Forms.Panel panelAvailableProperties;
        private System.Windows.Forms.Label lblAvailableProperties;
        private System.Windows.Forms.Label labelAvailablePropertiesTitle;
        private System.Windows.Forms.Panel panelTotalTenants;
        private System.Windows.Forms.Label lblTotalTenants;
        private System.Windows.Forms.Label labelTotalTenantsTitle;
        private System.Windows.Forms.Panel panelActiveAgreements;
        private System.Windows.Forms.Label lblActiveAgreements;
        private System.Windows.Forms.Label labelActiveAgreementsTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelCharts;
        private System.Windows.Forms.Panel panelChartBar;
        private System.Windows.Forms.Label labelBarTitle;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
        private System.Windows.Forms.Panel panelChartPie;
        private System.Windows.Forms.Label labelPieTitle;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart1;
        private System.Windows.Forms.Label lblDashboardHeader;
    }
}
