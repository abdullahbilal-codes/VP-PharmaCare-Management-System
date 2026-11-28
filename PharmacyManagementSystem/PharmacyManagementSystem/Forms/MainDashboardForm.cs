using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;

namespace PharmacyManagementSystem.Forms
{
    public partial class MainDashboardForm : Form
    {
        private readonly SalesRepository _salesRepo = new SalesRepository();
        private readonly MedicineRepository _medRepo = new MedicineRepository();
        private Form _activeChildForm;

        public MainDashboardForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            UiTheme.ApplyFormChrome(this);
            UiTheme.EnableDoubleBuffering(pnlSidebar);
            UiTheme.EnableDoubleBuffering(pnlTopBar);
            UiTheme.EnableDoubleBuffering(pnlContent);
            UiTheme.EnableDoubleBuffering(pnlDashboardHome);

            pnlSidebar.BackColor = UiTheme.BgSidebar;
            pnlSidebarHeader.BackColor = UiTheme.BgSidebar;
            pnlTopBar.BackColor = UiTheme.BgTopBar;
            pnlContent.BackColor = UiTheme.BgCanvas;
            pnlDashboardHome.BackColor = UiTheme.BgCanvas;

            // Sidebar subtle right divider + rounded Rx+ logo + header divider
            UiTheme.StyleRxLogoControl(lblSidebarIcon, 10);
            pnlSidebar.Paint += (s, e) =>
            {
                using (Pen border = new Pen(UiTheme.BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(border, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
                }
            };
            pnlSidebarHeader.Paint += (s, e) =>
            {
                using (Pen divider = new Pen(UiTheme.BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(divider, 4, pnlSidebarHeader.Height - 1, pnlSidebarHeader.Width - 4, pnlSidebarHeader.Height - 1);
                }
            };
            pnlTopBar.Paint += (s, e) =>
            {
                UiTheme.ConfigureHighQualityGraphics(e.Graphics);
                using (Pen divider = new Pen(UiTheme.BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(divider, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
                }
                using (Font eyebrowFont = new Font("Segoe UI", 7.75F, FontStyle.Bold))
                using (SolidBrush eyebrowBrush = new SolidBrush(UiTheme.TextSecondary))
                {
                    e.Graphics.DrawString("PHARMACY & MEDICAL STORE", eyebrowFont, eyebrowBrush, 24, 9);
                }
            };

            // Sidebar nav pills (rounded)
            Button[] navButtons = new[]
            {
                btnNavDashboard, btnNavMedicines, btnNavBatches, btnNavSuppliers,
                btnNavPurchases, btnNavSales, btnNavAlerts, btnNavReports, btnNavUsers
            };
            foreach (Button btn in navButtons)
            {
                UiTheme.StyleButton(btn, btn == btnNavDashboard ? ButtonVariant.NavActive : ButtonVariant.NavIdle, 10);
            }
            UiTheme.StyleButton(btnLogout, ButtonVariant.Danger, 10);

            // Clean dark rounded KPI cards (no side stripes)
            UiTheme.StyleCardPanel(cardTotalMeds, 12);
            UiTheme.StyleCardPanel(cardStockUnits, 12);
            UiTheme.StyleCardPanel(cardLowStock, 12);
            UiTheme.StyleCardPanel(cardExpiryAlerts, 12);
            UiTheme.StyleCardPanel(cardTodaySales, 12);

            // Quick action buttons (rounded)
            UiTheme.StyleButton(btnQuickNewSale, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnQuickPurchase, ButtonVariant.Info, 10);
            UiTheme.StyleButton(btnQuickAlerts, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnRefreshDashboard, ButtonVariant.SecondaryDark, 10);
            lblUrgentAlertsTitle.UseMnemonic = false;
            lblRecentSalesTitle.UseMnemonic = false;
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            UiTheme.StyleDataGridView(dgvUrgentAlerts);
            UiTheme.StyleDataGridView(dgvRecentSales);

            if (SessionManager.CurrentUser != null)
            {
                lblCurrentUser.Text = $"● Online  |  {SessionManager.CurrentUser.FullName} ({SessionManager.CurrentUser.Role})";
            }

            ApplyRolePermissions();
            LoadDashboardData();
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

        private void ApplyRolePermissions()
        {
            // Admin: all modules
            // Pharmacist: all except Staff & Accounts
            // Cashier: Dashboard, Medicines (view), Batches (view), Sales & Billing, Alerts, Reports
            bool isAdmin = SessionManager.IsAdmin;
            bool canPurchase = SessionManager.CanManagePurchases;

            btnNavUsers.Visible = isAdmin;
            btnNavPurchases.Visible = canPurchase;
            btnNavSuppliers.Visible = canPurchase;
            btnQuickPurchase.Visible = canPurchase;
        }

        private void LoadDashboardData()
        {
            try
            {
                DataRow summary = _salesRepo.GetDashboardSummary();
                if (summary != null)
                {
                    lblValTotalMeds.Text = Convert.ToString(summary["TotalMedicines"]);
                    lblValStockUnits.Text = Convert.ToString(summary["TotalAvailableUnits"]);
                    lblValLowStock.Text = Convert.ToString(summary["LowStockCount"]);
                    int near = Convert.ToInt32(summary["NearExpiryCount"]);
                    int expired = Convert.ToInt32(summary["ExpiredCount"]);
                    lblValExpiry.Text = (near + expired).ToString();
                    lblValTodaySales.Text = "Rs. " + Convert.ToDecimal(summary["TodaySales"]).ToString("N0");
                }

                DataTable urgent = _medRepo.GetNearExpiryBatches(30);
                DataTable expiredDt = _medRepo.GetExpiredBatches();
                foreach (DataRow er in expiredDt.Rows)
                {
                    DataRow nr = urgent.NewRow();
                    nr["BatchId"] = er["BatchId"];
                    nr["MedicineName"] = "[EXPIRED] " + er["MedicineName"];
                    nr["BatchNumber"] = er["BatchNumber"];
                    nr["ExpiryDate"] = er["ExpiryDate"];
                    nr["DaysRemaining"] = -Convert.ToInt32(er["DaysExpired"]);
                    nr["Quantity"] = er["Quantity"];
                    nr["SellingPrice"] = 0;
                    urgent.Rows.InsertAt(nr, 0);
                }
                dgvUrgentAlerts.DataSource = urgent;

                DataTable recentSales = _salesRepo.GetSalesReport(DateTime.Today.AddDays(-7), DateTime.Today);
                dgvRecentSales.DataSource = recentSales;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data: " + ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HighlightNavButton(Button activeButton)
        {
            Button[] buttons = new[]
            {
                btnNavDashboard, btnNavMedicines, btnNavBatches, btnNavSuppliers,
                btnNavPurchases, btnNavSales, btnNavAlerts, btnNavReports, btnNavUsers
            };

            foreach (Button btn in buttons)
            {
                UiTheme.SetNavButtonActive(btn, btn == activeButton);
            }
        }

        private void OpenChildForm(Form child, Button navButton, string title)
        {
            HighlightNavButton(navButton);
            lblPageTitle.Text = title;

            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            pnlDashboardHome.Visible = false;
            _activeChildForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.BringToFront();
            child.Show();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            HighlightNavButton(btnNavDashboard);
            lblPageTitle.Text = "Dashboard Overview";
            pnlDashboardHome.Visible = true;
            pnlDashboardHome.BringToFront();
            LoadDashboardData();
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            OpenChildForm(new MedicinesForm(), btnNavMedicines, "Medicines & Categories");
        }

        private void btnNavBatches_Click(object sender, EventArgs e)
        {
            OpenChildForm(new BatchesForm(), btnNavBatches, "Batch-Wise Stock Management");
        }

        private void btnNavSuppliers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuppliersForm(), btnNavSuppliers, "Supplier Directory");
        }

        private void btnNavPurchases_Click(object sender, EventArgs e)
        {
            OpenChildForm(new PurchasesForm(), btnNavPurchases, "Supplier Purchases & Stock Intake");
        }

        private void btnNavSales_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SalesBillingForm(), btnNavSales, "Customer Sales & Billing (FEFO POS)");
        }

        private void btnNavAlerts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AlertsForm(), btnNavAlerts, "Low Stock, Near-Expiry & Expired Alerts");
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ReportsForm(), btnNavReports, "Daily & Monthly Sales Reports");
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new UsersForm(), btnNavUsers, "Staff Accounts & Role Permissions");
        }

        private void btnRefreshDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }
    }
}
