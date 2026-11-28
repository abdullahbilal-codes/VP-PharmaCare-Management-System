namespace PharmacyManagementSystem.Forms
{
    partial class SalesBillingForm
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
            this.tabSales = new System.Windows.Forms.TabControl();
            this.tabPos = new System.Windows.Forms.TabPage();
            this.dgvSaleCart = new System.Windows.Forms.DataGridView();
            this.pnlBillSummary = new System.Windows.Forms.Panel();
            this.btnClearSale = new System.Windows.Forms.Button();
            this.btnCompleteSale = new System.Windows.Forms.Button();
            this.btnRemoveSaleItem = new System.Windows.Forms.Button();
            this.lblNetTotalVal = new System.Windows.Forms.Label();
            this.lblDiscountVal = new System.Windows.Forms.Label();
            this.lblSubtotalVal = new System.Windows.Forms.Label();
            this.numDiscountPct = new System.Windows.Forms.NumericUpDown();
            this.lblDiscountPct = new System.Windows.Forms.Label();
            this.grpAddSaleItem = new System.Windows.Forms.GroupBox();
            this.lblFefoNote = new System.Windows.Forms.Label();
            this.btnAddSaleItem = new System.Windows.Forms.Button();
            this.numSaleQty = new System.Windows.Forms.NumericUpDown();
            this.lblSaleQty = new System.Windows.Forms.Label();
            this.lblMedStockInfo = new System.Windows.Forms.Label();
            this.cboSaleMedicine = new System.Windows.Forms.ComboBox();
            this.lblSaleMedicine = new System.Windows.Forms.Label();
            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.cboPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.txtCustPhone = new System.Windows.Forms.TextBox();
            this.lblCustPhone = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.txtReceiptNo = new System.Windows.Forms.TextBox();
            this.lblReceiptNo = new System.Windows.Forms.Label();
            this.tabInvoices = new System.Windows.Forms.TabPage();
            this.dgvPastInvoices = new System.Windows.Forms.DataGridView();
            this.pnlInvoiceActions = new System.Windows.Forms.Panel();
            this.btnRefreshInvoices = new System.Windows.Forms.Button();
            this.btnReprintReceipt = new System.Windows.Forms.Button();
            this.tabSales.SuspendLayout();
            this.tabPos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleCart)).BeginInit();
            this.pnlBillSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountPct)).BeginInit();
            this.grpAddSaleItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSaleQty)).BeginInit();
            this.grpCustomer.SuspendLayout();
            this.tabInvoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPastInvoices)).BeginInit();
            this.pnlInvoiceActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSales
            // 
            this.tabSales.Controls.Add(this.tabPos);
            this.tabSales.Controls.Add(this.tabInvoices);
            this.tabSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSales.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabSales.Location = new System.Drawing.Point(0, 0);
            this.tabSales.Name = "tabSales";
            this.tabSales.SelectedIndex = 0;
            this.tabSales.Size = new System.Drawing.Size(1030, 630);
            this.tabSales.TabIndex = 0;
            // 
            // tabPos
            // 
            this.tabPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPos.Controls.Add(this.dgvSaleCart);
            this.tabPos.Controls.Add(this.pnlBillSummary);
            this.tabPos.Controls.Add(this.grpAddSaleItem);
            this.tabPos.Controls.Add(this.grpCustomer);
            this.tabPos.Location = new System.Drawing.Point(4, 26);
            this.tabPos.Name = "tabPos";
            this.tabPos.Padding = new System.Windows.Forms.Padding(12);
            this.tabPos.Size = new System.Drawing.Size(1022, 600);
            this.tabPos.TabIndex = 0;
            this.tabPos.Text = "New Customer Sale (FEFO Billing)";
            // 
            // dgvSaleCart
            // 
            this.dgvSaleCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvSaleCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSaleCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSaleCart.Location = new System.Drawing.Point(12, 186);
            this.dgvSaleCart.Name = "dgvSaleCart";
            this.dgvSaleCart.Size = new System.Drawing.Size(998, 292);
            this.dgvSaleCart.TabIndex = 2;
            // 
            // pnlBillSummary
            // 
            this.pnlBillSummary.BackColor = System.Drawing.Color.White;
            this.pnlBillSummary.Controls.Add(this.btnClearSale);
            this.pnlBillSummary.Controls.Add(this.btnCompleteSale);
            this.pnlBillSummary.Controls.Add(this.btnRemoveSaleItem);
            this.pnlBillSummary.Controls.Add(this.lblNetTotalVal);
            this.pnlBillSummary.Controls.Add(this.lblDiscountVal);
            this.pnlBillSummary.Controls.Add(this.lblSubtotalVal);
            this.pnlBillSummary.Controls.Add(this.numDiscountPct);
            this.pnlBillSummary.Controls.Add(this.lblDiscountPct);
            this.pnlBillSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBillSummary.Location = new System.Drawing.Point(12, 478);
            this.pnlBillSummary.Name = "pnlBillSummary";
            this.pnlBillSummary.Size = new System.Drawing.Size(998, 110);
            this.pnlBillSummary.TabIndex = 3;
            // 
            // btnClearSale
            // 
            this.btnClearSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearSale.FlatAppearance.BorderSize = 0;
            this.btnClearSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSale.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearSale.Location = new System.Drawing.Point(16, 56);
            this.btnClearSale.Name = "btnClearSale";
            this.btnClearSale.Size = new System.Drawing.Size(165, 36);
            this.btnClearSale.TabIndex = 7;
            this.btnClearSale.Text = "Clear Bill";
            this.btnClearSale.UseVisualStyleBackColor = false;
            this.btnClearSale.Click += new System.EventHandler(this.btnClearSale_Click);
            // 
            // btnCompleteSale
            // 
            this.btnCompleteSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompleteSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnCompleteSale.FlatAppearance.BorderSize = 0;
            this.btnCompleteSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteSale.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCompleteSale.ForeColor = System.Drawing.Color.White;
            this.btnCompleteSale.Location = new System.Drawing.Point(748, 32);
            this.btnCompleteSale.Name = "btnCompleteSale";
            this.btnCompleteSale.Size = new System.Drawing.Size(234, 46);
            this.btnCompleteSale.TabIndex = 6;
            this.btnCompleteSale.Text = "Complete Sale & Print Receipt";
            this.btnCompleteSale.UseVisualStyleBackColor = false;
            this.btnCompleteSale.Click += new System.EventHandler(this.btnCompleteSale_Click);
            // 
            // btnRemoveSaleItem
            // 
            this.btnRemoveSaleItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnRemoveSaleItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveSaleItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSaleItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveSaleItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveSaleItem.Location = new System.Drawing.Point(16, 12);
            this.btnRemoveSaleItem.Name = "btnRemoveSaleItem";
            this.btnRemoveSaleItem.Size = new System.Drawing.Size(165, 36);
            this.btnRemoveSaleItem.TabIndex = 5;
            this.btnRemoveSaleItem.Text = "Remove Selected Item";
            this.btnRemoveSaleItem.UseVisualStyleBackColor = false;
            this.btnRemoveSaleItem.Click += new System.EventHandler(this.btnRemoveSaleItem_Click);
            // 
            // lblNetTotalVal
            // 
            this.lblNetTotalVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNetTotalVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblNetTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNetTotalVal.Location = new System.Drawing.Point(455, 64);
            this.lblNetTotalVal.Name = "lblNetTotalVal";
            this.lblNetTotalVal.Size = new System.Drawing.Size(275, 32);
            this.lblNetTotalVal.TabIndex = 4;
            this.lblNetTotalVal.Text = "Net Total: Rs. 0.00";
            this.lblNetTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountVal
            // 
            this.lblDiscountVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiscountVal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountVal.ForeColor = System.Drawing.Color.DimGray;
            this.lblDiscountVal.Location = new System.Drawing.Point(470, 38);
            this.lblDiscountVal.Name = "lblDiscountVal";
            this.lblDiscountVal.Size = new System.Drawing.Size(260, 22);
            this.lblDiscountVal.TabIndex = 3;
            this.lblDiscountVal.Text = "Discount: Rs. 0.00";
            this.lblDiscountVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalVal
            // 
            this.lblSubtotalVal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotalVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalVal.Location = new System.Drawing.Point(470, 14);
            this.lblSubtotalVal.Name = "lblSubtotalVal";
            this.lblSubtotalVal.Size = new System.Drawing.Size(260, 22);
            this.lblSubtotalVal.TabIndex = 2;
            this.lblSubtotalVal.Text = "Subtotal: Rs. 0.00";
            this.lblSubtotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numDiscountPct
            // 
            this.numDiscountPct.DecimalPlaces = 2;
            this.numDiscountPct.Location = new System.Drawing.Point(210, 44);
            this.numDiscountPct.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            this.numDiscountPct.Name = "numDiscountPct";
            this.numDiscountPct.Size = new System.Drawing.Size(110, 24);
            this.numDiscountPct.TabIndex = 1;
            this.numDiscountPct.ValueChanged += new System.EventHandler(this.numDiscountPct_ValueChanged);
            // 
            // lblDiscountPct
            // 
            this.lblDiscountPct.AutoSize = true;
            this.lblDiscountPct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDiscountPct.Location = new System.Drawing.Point(210, 22);
            this.lblDiscountPct.Name = "lblDiscountPct";
            this.lblDiscountPct.Size = new System.Drawing.Size(87, 17);
            this.lblDiscountPct.TabIndex = 0;
            this.lblDiscountPct.Text = "Discount (%):";
            // 
            // grpAddSaleItem
            // 
            this.grpAddSaleItem.BackColor = System.Drawing.Color.White;
            this.grpAddSaleItem.Controls.Add(this.lblFefoNote);
            this.grpAddSaleItem.Controls.Add(this.btnAddSaleItem);
            this.grpAddSaleItem.Controls.Add(this.numSaleQty);
            this.grpAddSaleItem.Controls.Add(this.lblSaleQty);
            this.grpAddSaleItem.Controls.Add(this.lblMedStockInfo);
            this.grpAddSaleItem.Controls.Add(this.cboSaleMedicine);
            this.grpAddSaleItem.Controls.Add(this.lblSaleMedicine);
            this.grpAddSaleItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAddSaleItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAddSaleItem.Location = new System.Drawing.Point(12, 92);
            this.grpAddSaleItem.Name = "grpAddSaleItem";
            this.grpAddSaleItem.Size = new System.Drawing.Size(998, 94);
            this.grpAddSaleItem.TabIndex = 1;
            this.grpAddSaleItem.TabStop = false;
            this.grpAddSaleItem.Text = "Select Medicine (FEFO Automatically Prioritizes Earliest Non-Expired Batch)";
            // 
            // lblFefoNote
            // 
            this.lblFefoNote.AutoSize = true;
            this.lblFefoNote.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblFefoNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblFefoNote.Location = new System.Drawing.Point(16, 68);
            this.lblFefoNote.Name = "lblFefoNote";
            this.lblFefoNote.Size = new System.Drawing.Size(442, 15);
            this.lblFefoNote.TabIndex = 6;
            this.lblFefoNote.Text = "Expired batches are automatically excluded. Multi-batch split is handled automatically.";
            // 
            // btnAddSaleItem
            // 
            this.btnAddSaleItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnAddSaleItem.FlatAppearance.BorderSize = 0;
            this.btnAddSaleItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSaleItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddSaleItem.ForeColor = System.Drawing.Color.White;
            this.btnAddSaleItem.Location = new System.Drawing.Point(820, 32);
            this.btnAddSaleItem.Name = "btnAddSaleItem";
            this.btnAddSaleItem.Size = new System.Drawing.Size(162, 36);
            this.btnAddSaleItem.TabIndex = 5;
            this.btnAddSaleItem.Text = "+ Add to Bill";
            this.btnAddSaleItem.UseVisualStyleBackColor = false;
            this.btnAddSaleItem.Click += new System.EventHandler(this.btnAddSaleItem_Click);
            // 
            // numSaleQty
            // 
            this.numSaleQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numSaleQty.Location = new System.Drawing.Point(690, 38);
            this.numSaleQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numSaleQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSaleQty.Name = "numSaleQty";
            this.numSaleQty.Size = new System.Drawing.Size(110, 25);
            this.numSaleQty.TabIndex = 4;
            this.numSaleQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSaleQty
            // 
            this.lblSaleQty.AutoSize = true;
            this.lblSaleQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaleQty.Location = new System.Drawing.Point(690, 19);
            this.lblSaleQty.Name = "lblSaleQty";
            this.lblSaleQty.Size = new System.Drawing.Size(56, 15);
            this.lblSaleQty.TabIndex = 3;
            this.lblSaleQty.Text = "Quantity:";
            // 
            // lblMedStockInfo
            // 
            this.lblMedStockInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMedStockInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblMedStockInfo.Location = new System.Drawing.Point(345, 38);
            this.lblMedStockInfo.Name = "lblMedStockInfo";
            this.lblMedStockInfo.Size = new System.Drawing.Size(330, 25);
            this.lblMedStockInfo.TabIndex = 2;
            this.lblMedStockInfo.Text = "Available: 0  |  Price: Rs. 0.00";
            this.lblMedStockInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboSaleMedicine
            // 
            this.cboSaleMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSaleMedicine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSaleMedicine.FormattingEnabled = true;
            this.cboSaleMedicine.Location = new System.Drawing.Point(16, 39);
            this.cboSaleMedicine.Name = "cboSaleMedicine";
            this.cboSaleMedicine.Size = new System.Drawing.Size(315, 25);
            this.cboSaleMedicine.TabIndex = 1;
            this.cboSaleMedicine.SelectedIndexChanged += new System.EventHandler(this.cboSaleMedicine_SelectedIndexChanged);
            // 
            // lblSaleMedicine
            // 
            this.lblSaleMedicine.AutoSize = true;
            this.lblSaleMedicine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaleMedicine.Location = new System.Drawing.Point(16, 19);
            this.lblSaleMedicine.Name = "lblSaleMedicine";
            this.lblSaleMedicine.Size = new System.Drawing.Size(61, 15);
            this.lblSaleMedicine.TabIndex = 0;
            this.lblSaleMedicine.Text = "Medicine:";
            // 
            // grpCustomer
            // 
            this.grpCustomer.BackColor = System.Drawing.Color.White;
            this.grpCustomer.Controls.Add(this.cboPaymentMethod);
            this.grpCustomer.Controls.Add(this.lblPaymentMethod);
            this.grpCustomer.Controls.Add(this.txtCustPhone);
            this.grpCustomer.Controls.Add(this.lblCustPhone);
            this.grpCustomer.Controls.Add(this.txtCustName);
            this.grpCustomer.Controls.Add(this.lblCustName);
            this.grpCustomer.Controls.Add(this.txtReceiptNo);
            this.grpCustomer.Controls.Add(this.lblReceiptNo);
            this.grpCustomer.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCustomer.Location = new System.Drawing.Point(12, 12);
            this.grpCustomer.Name = "grpCustomer";
            this.grpCustomer.Size = new System.Drawing.Size(998, 80);
            this.grpCustomer.TabIndex = 0;
            this.grpCustomer.TabStop = false;
            this.grpCustomer.Text = "Customer & Invoice Details";
            // 
            // cboPaymentMethod
            // 
            this.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboPaymentMethod.FormattingEnabled = true;
            this.cboPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Bank Transfer"});
            this.cboPaymentMethod.Location = new System.Drawing.Point(775, 40);
            this.cboPaymentMethod.Name = "cboPaymentMethod";
            this.cboPaymentMethod.Size = new System.Drawing.Size(205, 25);
            this.cboPaymentMethod.TabIndex = 7;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPaymentMethod.Location = new System.Drawing.Point(775, 21);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(104, 15);
            this.lblPaymentMethod.TabIndex = 6;
            this.lblPaymentMethod.Text = "Payment Method:";
            // 
            // txtCustPhone
            // 
            this.txtCustPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustPhone.Location = new System.Drawing.Point(545, 40);
            this.txtCustPhone.Name = "txtCustPhone";
            this.txtCustPhone.Size = new System.Drawing.Size(210, 24);
            this.txtCustPhone.TabIndex = 5;
            // 
            // lblCustPhone
            // 
            this.lblCustPhone.AutoSize = true;
            this.lblCustPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustPhone.Location = new System.Drawing.Point(545, 21);
            this.lblCustPhone.Name = "lblCustPhone";
            this.lblCustPhone.Size = new System.Drawing.Size(98, 15);
            this.lblCustPhone.TabIndex = 4;
            this.lblCustPhone.Text = "Phone (Optional):";
            // 
            // txtCustName
            // 
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustName.Location = new System.Drawing.Point(255, 40);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(270, 24);
            this.txtCustName.TabIndex = 3;
            this.txtCustName.Text = "Walk-in Customer";
            // 
            // lblCustName
            // 
            this.lblCustName.AutoSize = true;
            this.lblCustName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCustName.Location = new System.Drawing.Point(255, 21);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(96, 15);
            this.lblCustName.TabIndex = 2;
            this.lblCustName.Text = "Customer Name:";
            // 
            // txtReceiptNo
            // 
            this.txtReceiptNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtReceiptNo.Location = new System.Drawing.Point(16, 40);
            this.txtReceiptNo.Name = "txtReceiptNo";
            this.txtReceiptNo.ReadOnly = true;
            this.txtReceiptNo.Size = new System.Drawing.Size(220, 24);
            this.txtReceiptNo.TabIndex = 1;
            // 
            // lblReceiptNo
            // 
            this.lblReceiptNo.AutoSize = true;
            this.lblReceiptNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReceiptNo.Location = new System.Drawing.Point(16, 21);
            this.lblReceiptNo.Name = "lblReceiptNo";
            this.lblReceiptNo.Size = new System.Drawing.Size(102, 15);
            this.lblReceiptNo.TabIndex = 0;
            this.lblReceiptNo.Text = "Receipt / Invoice #:";
            // 
            // tabInvoices
            // 
            this.tabInvoices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabInvoices.Controls.Add(this.dgvPastInvoices);
            this.tabInvoices.Controls.Add(this.pnlInvoiceActions);
            this.tabInvoices.Location = new System.Drawing.Point(4, 26);
            this.tabInvoices.Name = "tabInvoices";
            this.tabInvoices.Padding = new System.Windows.Forms.Padding(12);
            this.tabInvoices.Size = new System.Drawing.Size(1022, 600);
            this.tabInvoices.TabIndex = 1;
            this.tabInvoices.Text = "Sales Invoices & Reprint Receipt";
            // 
            // dgvPastInvoices
            // 
            this.dgvPastInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvPastInvoices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPastInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPastInvoices.Location = new System.Drawing.Point(12, 64);
            this.dgvPastInvoices.Name = "dgvPastInvoices";
            this.dgvPastInvoices.Size = new System.Drawing.Size(998, 524);
            this.dgvPastInvoices.TabIndex = 1;
            // 
            // pnlInvoiceActions
            // 
            this.pnlInvoiceActions.BackColor = System.Drawing.Color.White;
            this.pnlInvoiceActions.Controls.Add(this.btnRefreshInvoices);
            this.pnlInvoiceActions.Controls.Add(this.btnReprintReceipt);
            this.pnlInvoiceActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInvoiceActions.Location = new System.Drawing.Point(12, 12);
            this.pnlInvoiceActions.Name = "pnlInvoiceActions";
            this.pnlInvoiceActions.Size = new System.Drawing.Size(998, 52);
            this.pnlInvoiceActions.TabIndex = 0;
            // 
            // btnRefreshInvoices
            // 
            this.btnRefreshInvoices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnRefreshInvoices.FlatAppearance.BorderSize = 0;
            this.btnRefreshInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshInvoices.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefreshInvoices.Location = new System.Drawing.Point(216, 9);
            this.btnRefreshInvoices.Name = "btnRefreshInvoices";
            this.btnRefreshInvoices.Size = new System.Drawing.Size(120, 34);
            this.btnRefreshInvoices.TabIndex = 1;
            this.btnRefreshInvoices.Text = "Refresh";
            this.btnRefreshInvoices.UseVisualStyleBackColor = false;
            this.btnRefreshInvoices.Click += new System.EventHandler(this.btnRefreshInvoices_Click);
            // 
            // btnReprintReceipt
            // 
            this.btnReprintReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnReprintReceipt.FlatAppearance.BorderSize = 0;
            this.btnReprintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReprintReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReprintReceipt.ForeColor = System.Drawing.Color.White;
            this.btnReprintReceipt.Location = new System.Drawing.Point(14, 9);
            this.btnReprintReceipt.Name = "btnReprintReceipt";
            this.btnReprintReceipt.Size = new System.Drawing.Size(190, 34);
            this.btnReprintReceipt.TabIndex = 0;
            this.btnReprintReceipt.Text = "Print Selected Receipt";
            this.btnReprintReceipt.UseVisualStyleBackColor = false;
            this.btnReprintReceipt.Click += new System.EventHandler(this.btnReprintReceipt_Click);
            // 
            // SalesBillingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.tabSales);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SalesBillingForm";
            this.Text = "Sales & Billing (POS)";
            this.Load += new System.EventHandler(this.SalesBillingForm_Load);
            this.tabSales.ResumeLayout(false);
            this.tabPos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleCart)).EndInit();
            this.pnlBillSummary.ResumeLayout(false);
            this.pnlBillSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountPct)).EndInit();
            this.grpAddSaleItem.ResumeLayout(false);
            this.grpAddSaleItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSaleQty)).EndInit();
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.tabInvoices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPastInvoices)).EndInit();
            this.pnlInvoiceActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabSales;
        private System.Windows.Forms.TabPage tabPos;
        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.Label lblReceiptNo;
        private System.Windows.Forms.TextBox txtReceiptNo;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label lblCustPhone;
        private System.Windows.Forms.TextBox txtCustPhone;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cboPaymentMethod;
        private System.Windows.Forms.GroupBox grpAddSaleItem;
        private System.Windows.Forms.Label lblSaleMedicine;
        private System.Windows.Forms.ComboBox cboSaleMedicine;
        private System.Windows.Forms.Label lblMedStockInfo;
        private System.Windows.Forms.Label lblSaleQty;
        private System.Windows.Forms.NumericUpDown numSaleQty;
        private System.Windows.Forms.Button btnAddSaleItem;
        private System.Windows.Forms.Label lblFefoNote;
        private System.Windows.Forms.DataGridView dgvSaleCart;
        private System.Windows.Forms.Panel pnlBillSummary;
        private System.Windows.Forms.Label lblDiscountPct;
        private System.Windows.Forms.NumericUpDown numDiscountPct;
        private System.Windows.Forms.Label lblSubtotalVal;
        private System.Windows.Forms.Label lblDiscountVal;
        private System.Windows.Forms.Label lblNetTotalVal;
        private System.Windows.Forms.Button btnRemoveSaleItem;
        private System.Windows.Forms.Button btnCompleteSale;
        private System.Windows.Forms.Button btnClearSale;
        private System.Windows.Forms.TabPage tabInvoices;
        private System.Windows.Forms.Panel pnlInvoiceActions;
        private System.Windows.Forms.Button btnReprintReceipt;
        private System.Windows.Forms.Button btnRefreshInvoices;
        private System.Windows.Forms.DataGridView dgvPastInvoices;
    }
}
