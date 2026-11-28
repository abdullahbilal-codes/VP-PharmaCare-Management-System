namespace PharmacyManagementSystem.Forms
{
    partial class ReportsForm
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
            this.pnlReportFilters = new System.Windows.Forms.Panel();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnThisMonth = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.pnlReportSummary = new System.Windows.Forms.Panel();
            this.lblSumRevenue = new System.Windows.Forms.Label();
            this.lblSumDiscount = new System.Windows.Forms.Label();
            this.lblSumUnits = new System.Windows.Forms.Label();
            this.lblSumBills = new System.Windows.Forms.Label();
            this.tabReportGrids = new System.Windows.Forms.TabControl();
            this.tabSalesList = new System.Windows.Forms.TabPage();
            this.dgvSalesReport = new System.Windows.Forms.DataGridView();
            this.tabTopMedicines = new System.Windows.Forms.TabPage();
            this.dgvTopMedicines = new System.Windows.Forms.DataGridView();
            this.pnlReportFilters.SuspendLayout();
            this.pnlReportSummary.SuspendLayout();
            this.tabReportGrids.SuspendLayout();
            this.tabSalesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).BeginInit();
            this.tabTopMedicines.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopMedicines)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlReportFilters
            // 
            this.pnlReportFilters.BackColor = System.Drawing.Color.White;
            this.pnlReportFilters.Controls.Add(this.btnPrintReport);
            this.pnlReportFilters.Controls.Add(this.btnExportCsv);
            this.pnlReportFilters.Controls.Add(this.btnGenerateReport);
            this.pnlReportFilters.Controls.Add(this.btnThisMonth);
            this.pnlReportFilters.Controls.Add(this.btnToday);
            this.pnlReportFilters.Controls.Add(this.dtpToDate);
            this.pnlReportFilters.Controls.Add(this.lblToDate);
            this.pnlReportFilters.Controls.Add(this.dtpFromDate);
            this.pnlReportFilters.Controls.Add(this.lblFromDate);
            this.pnlReportFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportFilters.Location = new System.Drawing.Point(12, 12);
            this.pnlReportFilters.Name = "pnlReportFilters";
            this.pnlReportFilters.Size = new System.Drawing.Size(1006, 62);
            this.pnlReportFilters.TabIndex = 0;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.btnPrintReport.FlatAppearance.BorderSize = 0;
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(878, 13);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(114, 36);
            this.btnPrintReport.TabIndex = 8;
            this.btnPrintReport.Text = "Print Preview";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(754, 13);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(114, 36);
            this.btnExportCsv.TabIndex = 7;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnGenerateReport.FlatAppearance.BorderSize = 0;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(555, 13);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(130, 36);
            this.btnGenerateReport.TabIndex = 6;
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // btnThisMonth
            // 
            this.btnThisMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnThisMonth.FlatAppearance.BorderSize = 0;
            this.btnThisMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThisMonth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThisMonth.Location = new System.Drawing.Point(435, 14);
            this.btnThisMonth.Name = "btnThisMonth";
            this.btnThisMonth.Size = new System.Drawing.Size(108, 34);
            this.btnThisMonth.TabIndex = 5;
            this.btnThisMonth.Text = "Monthly";
            this.btnThisMonth.UseVisualStyleBackColor = false;
            this.btnThisMonth.Click += new System.EventHandler(this.btnThisMonth_Click);
            // 
            // btnToday
            // 
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnToday.FlatAppearance.BorderSize = 0;
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToday.Location = new System.Drawing.Point(335, 14);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(90, 34);
            this.btnToday.TabIndex = 4;
            this.btnToday.Text = "Daily";
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(205, 19);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(115, 23);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(175, 22);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(24, 15);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "To:";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(54, 19);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(115, 23);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(12, 22);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(38, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "From:";
            // 
            // pnlReportSummary
            // 
            this.pnlReportSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.pnlReportSummary.Controls.Add(this.lblSumRevenue);
            this.pnlReportSummary.Controls.Add(this.lblSumDiscount);
            this.pnlReportSummary.Controls.Add(this.lblSumUnits);
            this.pnlReportSummary.Controls.Add(this.lblSumBills);
            this.pnlReportSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportSummary.Location = new System.Drawing.Point(12, 74);
            this.pnlReportSummary.Name = "pnlReportSummary";
            this.pnlReportSummary.Size = new System.Drawing.Size(1006, 52);
            this.pnlReportSummary.TabIndex = 1;
            // 
            // lblSumRevenue
            // 
            this.lblSumRevenue.AutoSize = true;
            this.lblSumRevenue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSumRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(231)))), ((int)(((byte)(183)))));
            this.lblSumRevenue.Location = new System.Drawing.Point(680, 15);
            this.lblSumRevenue.Name = "lblSumRevenue";
            this.lblSumRevenue.Size = new System.Drawing.Size(179, 21);
            this.lblSumRevenue.TabIndex = 3;
            this.lblSumRevenue.Text = "Net Revenue: Rs. 0.00";
            // 
            // lblSumDiscount
            // 
            this.lblSumDiscount.AutoSize = true;
            this.lblSumDiscount.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSumDiscount.ForeColor = System.Drawing.Color.White;
            this.lblSumDiscount.Location = new System.Drawing.Point(435, 16);
            this.lblSumDiscount.Name = "lblSumDiscount";
            this.lblSumDiscount.Size = new System.Drawing.Size(142, 19);
            this.lblSumDiscount.TabIndex = 2;
            this.lblSumDiscount.Text = "Discounts: Rs. 0.00";
            // 
            // lblSumUnits
            // 
            this.lblSumUnits.AutoSize = true;
            this.lblSumUnits.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSumUnits.ForeColor = System.Drawing.Color.White;
            this.lblSumUnits.Location = new System.Drawing.Point(220, 16);
            this.lblSumUnits.Name = "lblSumUnits";
            this.lblSumUnits.Size = new System.Drawing.Size(101, 19);
            this.lblSumUnits.TabIndex = 1;
            this.lblSumUnits.Text = "Items Sold: 0";
            // 
            // lblSumBills
            // 
            this.lblSumBills.AutoSize = true;
            this.lblSumBills.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSumBills.ForeColor = System.Drawing.Color.White;
            this.lblSumBills.Location = new System.Drawing.Point(18, 16);
            this.lblSumBills.Name = "lblSumBills";
            this.lblSumBills.Size = new System.Drawing.Size(102, 19);
            this.lblSumBills.TabIndex = 0;
            this.lblSumBills.Text = "Total Bills: 0";
            // 
            // tabReportGrids
            // 
            this.tabReportGrids.Controls.Add(this.tabSalesList);
            this.tabReportGrids.Controls.Add(this.tabTopMedicines);
            this.tabReportGrids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReportGrids.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabReportGrids.Location = new System.Drawing.Point(12, 126);
            this.tabReportGrids.Name = "tabReportGrids";
            this.tabReportGrids.SelectedIndex = 0;
            this.tabReportGrids.Size = new System.Drawing.Size(1006, 492);
            this.tabReportGrids.TabIndex = 2;
            // 
            // tabSalesList
            // 
            this.tabSalesList.BackColor = System.Drawing.Color.White;
            this.tabSalesList.Controls.Add(this.dgvSalesReport);
            this.tabSalesList.Location = new System.Drawing.Point(4, 26);
            this.tabSalesList.Name = "tabSalesList";
            this.tabSalesList.Padding = new System.Windows.Forms.Padding(10);
            this.tabSalesList.Size = new System.Drawing.Size(998, 462);
            this.tabSalesList.TabIndex = 0;
            this.tabSalesList.Text = "Sales Transactions";
            // 
            // dgvSalesReport
            // 
            this.dgvSalesReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesReport.Location = new System.Drawing.Point(10, 10);
            this.dgvSalesReport.Name = "dgvSalesReport";
            this.dgvSalesReport.Size = new System.Drawing.Size(978, 442);
            this.dgvSalesReport.TabIndex = 0;
            // 
            // tabTopMedicines
            // 
            this.tabTopMedicines.BackColor = System.Drawing.Color.White;
            this.tabTopMedicines.Controls.Add(this.dgvTopMedicines);
            this.tabTopMedicines.Location = new System.Drawing.Point(4, 26);
            this.tabTopMedicines.Name = "tabTopMedicines";
            this.tabTopMedicines.Padding = new System.Windows.Forms.Padding(10);
            this.tabTopMedicines.Size = new System.Drawing.Size(998, 462);
            this.tabTopMedicines.TabIndex = 1;
            this.tabTopMedicines.Text = "Top Selling Medicines";
            // 
            // dgvTopMedicines
            // 
            this.dgvTopMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopMedicines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopMedicines.Location = new System.Drawing.Point(10, 10);
            this.dgvTopMedicines.Name = "dgvTopMedicines";
            this.dgvTopMedicines.Size = new System.Drawing.Size(978, 442);
            this.dgvTopMedicines.TabIndex = 0;
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.tabReportGrids);
            this.Controls.Add(this.pnlReportSummary);
            this.Controls.Add(this.pnlReportFilters);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReportsForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Sales Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlReportFilters.ResumeLayout(false);
            this.pnlReportFilters.PerformLayout();
            this.pnlReportSummary.ResumeLayout(false);
            this.pnlReportSummary.PerformLayout();
            this.tabReportGrids.ResumeLayout(false);
            this.tabSalesList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).EndInit();
            this.tabTopMedicines.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopMedicines)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlReportFilters;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnThisMonth;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel pnlReportSummary;
        private System.Windows.Forms.Label lblSumBills;
        private System.Windows.Forms.Label lblSumUnits;
        private System.Windows.Forms.Label lblSumDiscount;
        private System.Windows.Forms.Label lblSumRevenue;
        private System.Windows.Forms.TabControl tabReportGrids;
        private System.Windows.Forms.TabPage tabSalesList;
        private System.Windows.Forms.DataGridView dgvSalesReport;
        private System.Windows.Forms.TabPage tabTopMedicines;
        private System.Windows.Forms.DataGridView dgvTopMedicines;
    }
}
