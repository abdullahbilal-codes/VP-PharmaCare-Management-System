namespace PharmacyManagementSystem.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavAlerts = new System.Windows.Forms.Button();
            this.btnNavSales = new System.Windows.Forms.Button();
            this.btnNavPurchases = new System.Windows.Forms.Button();
            this.btnNavSuppliers = new System.Windows.Forms.Button();
            this.btnNavBatches = new System.Windows.Forms.Button();
            this.btnNavMedicines = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlSidebarHeader = new System.Windows.Forms.Panel();
            this.lblSidebarIcon = new System.Windows.Forms.Label();
            this.lblSidebarSub = new System.Windows.Forms.Label();
            this.lblSidebarLogo = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlDashboardHome = new System.Windows.Forms.Panel();
            this.btnQuickAlerts = new System.Windows.Forms.Button();
            this.btnQuickPurchase = new System.Windows.Forms.Button();
            this.btnQuickNewSale = new System.Windows.Forms.Button();
            this.btnRefreshDashboard = new System.Windows.Forms.Button();
            this.lblRecentSalesTitle = new System.Windows.Forms.Label();
            this.dgvRecentSales = new System.Windows.Forms.DataGridView();
            this.lblUrgentAlertsTitle = new System.Windows.Forms.Label();
            this.dgvUrgentAlerts = new System.Windows.Forms.DataGridView();
            this.cardTodaySales = new System.Windows.Forms.Panel();
            this.lblValTodaySales = new System.Windows.Forms.Label();
            this.lblCapTodaySales = new System.Windows.Forms.Label();
            this.cardExpiryAlerts = new System.Windows.Forms.Panel();
            this.lblValExpiry = new System.Windows.Forms.Label();
            this.lblCapExpiry = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.lblValLowStock = new System.Windows.Forms.Label();
            this.lblCapLowStock = new System.Windows.Forms.Label();
            this.cardStockUnits = new System.Windows.Forms.Panel();
            this.lblValStockUnits = new System.Windows.Forms.Label();
            this.lblCapStockUnits = new System.Windows.Forms.Label();
            this.cardTotalMeds = new System.Windows.Forms.Panel();
            this.lblValTotalMeds = new System.Windows.Forms.Label();
            this.lblCapTotalMeds = new System.Windows.Forms.Label();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarHeader.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlDashboardHome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentSales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrgentAlerts)).BeginInit();
            this.cardTodaySales.SuspendLayout();
            this.cardExpiryAlerts.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.cardStockUnits.SuspendLayout();
            this.cardTotalMeds.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlSidebar.Controls.Add(this.btnNavAlerts);
            this.pnlSidebar.Controls.Add(this.btnNavSales);
            this.pnlSidebar.Controls.Add(this.btnNavPurchases);
            this.pnlSidebar.Controls.Add(this.btnNavSuppliers);
            this.pnlSidebar.Controls.Add(this.btnNavBatches);
            this.pnlSidebar.Controls.Add(this.btnNavMedicines);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.pnlSidebarHeader);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 0, 12, 12);
            this.pnlSidebar.Size = new System.Drawing.Size(242, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(38)))), ((int)(((byte)(48)))));
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(12, 666);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(218, 42);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavUsers.Location = new System.Drawing.Point(12, 428);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavUsers.Size = new System.Drawing.Size(218, 42);
            this.btnNavUsers.TabIndex = 9;
            this.btnNavUsers.Text = "Staff & Accounts";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = false;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavReports.Location = new System.Drawing.Point(12, 386);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(218, 42);
            this.btnNavReports.TabIndex = 8;
            this.btnNavReports.Text = "Sales Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // btnNavAlerts
            // 
            this.btnNavAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavAlerts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavAlerts.FlatAppearance.BorderSize = 0;
            this.btnNavAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAlerts.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavAlerts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavAlerts.Location = new System.Drawing.Point(12, 344);
            this.btnNavAlerts.Name = "btnNavAlerts";
            this.btnNavAlerts.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavAlerts.Size = new System.Drawing.Size(218, 42);
            this.btnNavAlerts.TabIndex = 7;
            this.btnNavAlerts.Text = "Low Stock & Expiry Alerts";
            this.btnNavAlerts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAlerts.UseVisualStyleBackColor = false;
            this.btnNavAlerts.Click += new System.EventHandler(this.btnNavAlerts_Click);
            // 
            // btnNavSales
            // 
            this.btnNavSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavSales.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSales.FlatAppearance.BorderSize = 0;
            this.btnNavSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSales.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavSales.Location = new System.Drawing.Point(12, 302);
            this.btnNavSales.Name = "btnNavSales";
            this.btnNavSales.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavSales.Size = new System.Drawing.Size(218, 42);
            this.btnNavSales.TabIndex = 6;
            this.btnNavSales.Text = "Sales & Billing (POS)";
            this.btnNavSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSales.UseVisualStyleBackColor = false;
            this.btnNavSales.Click += new System.EventHandler(this.btnNavSales_Click);
            // 
            // btnNavPurchases
            // 
            this.btnNavPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavPurchases.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavPurchases.FlatAppearance.BorderSize = 0;
            this.btnNavPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPurchases.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavPurchases.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavPurchases.Location = new System.Drawing.Point(12, 260);
            this.btnNavPurchases.Name = "btnNavPurchases";
            this.btnNavPurchases.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavPurchases.Size = new System.Drawing.Size(218, 42);
            this.btnNavPurchases.TabIndex = 5;
            this.btnNavPurchases.Text = "Supplier Purchases";
            this.btnNavPurchases.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPurchases.UseVisualStyleBackColor = false;
            this.btnNavPurchases.Click += new System.EventHandler(this.btnNavPurchases_Click);
            // 
            // btnNavSuppliers
            // 
            this.btnNavSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavSuppliers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavSuppliers.FlatAppearance.BorderSize = 0;
            this.btnNavSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSuppliers.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavSuppliers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavSuppliers.Location = new System.Drawing.Point(12, 218);
            this.btnNavSuppliers.Name = "btnNavSuppliers";
            this.btnNavSuppliers.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavSuppliers.Size = new System.Drawing.Size(218, 42);
            this.btnNavSuppliers.TabIndex = 4;
            this.btnNavSuppliers.Text = "Suppliers";
            this.btnNavSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSuppliers.UseVisualStyleBackColor = false;
            this.btnNavSuppliers.Click += new System.EventHandler(this.btnNavSuppliers_Click);
            // 
            // btnNavBatches
            // 
            this.btnNavBatches.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavBatches.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavBatches.FlatAppearance.BorderSize = 0;
            this.btnNavBatches.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavBatches.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavBatches.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavBatches.Location = new System.Drawing.Point(12, 176);
            this.btnNavBatches.Name = "btnNavBatches";
            this.btnNavBatches.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavBatches.Size = new System.Drawing.Size(218, 42);
            this.btnNavBatches.TabIndex = 3;
            this.btnNavBatches.Text = "Batch-Wise Stock";
            this.btnNavBatches.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavBatches.UseVisualStyleBackColor = false;
            this.btnNavBatches.Click += new System.EventHandler(this.btnNavBatches_Click);
            // 
            // btnNavMedicines
            // 
            this.btnNavMedicines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.btnNavMedicines.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavMedicines.FlatAppearance.BorderSize = 0;
            this.btnNavMedicines.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNavMedicines.Location = new System.Drawing.Point(12, 134);
            this.btnNavMedicines.Name = "btnNavMedicines";
            this.btnNavMedicines.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavMedicines.Size = new System.Drawing.Size(218, 42);
            this.btnNavMedicines.TabIndex = 2;
            this.btnNavMedicines.Text = "Medicines & Categories";
            this.btnNavMedicines.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMedicines.UseVisualStyleBackColor = false;
            this.btnNavMedicines.Click += new System.EventHandler(this.btnNavMedicines_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(18)))), ((int)(((byte)(22)))));
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 92);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(218, 42);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "Dashboard Overview";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSidebarHeader
            // 
            this.pnlSidebarHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.pnlSidebarHeader.Controls.Add(this.lblSidebarIcon);
            this.pnlSidebarHeader.Controls.Add(this.lblSidebarSub);
            this.pnlSidebarHeader.Controls.Add(this.lblSidebarLogo);
            this.pnlSidebarHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarHeader.Location = new System.Drawing.Point(12, 0);
            this.pnlSidebarHeader.Name = "pnlSidebarHeader";
            this.pnlSidebarHeader.Size = new System.Drawing.Size(218, 92);
            this.pnlSidebarHeader.TabIndex = 0;
            // 
            // lblSidebarIcon
            // 
            this.lblSidebarIcon.Location = new System.Drawing.Point(4, 24);
            this.lblSidebarIcon.Name = "lblSidebarIcon";
            this.lblSidebarIcon.Size = new System.Drawing.Size(38, 38);
            this.lblSidebarIcon.TabIndex = 2;
            // 
            // lblSidebarSub
            // 
            this.lblSidebarSub.AutoSize = true;
            this.lblSidebarSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSidebarSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSidebarSub.Location = new System.Drawing.Point(50, 48);
            this.lblSidebarSub.Name = "lblSidebarSub";
            this.lblSidebarSub.Size = new System.Drawing.Size(161, 15);
            this.lblSidebarSub.TabIndex = 1;
            this.lblSidebarSub.Text = "Medical Store Management";
            // 
            // lblSidebarLogo
            // 
            this.lblSidebarLogo.AutoSize = true;
            this.lblSidebarLogo.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblSidebarLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lblSidebarLogo.Location = new System.Drawing.Point(49, 22);
            this.lblSidebarLogo.Name = "lblSidebarLogo";
            this.lblSidebarLogo.Size = new System.Drawing.Size(116, 25);
            this.lblSidebarLogo.TabIndex = 0;
            this.lblSidebarLogo.Text = "PharmaCare";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(19)))), ((int)(((byte)(24)))));
            this.pnlTopBar.Controls.Add(this.lblDateTime);
            this.pnlTopBar.Controls.Add(this.lblCurrentUser);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(242, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1038, 66);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblDateTime.Location = new System.Drawing.Point(758, 36);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(260, 18);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "27-Nov-2026 05:45 PM";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblCurrentUser.Location = new System.Drawing.Point(688, 12);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(330, 22);
            this.lblCurrentUser.TabIndex = 1;
            this.lblCurrentUser.Text = "● Online  |  Admin";
            this.lblCurrentUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblPageTitle.Location = new System.Drawing.Point(22, 24);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(215, 28);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard Overview";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(14)))), ((int)(((byte)(18)))));
            this.pnlContent.Controls.Add(this.pnlDashboardHome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(242, 66);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1038, 654);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlDashboardHome
            // 
            this.pnlDashboardHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(14)))), ((int)(((byte)(18)))));
            this.pnlDashboardHome.Controls.Add(this.btnQuickAlerts);
            this.pnlDashboardHome.Controls.Add(this.btnQuickPurchase);
            this.pnlDashboardHome.Controls.Add(this.btnQuickNewSale);
            this.pnlDashboardHome.Controls.Add(this.btnRefreshDashboard);
            this.pnlDashboardHome.Controls.Add(this.lblRecentSalesTitle);
            this.pnlDashboardHome.Controls.Add(this.dgvRecentSales);
            this.pnlDashboardHome.Controls.Add(this.lblUrgentAlertsTitle);
            this.pnlDashboardHome.Controls.Add(this.dgvUrgentAlerts);
            this.pnlDashboardHome.Controls.Add(this.cardTodaySales);
            this.pnlDashboardHome.Controls.Add(this.cardExpiryAlerts);
            this.pnlDashboardHome.Controls.Add(this.cardLowStock);
            this.pnlDashboardHome.Controls.Add(this.cardStockUnits);
            this.pnlDashboardHome.Controls.Add(this.cardTotalMeds);
            this.pnlDashboardHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboardHome.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboardHome.Name = "pnlDashboardHome";
            this.pnlDashboardHome.Padding = new System.Windows.Forms.Padding(20);
            this.pnlDashboardHome.Size = new System.Drawing.Size(1038, 654);
            this.pnlDashboardHome.TabIndex = 0;
            // 
            // btnQuickAlerts
            // 
            this.btnQuickAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.btnQuickAlerts.FlatAppearance.BorderSize = 0;
            this.btnQuickAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickAlerts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickAlerts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(18)))), ((int)(((byte)(22)))));
            this.btnQuickAlerts.Location = new System.Drawing.Point(378, 134);
            this.btnQuickAlerts.Name = "btnQuickAlerts";
            this.btnQuickAlerts.Size = new System.Drawing.Size(195, 36);
            this.btnQuickAlerts.TabIndex = 12;
            this.btnQuickAlerts.Text = "Inspect Stock & Expiry Alerts";
            this.btnQuickAlerts.UseVisualStyleBackColor = false;
            this.btnQuickAlerts.Click += new System.EventHandler(this.btnNavAlerts_Click);
            // 
            // btnQuickPurchase
            // 
            this.btnQuickPurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnQuickPurchase.FlatAppearance.BorderSize = 0;
            this.btnQuickPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickPurchase.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickPurchase.ForeColor = System.Drawing.Color.White;
            this.btnQuickPurchase.Location = new System.Drawing.Point(200, 134);
            this.btnQuickPurchase.Name = "btnQuickPurchase";
            this.btnQuickPurchase.Size = new System.Drawing.Size(166, 36);
            this.btnQuickPurchase.TabIndex = 11;
            this.btnQuickPurchase.Text = "+ Record Purchase";
            this.btnQuickPurchase.UseVisualStyleBackColor = false;
            this.btnQuickPurchase.Click += new System.EventHandler(this.btnNavPurchases_Click);
            // 
            // btnQuickNewSale
            // 
            this.btnQuickNewSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnQuickNewSale.FlatAppearance.BorderSize = 0;
            this.btnQuickNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickNewSale.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickNewSale.ForeColor = System.Drawing.Color.White;
            this.btnQuickNewSale.Location = new System.Drawing.Point(22, 134);
            this.btnQuickNewSale.Name = "btnQuickNewSale";
            this.btnQuickNewSale.Size = new System.Drawing.Size(166, 36);
            this.btnQuickNewSale.TabIndex = 10;
            this.btnQuickNewSale.Text = "+ New Customer Sale";
            this.btnQuickNewSale.UseVisualStyleBackColor = false;
            this.btnQuickNewSale.Click += new System.EventHandler(this.btnNavSales_Click);
            // 
            // btnRefreshDashboard
            // 
            this.btnRefreshDashboard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(46)))));
            this.btnRefreshDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnRefreshDashboard.Location = new System.Drawing.Point(898, 134);
            this.btnRefreshDashboard.Name = "btnRefreshDashboard";
            this.btnRefreshDashboard.Size = new System.Drawing.Size(116, 36);
            this.btnRefreshDashboard.TabIndex = 9;
            this.btnRefreshDashboard.Text = "Refresh Data";
            this.btnRefreshDashboard.UseVisualStyleBackColor = false;
            this.btnRefreshDashboard.Click += new System.EventHandler(this.btnRefreshDashboard_Click);
            // 
            // lblRecentSalesTitle
            // 
            this.lblRecentSalesTitle.AutoSize = true;
            this.lblRecentSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblRecentSalesTitle.Location = new System.Drawing.Point(22, 420);
            this.lblRecentSalesTitle.Name = "lblRecentSalesTitle";
            this.lblRecentSalesTitle.Size = new System.Drawing.Size(172, 20);
            this.lblRecentSalesTitle.TabIndex = 8;
            this.lblRecentSalesTitle.Text = "Recent Sales Invoices";
            // 
            // dgvRecentSales
            // 
            this.dgvRecentSales.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentSales.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.dgvRecentSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentSales.Location = new System.Drawing.Point(22, 446);
            this.dgvRecentSales.Name = "dgvRecentSales";
            this.dgvRecentSales.Size = new System.Drawing.Size(992, 186);
            this.dgvRecentSales.TabIndex = 7;
            // 
            // lblUrgentAlertsTitle
            // 
            this.lblUrgentAlertsTitle.AutoSize = true;
            this.lblUrgentAlertsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUrgentAlertsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblUrgentAlertsTitle.Location = new System.Drawing.Point(22, 186);
            this.lblUrgentAlertsTitle.Name = "lblUrgentAlertsTitle";
            this.lblUrgentAlertsTitle.Size = new System.Drawing.Size(272, 20);
            this.lblUrgentAlertsTitle.TabIndex = 6;
            this.lblUrgentAlertsTitle.Text = "Urgent Near-Expiry & Expired Batches";
            // 
            // dgvUrgentAlerts
            // 
            this.dgvUrgentAlerts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUrgentAlerts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.dgvUrgentAlerts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrgentAlerts.Location = new System.Drawing.Point(22, 212);
            this.dgvUrgentAlerts.Name = "dgvUrgentAlerts";
            this.dgvUrgentAlerts.Size = new System.Drawing.Size(992, 195);
            this.dgvUrgentAlerts.TabIndex = 5;
            // 
            // cardTodaySales
            // 
            this.cardTodaySales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.cardTodaySales.Controls.Add(this.lblValTodaySales);
            this.cardTodaySales.Controls.Add(this.lblCapTodaySales);
            this.cardTodaySales.Location = new System.Drawing.Point(810, 20);
            this.cardTodaySales.Name = "cardTodaySales";
            this.cardTodaySales.Size = new System.Drawing.Size(204, 96);
            this.cardTodaySales.TabIndex = 4;
            // 
            // lblValTodaySales
            // 
            this.lblValTodaySales.AutoSize = true;
            this.lblValTodaySales.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblValTodaySales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(222)))), ((int)(((byte)(128)))));
            this.lblValTodaySales.Location = new System.Drawing.Point(16, 42);
            this.lblValTodaySales.Name = "lblValTodaySales";
            this.lblValTodaySales.Size = new System.Drawing.Size(96, 32);
            this.lblValTodaySales.TabIndex = 1;
            this.lblValTodaySales.Text = "Rs. 0";
            // 
            // lblCapTodaySales
            // 
            this.lblCapTodaySales.AutoSize = true;
            this.lblCapTodaySales.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCapTodaySales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCapTodaySales.Location = new System.Drawing.Point(17, 14);
            this.lblCapTodaySales.Name = "lblCapTodaySales";
            this.lblCapTodaySales.Size = new System.Drawing.Size(100, 17);
            this.lblCapTodaySales.TabIndex = 0;
            this.lblCapTodaySales.Text = "Today\'s Revenue";
            // 
            // cardExpiryAlerts
            // 
            this.cardExpiryAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.cardExpiryAlerts.Controls.Add(this.lblValExpiry);
            this.cardExpiryAlerts.Controls.Add(this.lblCapExpiry);
            this.cardExpiryAlerts.Location = new System.Drawing.Point(613, 20);
            this.cardExpiryAlerts.Name = "cardExpiryAlerts";
            this.cardExpiryAlerts.Size = new System.Drawing.Size(185, 96);
            this.cardExpiryAlerts.TabIndex = 3;
            // 
            // lblValExpiry
            // 
            this.lblValExpiry.AutoSize = true;
            this.lblValExpiry.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValExpiry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblValExpiry.Location = new System.Drawing.Point(16, 38);
            this.lblValExpiry.Name = "lblValExpiry";
            this.lblValExpiry.Size = new System.Drawing.Size(34, 40);
            this.lblValExpiry.TabIndex = 1;
            this.lblValExpiry.Text = "0";
            // 
            // lblCapExpiry
            // 
            this.lblCapExpiry.AutoSize = true;
            this.lblCapExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCapExpiry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCapExpiry.Location = new System.Drawing.Point(17, 14);
            this.lblCapExpiry.Name = "lblCapExpiry";
            this.lblCapExpiry.Size = new System.Drawing.Size(134, 17);
            this.lblCapExpiry.TabIndex = 0;
            this.lblCapExpiry.Text = "Near-Expiry / Expired";
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.cardLowStock.Controls.Add(this.lblValLowStock);
            this.cardLowStock.Controls.Add(this.lblCapLowStock);
            this.cardLowStock.Location = new System.Drawing.Point(416, 20);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(185, 96);
            this.cardLowStock.TabIndex = 2;
            // 
            // lblValLowStock
            // 
            this.lblValLowStock.AutoSize = true;
            this.lblValLowStock.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblValLowStock.Location = new System.Drawing.Point(16, 38);
            this.lblValLowStock.Name = "lblValLowStock";
            this.lblValLowStock.Size = new System.Drawing.Size(34, 40);
            this.lblValLowStock.TabIndex = 1;
            this.lblValLowStock.Text = "0";
            // 
            // lblCapLowStock
            // 
            this.lblCapLowStock.AutoSize = true;
            this.lblCapLowStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCapLowStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCapLowStock.Location = new System.Drawing.Point(17, 14);
            this.lblCapLowStock.Name = "lblCapLowStock";
            this.lblCapLowStock.Size = new System.Drawing.Size(107, 17);
            this.lblCapLowStock.TabIndex = 0;
            this.lblCapLowStock.Text = "Low Stock Items";
            // 
            // cardStockUnits
            // 
            this.cardStockUnits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.cardStockUnits.Controls.Add(this.lblValStockUnits);
            this.cardStockUnits.Controls.Add(this.lblCapStockUnits);
            this.cardStockUnits.Location = new System.Drawing.Point(219, 20);
            this.cardStockUnits.Name = "cardStockUnits";
            this.cardStockUnits.Size = new System.Drawing.Size(185, 96);
            this.cardStockUnits.TabIndex = 1;
            // 
            // lblValStockUnits
            // 
            this.lblValStockUnits.AutoSize = true;
            this.lblValStockUnits.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValStockUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblValStockUnits.Location = new System.Drawing.Point(16, 38);
            this.lblValStockUnits.Name = "lblValStockUnits";
            this.lblValStockUnits.Size = new System.Drawing.Size(34, 40);
            this.lblValStockUnits.TabIndex = 1;
            this.lblValStockUnits.Text = "0";
            // 
            // lblCapStockUnits
            // 
            this.lblCapStockUnits.AutoSize = true;
            this.lblCapStockUnits.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCapStockUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCapStockUnits.Location = new System.Drawing.Point(17, 14);
            this.lblCapStockUnits.Name = "lblCapStockUnits";
            this.lblCapStockUnits.Size = new System.Drawing.Size(137, 17);
            this.lblCapStockUnits.TabIndex = 0;
            this.lblCapStockUnits.Text = "Available Stock Units";
            // 
            // cardTotalMeds
            // 
            this.cardTotalMeds.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.cardTotalMeds.Controls.Add(this.lblValTotalMeds);
            this.cardTotalMeds.Controls.Add(this.lblCapTotalMeds);
            this.cardTotalMeds.Location = new System.Drawing.Point(22, 20);
            this.cardTotalMeds.Name = "cardTotalMeds";
            this.cardTotalMeds.Size = new System.Drawing.Size(185, 96);
            this.cardTotalMeds.TabIndex = 0;
            // 
            // lblValTotalMeds
            // 
            this.lblValTotalMeds.AutoSize = true;
            this.lblValTotalMeds.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblValTotalMeds.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lblValTotalMeds.Location = new System.Drawing.Point(16, 38);
            this.lblValTotalMeds.Name = "lblValTotalMeds";
            this.lblValTotalMeds.Size = new System.Drawing.Size(34, 40);
            this.lblValTotalMeds.TabIndex = 1;
            this.lblValTotalMeds.Text = "0";
            // 
            // lblCapTotalMeds
            // 
            this.lblCapTotalMeds.AutoSize = true;
            this.lblCapTotalMeds.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCapTotalMeds.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCapTotalMeds.Location = new System.Drawing.Point(17, 14);
            this.lblCapTotalMeds.Name = "lblCapTotalMeds";
            this.lblCapTotalMeds.Size = new System.Drawing.Size(104, 17);
            this.lblCapTotalMeds.TabIndex = 0;
            this.lblCapTotalMeds.Text = "Total Medicines";
            // 
            // clockTimer
            // 
            this.clockTimer.Enabled = true;
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1120, 650);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pharmacy & Medical Store Management System";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarHeader.ResumeLayout(false);
            this.pnlSidebarHeader.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlDashboardHome.ResumeLayout(false);
            this.pnlDashboardHome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentSales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrgentAlerts)).EndInit();
            this.cardTodaySales.ResumeLayout(false);
            this.cardTodaySales.PerformLayout();
            this.cardExpiryAlerts.ResumeLayout(false);
            this.cardExpiryAlerts.PerformLayout();
            this.cardLowStock.ResumeLayout(false);
            this.cardLowStock.PerformLayout();
            this.cardStockUnits.ResumeLayout(false);
            this.cardStockUnits.PerformLayout();
            this.cardTotalMeds.ResumeLayout(false);
            this.cardTotalMeds.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarHeader;
        private System.Windows.Forms.Label lblSidebarIcon;
        private System.Windows.Forms.Label lblSidebarLogo;
        private System.Windows.Forms.Label lblSidebarSub;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavMedicines;
        private System.Windows.Forms.Button btnNavBatches;
        private System.Windows.Forms.Button btnNavSuppliers;
        private System.Windows.Forms.Button btnNavPurchases;
        private System.Windows.Forms.Button btnNavSales;
        private System.Windows.Forms.Button btnNavAlerts;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlDashboardHome;
        private System.Windows.Forms.Panel cardTotalMeds;
        private System.Windows.Forms.Label lblCapTotalMeds;
        private System.Windows.Forms.Label lblValTotalMeds;
        private System.Windows.Forms.Panel cardStockUnits;
        private System.Windows.Forms.Label lblCapStockUnits;
        private System.Windows.Forms.Label lblValStockUnits;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblCapLowStock;
        private System.Windows.Forms.Label lblValLowStock;
        private System.Windows.Forms.Panel cardExpiryAlerts;
        private System.Windows.Forms.Label lblCapExpiry;
        private System.Windows.Forms.Label lblValExpiry;
        private System.Windows.Forms.Panel cardTodaySales;
        private System.Windows.Forms.Label lblCapTodaySales;
        private System.Windows.Forms.Label lblValTodaySales;
        private System.Windows.Forms.Label lblUrgentAlertsTitle;
        private System.Windows.Forms.DataGridView dgvUrgentAlerts;
        private System.Windows.Forms.Label lblRecentSalesTitle;
        private System.Windows.Forms.DataGridView dgvRecentSales;
        private System.Windows.Forms.Button btnRefreshDashboard;
        private System.Windows.Forms.Button btnQuickNewSale;
        private System.Windows.Forms.Button btnQuickPurchase;
        private System.Windows.Forms.Button btnQuickAlerts;
        private System.Windows.Forms.Timer clockTimer;
    }
}
