namespace PharmacyManagementSystem.Forms
{
    partial class AlertsForm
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
            this.pnlAlertHeader = new System.Windows.Forms.Panel();
            this.btnRefreshAlerts = new System.Windows.Forms.Button();
            this.numNearDays = new System.Windows.Forms.NumericUpDown();
            this.lblNearDays = new System.Windows.Forms.Label();
            this.lblAlertCounts = new System.Windows.Forms.Label();
            this.tabAlerts = new System.Windows.Forms.TabControl();
            this.tabLowStock = new System.Windows.Forms.TabPage();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.tabNearExpiry = new System.Windows.Forms.TabPage();
            this.dgvNearExpiry = new System.Windows.Forms.DataGridView();
            this.tabExpired = new System.Windows.Forms.TabPage();
            this.dgvExpired = new System.Windows.Forms.DataGridView();
            this.pnlAlertHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNearDays)).BeginInit();
            this.tabAlerts.SuspendLayout();
            this.tabLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.tabNearExpiry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNearExpiry)).BeginInit();
            this.tabExpired.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpired)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAlertHeader
            // 
            this.pnlAlertHeader.BackColor = System.Drawing.Color.White;
            this.pnlAlertHeader.Controls.Add(this.btnRefreshAlerts);
            this.pnlAlertHeader.Controls.Add(this.numNearDays);
            this.pnlAlertHeader.Controls.Add(this.lblNearDays);
            this.pnlAlertHeader.Controls.Add(this.lblAlertCounts);
            this.pnlAlertHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAlertHeader.Location = new System.Drawing.Point(12, 12);
            this.pnlAlertHeader.Name = "pnlAlertHeader";
            this.pnlAlertHeader.Size = new System.Drawing.Size(1006, 56);
            this.pnlAlertHeader.TabIndex = 0;
            // 
            // btnRefreshAlerts
            // 
            this.btnRefreshAlerts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnRefreshAlerts.FlatAppearance.BorderSize = 0;
            this.btnRefreshAlerts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshAlerts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefreshAlerts.ForeColor = System.Drawing.Color.White;
            this.btnRefreshAlerts.Location = new System.Drawing.Point(870, 11);
            this.btnRefreshAlerts.Name = "btnRefreshAlerts";
            this.btnRefreshAlerts.Size = new System.Drawing.Size(120, 34);
            this.btnRefreshAlerts.TabIndex = 3;
            this.btnRefreshAlerts.Text = "Refresh Alerts";
            this.btnRefreshAlerts.UseVisualStyleBackColor = false;
            this.btnRefreshAlerts.Click += new System.EventHandler(this.btnRefreshAlerts_Click);
            // 
            // numNearDays
            // 
            this.numNearDays.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numNearDays.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numNearDays.Location = new System.Drawing.Point(775, 16);
            this.numNearDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numNearDays.Minimum = new decimal(new int[] { 7, 0, 0, 0 });
            this.numNearDays.Name = "numNearDays";
            this.numNearDays.Size = new System.Drawing.Size(78, 24);
            this.numNearDays.TabIndex = 2;
            this.numNearDays.Value = new decimal(new int[] { 30, 0, 0, 0 });
            this.numNearDays.ValueChanged += new System.EventHandler(this.numNearDays_ValueChanged);
            // 
            // lblNearDays
            // 
            this.lblNearDays.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNearDays.AutoSize = true;
            this.lblNearDays.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNearDays.Location = new System.Drawing.Point(635, 19);
            this.lblNearDays.Name = "lblNearDays";
            this.lblNearDays.Size = new System.Drawing.Size(134, 17);
            this.lblNearDays.TabIndex = 1;
            this.lblNearDays.Text = "Near-Expiry Window:";
            // 
            // lblAlertCounts
            // 
            this.lblAlertCounts.AutoSize = true;
            this.lblAlertCounts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAlertCounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.lblAlertCounts.Location = new System.Drawing.Point(16, 18);
            this.lblAlertCounts.Name = "lblAlertCounts";
            this.lblAlertCounts.Size = new System.Drawing.Size(346, 19);
            this.lblAlertCounts.TabIndex = 0;
            this.lblAlertCounts.Text = "Low Stock: 0  |  Near-Expiry: 0  |  Expired: 0";
            // 
            // tabAlerts
            // 
            this.tabAlerts.Controls.Add(this.tabLowStock);
            this.tabAlerts.Controls.Add(this.tabNearExpiry);
            this.tabAlerts.Controls.Add(this.tabExpired);
            this.tabAlerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAlerts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabAlerts.Location = new System.Drawing.Point(12, 68);
            this.tabAlerts.Name = "tabAlerts";
            this.tabAlerts.SelectedIndex = 0;
            this.tabAlerts.Size = new System.Drawing.Size(1006, 550);
            this.tabAlerts.TabIndex = 1;
            // 
            // tabLowStock
            // 
            this.tabLowStock.BackColor = System.Drawing.Color.White;
            this.tabLowStock.Controls.Add(this.dgvLowStock);
            this.tabLowStock.Location = new System.Drawing.Point(4, 26);
            this.tabLowStock.Name = "tabLowStock";
            this.tabLowStock.Padding = new System.Windows.Forms.Padding(10);
            this.tabLowStock.Size = new System.Drawing.Size(998, 520);
            this.tabLowStock.TabIndex = 0;
            this.tabLowStock.Text = "Low-Stock Medicines";
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStock.Location = new System.Drawing.Point(10, 10);
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.Size = new System.Drawing.Size(978, 500);
            this.dgvLowStock.TabIndex = 0;
            // 
            // tabNearExpiry
            // 
            this.tabNearExpiry.BackColor = System.Drawing.Color.White;
            this.tabNearExpiry.Controls.Add(this.dgvNearExpiry);
            this.tabNearExpiry.Location = new System.Drawing.Point(4, 26);
            this.tabNearExpiry.Name = "tabNearExpiry";
            this.tabNearExpiry.Padding = new System.Windows.Forms.Padding(10);
            this.tabNearExpiry.Size = new System.Drawing.Size(998, 520);
            this.tabNearExpiry.TabIndex = 1;
            this.tabNearExpiry.Text = "Near-Expiry Batches";
            // 
            // dgvNearExpiry
            // 
            this.dgvNearExpiry.BackgroundColor = System.Drawing.Color.White;
            this.dgvNearExpiry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNearExpiry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNearExpiry.Location = new System.Drawing.Point(10, 10);
            this.dgvNearExpiry.Name = "dgvNearExpiry";
            this.dgvNearExpiry.Size = new System.Drawing.Size(978, 500);
            this.dgvNearExpiry.TabIndex = 0;
            // 
            // tabExpired
            // 
            this.tabExpired.BackColor = System.Drawing.Color.White;
            this.tabExpired.Controls.Add(this.dgvExpired);
            this.tabExpired.Location = new System.Drawing.Point(4, 26);
            this.tabExpired.Name = "tabExpired";
            this.tabExpired.Padding = new System.Windows.Forms.Padding(10);
            this.tabExpired.Size = new System.Drawing.Size(998, 520);
            this.tabExpired.TabIndex = 2;
            this.tabExpired.Text = "Expired Medicines (Blocked From Sale)";
            // 
            // dgvExpired
            // 
            this.dgvExpired.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpired.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExpired.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExpired.Location = new System.Drawing.Point(10, 10);
            this.dgvExpired.Name = "dgvExpired";
            this.dgvExpired.Size = new System.Drawing.Size(978, 500);
            this.dgvExpired.TabIndex = 0;
            // 
            // AlertsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.tabAlerts);
            this.Controls.Add(this.pnlAlertHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "AlertsForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Stock & Expiry Alerts";
            this.Load += new System.EventHandler(this.AlertsForm_Load);
            this.pnlAlertHeader.ResumeLayout(false);
            this.pnlAlertHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNearDays)).EndInit();
            this.tabAlerts.ResumeLayout(false);
            this.tabLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.tabNearExpiry.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNearExpiry)).EndInit();
            this.tabExpired.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpired)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlAlertHeader;
        private System.Windows.Forms.Label lblAlertCounts;
        private System.Windows.Forms.Label lblNearDays;
        private System.Windows.Forms.NumericUpDown numNearDays;
        private System.Windows.Forms.Button btnRefreshAlerts;
        private System.Windows.Forms.TabControl tabAlerts;
        private System.Windows.Forms.TabPage tabLowStock;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.TabPage tabNearExpiry;
        private System.Windows.Forms.DataGridView dgvNearExpiry;
        private System.Windows.Forms.TabPage tabExpired;
        private System.Windows.Forms.DataGridView dgvExpired;
    }
}
