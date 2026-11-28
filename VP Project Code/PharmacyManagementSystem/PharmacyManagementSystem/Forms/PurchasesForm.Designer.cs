namespace PharmacyManagementSystem.Forms
{
    partial class PurchasesForm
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
            this.tabPurchases = new System.Windows.Forms.TabControl();
            this.tabNewPurchase = new System.Windows.Forms.TabPage();
            this.pnlPurchaseFooter = new System.Windows.Forms.Panel();
            this.btnSavePurchase = new System.Windows.Forms.Button();
            this.btnRemovePurchaseItem = new System.Windows.Forms.Button();
            this.lblPurchaseTotal = new System.Windows.Forms.Label();
            this.dgvPurchaseCart = new System.Windows.Forms.DataGridView();
            this.grpAddPurchaseItem = new System.Windows.Forms.GroupBox();
            this.btnAddToPurchaseCart = new System.Windows.Forms.Button();
            this.numPurSellPrice = new System.Windows.Forms.NumericUpDown();
            this.lblPurSellPrice = new System.Windows.Forms.Label();
            this.numPurCost = new System.Windows.Forms.NumericUpDown();
            this.lblPurCost = new System.Windows.Forms.Label();
            this.numPurQty = new System.Windows.Forms.NumericUpDown();
            this.lblPurQty = new System.Windows.Forms.Label();
            this.dtpPurExpiry = new System.Windows.Forms.DateTimePicker();
            this.lblPurExpiry = new System.Windows.Forms.Label();
            this.txtPurBatch = new System.Windows.Forms.TextBox();
            this.lblPurBatch = new System.Windows.Forms.Label();
            this.cboPurMedicine = new System.Windows.Forms.ComboBox();
            this.lblPurMedicine = new System.Windows.Forms.Label();
            this.grpPurchaseHeader = new System.Windows.Forms.GroupBox();
            this.txtPurNotes = new System.Windows.Forms.TextBox();
            this.lblPurNotes = new System.Windows.Forms.Label();
            this.dtpPurDate = new System.Windows.Forms.DateTimePicker();
            this.lblPurDate = new System.Windows.Forms.Label();
            this.txtPurInvoice = new System.Windows.Forms.TextBox();
            this.lblPurInvoice = new System.Windows.Forms.Label();
            this.cboPurSupplier = new System.Windows.Forms.ComboBox();
            this.lblPurSupplier = new System.Windows.Forms.Label();
            this.tabPurchaseHistory = new System.Windows.Forms.TabPage();
            this.dgvPurchaseItemsHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryItems = new System.Windows.Forms.Label();
            this.dgvPurchaseHistory = new System.Windows.Forms.DataGridView();
            this.tabPurchases.SuspendLayout();
            this.tabNewPurchase.SuspendLayout();
            this.pnlPurchaseFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseCart)).BeginInit();
            this.grpAddPurchaseItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPurSellPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurQty)).BeginInit();
            this.grpPurchaseHeader.SuspendLayout();
            this.tabPurchaseHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseItemsHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabPurchases
            // 
            this.tabPurchases.Controls.Add(this.tabNewPurchase);
            this.tabPurchases.Controls.Add(this.tabPurchaseHistory);
            this.tabPurchases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPurchases.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabPurchases.Location = new System.Drawing.Point(0, 0);
            this.tabPurchases.Name = "tabPurchases";
            this.tabPurchases.SelectedIndex = 0;
            this.tabPurchases.Size = new System.Drawing.Size(1030, 630);
            this.tabPurchases.TabIndex = 0;
            // 
            // tabNewPurchase
            // 
            this.tabNewPurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabNewPurchase.Controls.Add(this.dgvPurchaseCart);
            this.tabNewPurchase.Controls.Add(this.pnlPurchaseFooter);
            this.tabNewPurchase.Controls.Add(this.grpAddPurchaseItem);
            this.tabNewPurchase.Controls.Add(this.grpPurchaseHeader);
            this.tabNewPurchase.Location = new System.Drawing.Point(4, 26);
            this.tabNewPurchase.Name = "tabNewPurchase";
            this.tabNewPurchase.Padding = new System.Windows.Forms.Padding(12);
            this.tabNewPurchase.Size = new System.Drawing.Size(1022, 600);
            this.tabNewPurchase.TabIndex = 0;
            this.tabNewPurchase.Text = "Record Supplier Purchase";
            // 
            // pnlPurchaseFooter
            // 
            this.pnlPurchaseFooter.BackColor = System.Drawing.Color.White;
            this.pnlPurchaseFooter.Controls.Add(this.btnSavePurchase);
            this.pnlPurchaseFooter.Controls.Add(this.btnRemovePurchaseItem);
            this.pnlPurchaseFooter.Controls.Add(this.lblPurchaseTotal);
            this.pnlPurchaseFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPurchaseFooter.Location = new System.Drawing.Point(12, 528);
            this.pnlPurchaseFooter.Name = "pnlPurchaseFooter";
            this.pnlPurchaseFooter.Size = new System.Drawing.Size(998, 60);
            this.pnlPurchaseFooter.TabIndex = 3;
            // 
            // btnSavePurchase
            // 
            this.btnSavePurchase.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSavePurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnSavePurchase.FlatAppearance.BorderSize = 0;
            this.btnSavePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePurchase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSavePurchase.ForeColor = System.Drawing.Color.White;
            this.btnSavePurchase.Location = new System.Drawing.Point(732, 11);
            this.btnSavePurchase.Name = "btnSavePurchase";
            this.btnSavePurchase.Size = new System.Drawing.Size(250, 38);
            this.btnSavePurchase.TabIndex = 2;
            this.btnSavePurchase.Text = "Complete Purchase & Add Stock";
            this.btnSavePurchase.UseVisualStyleBackColor = false;
            this.btnSavePurchase.Click += new System.EventHandler(this.btnSavePurchase_Click);
            // 
            // btnRemovePurchaseItem
            // 
            this.btnRemovePurchaseItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnRemovePurchaseItem.FlatAppearance.BorderSize = 0;
            this.btnRemovePurchaseItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemovePurchaseItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemovePurchaseItem.ForeColor = System.Drawing.Color.White;
            this.btnRemovePurchaseItem.Location = new System.Drawing.Point(16, 12);
            this.btnRemovePurchaseItem.Name = "btnRemovePurchaseItem";
            this.btnRemovePurchaseItem.Size = new System.Drawing.Size(170, 36);
            this.btnRemovePurchaseItem.TabIndex = 1;
            this.btnRemovePurchaseItem.Text = "Remove Selected Item";
            this.btnRemovePurchaseItem.UseVisualStyleBackColor = false;
            this.btnRemovePurchaseItem.Click += new System.EventHandler(this.btnRemovePurchaseItem_Click);
            // 
            // lblPurchaseTotal
            // 
            this.lblPurchaseTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPurchaseTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.lblPurchaseTotal.Location = new System.Drawing.Point(440, 14);
            this.lblPurchaseTotal.Name = "lblPurchaseTotal";
            this.lblPurchaseTotal.Size = new System.Drawing.Size(275, 32);
            this.lblPurchaseTotal.TabIndex = 0;
            this.lblPurchaseTotal.Text = "Total: Rs. 0.00";
            this.lblPurchaseTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvPurchaseCart
            // 
            this.dgvPurchaseCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchaseCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPurchaseCart.Location = new System.Drawing.Point(12, 182);
            this.dgvPurchaseCart.Name = "dgvPurchaseCart";
            this.dgvPurchaseCart.Size = new System.Drawing.Size(998, 346);
            this.dgvPurchaseCart.TabIndex = 2;
            // 
            // grpAddPurchaseItem
            // 
            this.grpAddPurchaseItem.BackColor = System.Drawing.Color.White;
            this.grpAddPurchaseItem.Controls.Add(this.btnAddToPurchaseCart);
            this.grpAddPurchaseItem.Controls.Add(this.numPurSellPrice);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurSellPrice);
            this.grpAddPurchaseItem.Controls.Add(this.numPurCost);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurCost);
            this.grpAddPurchaseItem.Controls.Add(this.numPurQty);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurQty);
            this.grpAddPurchaseItem.Controls.Add(this.dtpPurExpiry);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurExpiry);
            this.grpAddPurchaseItem.Controls.Add(this.txtPurBatch);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurBatch);
            this.grpAddPurchaseItem.Controls.Add(this.cboPurMedicine);
            this.grpAddPurchaseItem.Controls.Add(this.lblPurMedicine);
            this.grpAddPurchaseItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAddPurchaseItem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAddPurchaseItem.Location = new System.Drawing.Point(12, 94);
            this.grpAddPurchaseItem.Name = "grpAddPurchaseItem";
            this.grpAddPurchaseItem.Size = new System.Drawing.Size(998, 88);
            this.grpAddPurchaseItem.TabIndex = 1;
            this.grpAddPurchaseItem.TabStop = false;
            this.grpAddPurchaseItem.Text = "Add Received Medicine Batch";
            // 
            // btnAddToPurchaseCart
            // 
            this.btnAddToPurchaseCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnAddToPurchaseCart.FlatAppearance.BorderSize = 0;
            this.btnAddToPurchaseCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToPurchaseCart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddToPurchaseCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToPurchaseCart.Location = new System.Drawing.Point(860, 38);
            this.btnAddToPurchaseCart.Name = "btnAddToPurchaseCart";
            this.btnAddToPurchaseCart.Size = new System.Drawing.Size(124, 34);
            this.btnAddToPurchaseCart.TabIndex = 12;
            this.btnAddToPurchaseCart.Text = "+ Add Batch";
            this.btnAddToPurchaseCart.UseVisualStyleBackColor = false;
            this.btnAddToPurchaseCart.Click += new System.EventHandler(this.btnAddToPurchaseCart_Click);
            // 
            // numPurSellPrice
            // 
            this.numPurSellPrice.DecimalPlaces = 2;
            this.numPurSellPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPurSellPrice.Location = new System.Drawing.Point(748, 42);
            this.numPurSellPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPurSellPrice.Name = "numPurSellPrice";
            this.numPurSellPrice.Size = new System.Drawing.Size(96, 24);
            this.numPurSellPrice.TabIndex = 11;
            // 
            // lblPurSellPrice
            // 
            this.lblPurSellPrice.AutoSize = true;
            this.lblPurSellPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurSellPrice.Location = new System.Drawing.Point(748, 23);
            this.lblPurSellPrice.Name = "lblPurSellPrice";
            this.lblPurSellPrice.Size = new System.Drawing.Size(76, 15);
            this.lblPurSellPrice.TabIndex = 10;
            this.lblPurSellPrice.Text = "Sell Price:";
            // 
            // numPurCost
            // 
            this.numPurCost.DecimalPlaces = 2;
            this.numPurCost.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPurCost.Location = new System.Drawing.Point(640, 42);
            this.numPurCost.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPurCost.Name = "numPurCost";
            this.numPurCost.Size = new System.Drawing.Size(96, 24);
            this.numPurCost.TabIndex = 9;
            // 
            // lblPurCost
            // 
            this.lblPurCost.AutoSize = true;
            this.lblPurCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurCost.Location = new System.Drawing.Point(640, 23);
            this.lblPurCost.Name = "lblPurCost";
            this.lblPurCost.Size = new System.Drawing.Size(61, 15);
            this.lblPurCost.TabIndex = 8;
            this.lblPurCost.Text = "Unit Cost:";
            // 
            // numPurQty
            // 
            this.numPurQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPurQty.Location = new System.Drawing.Point(548, 42);
            this.numPurQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numPurQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPurQty.Name = "numPurQty";
            this.numPurQty.Size = new System.Drawing.Size(80, 24);
            this.numPurQty.TabIndex = 7;
            this.numPurQty.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblPurQty
            // 
            this.lblPurQty.AutoSize = true;
            this.lblPurQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurQty.Location = new System.Drawing.Point(548, 23);
            this.lblPurQty.Name = "lblPurQty";
            this.lblPurQty.Size = new System.Drawing.Size(56, 15);
            this.lblPurQty.TabIndex = 6;
            this.lblPurQty.Text = "Quantity:";
            // 
            // dtpPurExpiry
            // 
            this.dtpPurExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpPurExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPurExpiry.Location = new System.Drawing.Point(410, 42);
            this.dtpPurExpiry.Name = "dtpPurExpiry";
            this.dtpPurExpiry.Size = new System.Drawing.Size(126, 24);
            this.dtpPurExpiry.TabIndex = 5;
            // 
            // lblPurExpiry
            // 
            this.lblPurExpiry.AutoSize = true;
            this.lblPurExpiry.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurExpiry.Location = new System.Drawing.Point(410, 23);
            this.lblPurExpiry.Name = "lblPurExpiry";
            this.lblPurExpiry.Size = new System.Drawing.Size(74, 15);
            this.lblPurExpiry.TabIndex = 4;
            this.lblPurExpiry.Text = "Expiry Date:";
            // 
            // txtPurBatch
            // 
            this.txtPurBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPurBatch.Location = new System.Drawing.Point(270, 42);
            this.txtPurBatch.Name = "txtPurBatch";
            this.txtPurBatch.Size = new System.Drawing.Size(128, 24);
            this.txtPurBatch.TabIndex = 3;
            // 
            // lblPurBatch
            // 
            this.lblPurBatch.AutoSize = true;
            this.lblPurBatch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurBatch.Location = new System.Drawing.Point(270, 23);
            this.lblPurBatch.Name = "lblPurBatch";
            this.lblPurBatch.Size = new System.Drawing.Size(63, 15);
            this.lblPurBatch.TabIndex = 2;
            this.lblPurBatch.Text = "Batch No.:";
            // 
            // cboPurMedicine
            // 
            this.cboPurMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPurMedicine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboPurMedicine.FormattingEnabled = true;
            this.cboPurMedicine.Location = new System.Drawing.Point(16, 42);
            this.cboPurMedicine.Name = "cboPurMedicine";
            this.cboPurMedicine.Size = new System.Drawing.Size(240, 25);
            this.cboPurMedicine.TabIndex = 1;
            this.cboPurMedicine.SelectedIndexChanged += new System.EventHandler(this.cboPurMedicine_SelectedIndexChanged);
            // 
            // lblPurMedicine
            // 
            this.lblPurMedicine.AutoSize = true;
            this.lblPurMedicine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurMedicine.Location = new System.Drawing.Point(16, 23);
            this.lblPurMedicine.Name = "lblPurMedicine";
            this.lblPurMedicine.Size = new System.Drawing.Size(61, 15);
            this.lblPurMedicine.TabIndex = 0;
            this.lblPurMedicine.Text = "Medicine:";
            // 
            // grpPurchaseHeader
            // 
            this.grpPurchaseHeader.BackColor = System.Drawing.Color.White;
            this.grpPurchaseHeader.Controls.Add(this.txtPurNotes);
            this.grpPurchaseHeader.Controls.Add(this.lblPurNotes);
            this.grpPurchaseHeader.Controls.Add(this.dtpPurDate);
            this.grpPurchaseHeader.Controls.Add(this.lblPurDate);
            this.grpPurchaseHeader.Controls.Add(this.txtPurInvoice);
            this.grpPurchaseHeader.Controls.Add(this.lblPurInvoice);
            this.grpPurchaseHeader.Controls.Add(this.cboPurSupplier);
            this.grpPurchaseHeader.Controls.Add(this.lblPurSupplier);
            this.grpPurchaseHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPurchaseHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPurchaseHeader.Location = new System.Drawing.Point(12, 12);
            this.grpPurchaseHeader.Name = "grpPurchaseHeader";
            this.grpPurchaseHeader.Size = new System.Drawing.Size(998, 82);
            this.grpPurchaseHeader.TabIndex = 0;
            this.grpPurchaseHeader.TabStop = false;
            this.grpPurchaseHeader.Text = "Purchase Order Header";
            // 
            // txtPurNotes
            // 
            this.txtPurNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPurNotes.Location = new System.Drawing.Point(650, 42);
            this.txtPurNotes.Name = "txtPurNotes";
            this.txtPurNotes.Size = new System.Drawing.Size(330, 24);
            this.txtPurNotes.TabIndex = 7;
            // 
            // lblPurNotes
            // 
            this.lblPurNotes.AutoSize = true;
            this.lblPurNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurNotes.Location = new System.Drawing.Point(650, 23);
            this.lblPurNotes.Name = "lblPurNotes";
            this.lblPurNotes.Size = new System.Drawing.Size(42, 15);
            this.lblPurNotes.TabIndex = 6;
            this.lblPurNotes.Text = "Notes:";
            // 
            // dtpPurDate
            // 
            this.dtpPurDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpPurDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPurDate.Location = new System.Drawing.Point(495, 42);
            this.dtpPurDate.Name = "dtpPurDate";
            this.dtpPurDate.Size = new System.Drawing.Size(140, 24);
            this.dtpPurDate.TabIndex = 5;
            // 
            // lblPurDate
            // 
            this.lblPurDate.AutoSize = true;
            this.lblPurDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurDate.Location = new System.Drawing.Point(495, 23);
            this.lblPurDate.Name = "lblPurDate";
            this.lblPurDate.Size = new System.Drawing.Size(87, 15);
            this.lblPurDate.TabIndex = 4;
            this.lblPurDate.Text = "Purchase Date:";
            // 
            // txtPurInvoice
            // 
            this.txtPurInvoice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPurInvoice.Location = new System.Drawing.Point(310, 42);
            this.txtPurInvoice.Name = "txtPurInvoice";
            this.txtPurInvoice.Size = new System.Drawing.Size(170, 24);
            this.txtPurInvoice.TabIndex = 3;
            // 
            // lblPurInvoice
            // 
            this.lblPurInvoice.AutoSize = true;
            this.lblPurInvoice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurInvoice.Location = new System.Drawing.Point(310, 23);
            this.lblPurInvoice.Name = "lblPurInvoice";
            this.lblPurInvoice.Size = new System.Drawing.Size(99, 15);
            this.lblPurInvoice.TabIndex = 2;
            this.lblPurInvoice.Text = "Supplier Invoice #:";
            // 
            // cboPurSupplier
            // 
            this.cboPurSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPurSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboPurSupplier.FormattingEnabled = true;
            this.cboPurSupplier.Location = new System.Drawing.Point(16, 42);
            this.cboPurSupplier.Name = "cboPurSupplier";
            this.cboPurSupplier.Size = new System.Drawing.Size(278, 25);
            this.cboPurSupplier.TabIndex = 1;
            // 
            // lblPurSupplier
            // 
            this.lblPurSupplier.AutoSize = true;
            this.lblPurSupplier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPurSupplier.Location = new System.Drawing.Point(16, 23);
            this.lblPurSupplier.Name = "lblPurSupplier";
            this.lblPurSupplier.Size = new System.Drawing.Size(55, 15);
            this.lblPurSupplier.TabIndex = 0;
            this.lblPurSupplier.Text = "Supplier:";
            // 
            // tabPurchaseHistory
            // 
            this.tabPurchaseHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPurchaseHistory.Controls.Add(this.dgvPurchaseItemsHistory);
            this.tabPurchaseHistory.Controls.Add(this.lblHistoryItems);
            this.tabPurchaseHistory.Controls.Add(this.dgvPurchaseHistory);
            this.tabPurchaseHistory.Location = new System.Drawing.Point(4, 26);
            this.tabPurchaseHistory.Name = "tabPurchaseHistory";
            this.tabPurchaseHistory.Padding = new System.Windows.Forms.Padding(12);
            this.tabPurchaseHistory.Size = new System.Drawing.Size(1022, 600);
            this.tabPurchaseHistory.TabIndex = 1;
            this.tabPurchaseHistory.Text = "Purchase History";
            // 
            // dgvPurchaseItemsHistory
            // 
            this.dgvPurchaseItemsHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchaseItemsHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseItemsHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPurchaseItemsHistory.Location = new System.Drawing.Point(12, 336);
            this.dgvPurchaseItemsHistory.Name = "dgvPurchaseItemsHistory";
            this.dgvPurchaseItemsHistory.Size = new System.Drawing.Size(998, 252);
            this.dgvPurchaseItemsHistory.TabIndex = 2;
            // 
            // lblHistoryItems
            // 
            this.lblHistoryItems.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistoryItems.Location = new System.Drawing.Point(12, 304);
            this.lblHistoryItems.Name = "lblHistoryItems";
            this.lblHistoryItems.Padding = new System.Windows.Forms.Padding(0, 6, 0, 4);
            this.lblHistoryItems.Size = new System.Drawing.Size(998, 32);
            this.lblHistoryItems.TabIndex = 1;
            this.lblHistoryItems.Text = "Selected Purchase Line Items:";
            // 
            // dgvPurchaseHistory
            // 
            this.dgvPurchaseHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchaseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvPurchaseHistory.Location = new System.Drawing.Point(12, 12);
            this.dgvPurchaseHistory.Name = "dgvPurchaseHistory";
            this.dgvPurchaseHistory.Size = new System.Drawing.Size(998, 292);
            this.dgvPurchaseHistory.TabIndex = 0;
            this.dgvPurchaseHistory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPurchaseHistory_CellClick);
            // 
            // PurchasesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.tabPurchases);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "PurchasesForm";
            this.Text = "Supplier Purchases";
            this.Load += new System.EventHandler(this.PurchasesForm_Load);
            this.tabPurchases.ResumeLayout(false);
            this.tabNewPurchase.ResumeLayout(false);
            this.pnlPurchaseFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseCart)).EndInit();
            this.grpAddPurchaseItem.ResumeLayout(false);
            this.grpAddPurchaseItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPurSellPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPurQty)).EndInit();
            this.grpPurchaseHeader.ResumeLayout(false);
            this.grpPurchaseHeader.PerformLayout();
            this.tabPurchaseHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseItemsHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseHistory)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabPurchases;
        private System.Windows.Forms.TabPage tabNewPurchase;
        private System.Windows.Forms.GroupBox grpPurchaseHeader;
        private System.Windows.Forms.Label lblPurSupplier;
        private System.Windows.Forms.ComboBox cboPurSupplier;
        private System.Windows.Forms.Label lblPurInvoice;
        private System.Windows.Forms.TextBox txtPurInvoice;
        private System.Windows.Forms.Label lblPurDate;
        private System.Windows.Forms.DateTimePicker dtpPurDate;
        private System.Windows.Forms.Label lblPurNotes;
        private System.Windows.Forms.TextBox txtPurNotes;
        private System.Windows.Forms.GroupBox grpAddPurchaseItem;
        private System.Windows.Forms.Label lblPurMedicine;
        private System.Windows.Forms.ComboBox cboPurMedicine;
        private System.Windows.Forms.Label lblPurBatch;
        private System.Windows.Forms.TextBox txtPurBatch;
        private System.Windows.Forms.Label lblPurExpiry;
        private System.Windows.Forms.DateTimePicker dtpPurExpiry;
        private System.Windows.Forms.Label lblPurQty;
        private System.Windows.Forms.NumericUpDown numPurQty;
        private System.Windows.Forms.Label lblPurCost;
        private System.Windows.Forms.NumericUpDown numPurCost;
        private System.Windows.Forms.Label lblPurSellPrice;
        private System.Windows.Forms.NumericUpDown numPurSellPrice;
        private System.Windows.Forms.Button btnAddToPurchaseCart;
        private System.Windows.Forms.DataGridView dgvPurchaseCart;
        private System.Windows.Forms.Panel pnlPurchaseFooter;
        private System.Windows.Forms.Label lblPurchaseTotal;
        private System.Windows.Forms.Button btnRemovePurchaseItem;
        private System.Windows.Forms.Button btnSavePurchase;
        private System.Windows.Forms.TabPage tabPurchaseHistory;
        private System.Windows.Forms.DataGridView dgvPurchaseHistory;
        private System.Windows.Forms.Label lblHistoryItems;
        private System.Windows.Forms.DataGridView dgvPurchaseItemsHistory;
    }
}
