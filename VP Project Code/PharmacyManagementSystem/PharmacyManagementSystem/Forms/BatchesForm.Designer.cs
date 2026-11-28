namespace PharmacyManagementSystem.Forms
{
    partial class BatchesForm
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
            this.grpBatchForm = new System.Windows.Forms.GroupBox();
            this.btnClearBatch = new System.Windows.Forms.Button();
            this.btnSaveBatch = new System.Windows.Forms.Button();
            this.numSellPrice = new System.Windows.Forms.NumericUpDown();
            this.lblSellPrice = new System.Windows.Forms.Label();
            this.numPurchasePrice = new System.Windows.Forms.NumericUpDown();
            this.lblPurchasePrice = new System.Windows.Forms.Label();
            this.numBatchQty = new System.Windows.Forms.NumericUpDown();
            this.lblBatchQty = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.txtBatchNumber = new System.Windows.Forms.TextBox();
            this.lblBatchNumber = new System.Windows.Forms.Label();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cboMedicine = new System.Windows.Forms.ComboBox();
            this.lblMedicine = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnRefreshBatches = new System.Windows.Forms.Button();
            this.cboFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.txtSearchBatch = new System.Windows.Forms.TextBox();
            this.lblSearchBatch = new System.Windows.Forms.Label();
            this.dgvBatches = new System.Windows.Forms.DataGridView();
            this.grpBatchForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSellPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchQty)).BeginInit();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBatches)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBatchForm
            // 
            this.grpBatchForm.BackColor = System.Drawing.Color.White;
            this.grpBatchForm.Controls.Add(this.btnClearBatch);
            this.grpBatchForm.Controls.Add(this.btnSaveBatch);
            this.grpBatchForm.Controls.Add(this.numSellPrice);
            this.grpBatchForm.Controls.Add(this.lblSellPrice);
            this.grpBatchForm.Controls.Add(this.numPurchasePrice);
            this.grpBatchForm.Controls.Add(this.lblPurchasePrice);
            this.grpBatchForm.Controls.Add(this.numBatchQty);
            this.grpBatchForm.Controls.Add(this.lblBatchQty);
            this.grpBatchForm.Controls.Add(this.dtpExpiry);
            this.grpBatchForm.Controls.Add(this.lblExpiry);
            this.grpBatchForm.Controls.Add(this.txtBatchNumber);
            this.grpBatchForm.Controls.Add(this.lblBatchNumber);
            this.grpBatchForm.Controls.Add(this.cboSupplier);
            this.grpBatchForm.Controls.Add(this.lblSupplier);
            this.grpBatchForm.Controls.Add(this.cboMedicine);
            this.grpBatchForm.Controls.Add(this.lblMedicine);
            this.grpBatchForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpBatchForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBatchForm.Location = new System.Drawing.Point(12, 12);
            this.grpBatchForm.Name = "grpBatchForm";
            this.grpBatchForm.Size = new System.Drawing.Size(320, 606);
            this.grpBatchForm.TabIndex = 0;
            this.grpBatchForm.TabStop = false;
            this.grpBatchForm.Text = "Batch Stock Details";
            // 
            // btnClearBatch
            // 
            this.btnClearBatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearBatch.FlatAppearance.BorderSize = 0;
            this.btnClearBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearBatch.Location = new System.Drawing.Point(168, 430);
            this.btnClearBatch.Name = "btnClearBatch";
            this.btnClearBatch.Size = new System.Drawing.Size(134, 38);
            this.btnClearBatch.TabIndex = 15;
            this.btnClearBatch.Text = "Clear";
            this.btnClearBatch.UseVisualStyleBackColor = false;
            this.btnClearBatch.Click += new System.EventHandler(this.btnClearBatch_Click);
            // 
            // btnSaveBatch
            // 
            this.btnSaveBatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnSaveBatch.FlatAppearance.BorderSize = 0;
            this.btnSaveBatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveBatch.ForeColor = System.Drawing.Color.White;
            this.btnSaveBatch.Location = new System.Drawing.Point(18, 430);
            this.btnSaveBatch.Name = "btnSaveBatch";
            this.btnSaveBatch.Size = new System.Drawing.Size(142, 38);
            this.btnSaveBatch.TabIndex = 14;
            this.btnSaveBatch.Text = "Save Batch";
            this.btnSaveBatch.UseVisualStyleBackColor = false;
            this.btnSaveBatch.Click += new System.EventHandler(this.btnSaveBatch_Click);
            // 
            // numSellPrice
            // 
            this.numSellPrice.DecimalPlaces = 2;
            this.numSellPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSellPrice.Location = new System.Drawing.Point(168, 376);
            this.numSellPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numSellPrice.Name = "numSellPrice";
            this.numSellPrice.Size = new System.Drawing.Size(134, 24);
            this.numSellPrice.TabIndex = 13;
            // 
            // lblSellPrice
            // 
            this.lblSellPrice.AutoSize = true;
            this.lblSellPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSellPrice.Location = new System.Drawing.Point(168, 356);
            this.lblSellPrice.Name = "lblSellPrice";
            this.lblSellPrice.Size = new System.Drawing.Size(80, 15);
            this.lblSellPrice.TabIndex = 12;
            this.lblSellPrice.Text = "Selling Price:";
            // 
            // numPurchasePrice
            // 
            this.numPurchasePrice.DecimalPlaces = 2;
            this.numPurchasePrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPurchasePrice.Location = new System.Drawing.Point(18, 376);
            this.numPurchasePrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPurchasePrice.Name = "numPurchasePrice";
            this.numPurchasePrice.Size = new System.Drawing.Size(134, 24);
            this.numPurchasePrice.TabIndex = 11;
            // 
            // lblPurchasePrice
            // 
            this.lblPurchasePrice.AutoSize = true;
            this.lblPurchasePrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurchasePrice.Location = new System.Drawing.Point(18, 356);
            this.lblPurchasePrice.Name = "lblPurchasePrice";
            this.lblPurchasePrice.Size = new System.Drawing.Size(91, 15);
            this.lblPurchasePrice.TabIndex = 10;
            this.lblPurchasePrice.Text = "Purchase Price:";
            // 
            // numBatchQty
            // 
            this.numBatchQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numBatchQty.Location = new System.Drawing.Point(18, 316);
            this.numBatchQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numBatchQty.Name = "numBatchQty";
            this.numBatchQty.Size = new System.Drawing.Size(284, 24);
            this.numBatchQty.TabIndex = 9;
            // 
            // lblBatchQty
            // 
            this.lblBatchQty.AutoSize = true;
            this.lblBatchQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBatchQty.Location = new System.Drawing.Point(18, 296);
            this.lblBatchQty.Name = "lblBatchQty";
            this.lblBatchQty.Size = new System.Drawing.Size(113, 15);
            this.lblBatchQty.TabIndex = 8;
            this.lblBatchQty.Text = "Available Quantity:";
            // 
            // dtpExpiry
            // 
            this.dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiry.Location = new System.Drawing.Point(18, 256);
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.Size = new System.Drawing.Size(284, 24);
            this.dtpExpiry.TabIndex = 7;
            // 
            // lblExpiry
            // 
            this.lblExpiry.AutoSize = true;
            this.lblExpiry.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblExpiry.Location = new System.Drawing.Point(18, 236);
            this.lblExpiry.Name = "lblExpiry";
            this.lblExpiry.Size = new System.Drawing.Size(74, 15);
            this.lblExpiry.TabIndex = 6;
            this.lblExpiry.Text = "Expiry Date:";
            // 
            // txtBatchNumber
            // 
            this.txtBatchNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBatchNumber.Location = new System.Drawing.Point(18, 196);
            this.txtBatchNumber.Name = "txtBatchNumber";
            this.txtBatchNumber.Size = new System.Drawing.Size(284, 24);
            this.txtBatchNumber.TabIndex = 5;
            // 
            // lblBatchNumber
            // 
            this.lblBatchNumber.AutoSize = true;
            this.lblBatchNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBatchNumber.Location = new System.Drawing.Point(18, 176);
            this.lblBatchNumber.Name = "lblBatchNumber";
            this.lblBatchNumber.Size = new System.Drawing.Size(87, 15);
            this.lblBatchNumber.TabIndex = 4;
            this.lblBatchNumber.Text = "Batch Number:";
            // 
            // cboSupplier
            // 
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSupplier.FormattingEnabled = true;
            this.cboSupplier.Location = new System.Drawing.Point(18, 136);
            this.cboSupplier.Name = "cboSupplier";
            this.cboSupplier.Size = new System.Drawing.Size(284, 25);
            this.cboSupplier.TabIndex = 3;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupplier.Location = new System.Drawing.Point(18, 116);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(55, 15);
            this.lblSupplier.TabIndex = 2;
            this.lblSupplier.Text = "Supplier:";
            // 
            // cboMedicine
            // 
            this.cboMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedicine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboMedicine.FormattingEnabled = true;
            this.cboMedicine.Location = new System.Drawing.Point(18, 76);
            this.cboMedicine.Name = "cboMedicine";
            this.cboMedicine.Size = new System.Drawing.Size(284, 25);
            this.cboMedicine.TabIndex = 1;
            // 
            // lblMedicine
            // 
            this.lblMedicine.AutoSize = true;
            this.lblMedicine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMedicine.Location = new System.Drawing.Point(18, 56);
            this.lblMedicine.Name = "lblMedicine";
            this.lblMedicine.Size = new System.Drawing.Size(61, 15);
            this.lblMedicine.TabIndex = 0;
            this.lblMedicine.Text = "Medicine:";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnRefreshBatches);
            this.pnlFilter.Controls.Add(this.cboFilterStatus);
            this.pnlFilter.Controls.Add(this.lblFilterStatus);
            this.pnlFilter.Controls.Add(this.txtSearchBatch);
            this.pnlFilter.Controls.Add(this.lblSearchBatch);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(332, 12);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(686, 52);
            this.pnlFilter.TabIndex = 1;
            // 
            // btnRefreshBatches
            // 
            this.btnRefreshBatches.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnRefreshBatches.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshBatches.ForeColor = System.Drawing.Color.White;
            this.btnRefreshBatches.Location = new System.Drawing.Point(575, 11);
            this.btnRefreshBatches.Name = "btnRefreshBatches";
            this.btnRefreshBatches.Size = new System.Drawing.Size(95, 30);
            this.btnRefreshBatches.TabIndex = 4;
            this.btnRefreshBatches.Text = "Refresh";
            this.btnRefreshBatches.UseVisualStyleBackColor = false;
            this.btnRefreshBatches.Click += new System.EventHandler(this.btnRefreshBatches_Click);
            // 
            // cboFilterStatus
            // 
            this.cboFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterStatus.FormattingEnabled = true;
            this.cboFilterStatus.Items.AddRange(new object[] {
            "All",
            "Available",
            "NearExpiry",
            "Expired",
            "LowStock"});
            this.cboFilterStatus.Location = new System.Drawing.Point(385, 14);
            this.cboFilterStatus.Name = "cboFilterStatus";
            this.cboFilterStatus.Size = new System.Drawing.Size(172, 23);
            this.cboFilterStatus.TabIndex = 3;
            this.cboFilterStatus.SelectedIndexChanged += new System.EventHandler(this.cboFilterStatus_SelectedIndexChanged);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Location = new System.Drawing.Point(335, 17);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(44, 15);
            this.lblFilterStatus.TabIndex = 2;
            this.lblFilterStatus.Text = "Status:";
            // 
            // txtSearchBatch
            // 
            this.txtSearchBatch.Location = new System.Drawing.Point(72, 14);
            this.txtSearchBatch.Name = "txtSearchBatch";
            this.txtSearchBatch.Size = new System.Drawing.Size(242, 23);
            this.txtSearchBatch.TabIndex = 1;
            this.txtSearchBatch.TextChanged += new System.EventHandler(this.txtSearchBatch_TextChanged);
            // 
            // lblSearchBatch
            // 
            this.lblSearchBatch.AutoSize = true;
            this.lblSearchBatch.Location = new System.Drawing.Point(16, 17);
            this.lblSearchBatch.Name = "lblSearchBatch";
            this.lblSearchBatch.Size = new System.Drawing.Size(47, 15);
            this.lblSearchBatch.TabIndex = 0;
            this.lblSearchBatch.Text = "Search:";
            // 
            // dgvBatches
            // 
            this.dgvBatches.BackgroundColor = System.Drawing.Color.White;
            this.dgvBatches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBatches.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBatches.Location = new System.Drawing.Point(332, 64);
            this.dgvBatches.Name = "dgvBatches";
            this.dgvBatches.Size = new System.Drawing.Size(686, 554);
            this.dgvBatches.TabIndex = 2;
            this.dgvBatches.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBatches_CellClick);
            this.dgvBatches.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvBatches_CellFormatting);
            // 
            // BatchesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.dgvBatches);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.grpBatchForm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "BatchesForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Batch-Wise Stock Management";
            this.Load += new System.EventHandler(this.BatchesForm_Load);
            this.grpBatchForm.ResumeLayout(false);
            this.grpBatchForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSellPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurchasePrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchQty)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBatches)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpBatchForm;
        private System.Windows.Forms.Label lblMedicine;
        private System.Windows.Forms.ComboBox cboMedicine;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.Label lblBatchNumber;
        private System.Windows.Forms.TextBox txtBatchNumber;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Label lblBatchQty;
        private System.Windows.Forms.NumericUpDown numBatchQty;
        private System.Windows.Forms.Label lblPurchasePrice;
        private System.Windows.Forms.NumericUpDown numPurchasePrice;
        private System.Windows.Forms.Label lblSellPrice;
        private System.Windows.Forms.NumericUpDown numSellPrice;
        private System.Windows.Forms.Button btnSaveBatch;
        private System.Windows.Forms.Button btnClearBatch;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblSearchBatch;
        private System.Windows.Forms.TextBox txtSearchBatch;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cboFilterStatus;
        private System.Windows.Forms.Button btnRefreshBatches;
        private System.Windows.Forms.DataGridView dgvBatches;
    }
}
