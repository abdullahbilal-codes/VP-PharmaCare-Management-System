namespace PharmacyManagementSystem.Forms
{
    partial class MedicinesForm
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
            this.tabMedicines = new System.Windows.Forms.TabControl();
            this.tabPageMeds = new System.Windows.Forms.TabPage();
            this.dgvMedicines = new System.Windows.Forms.DataGridView();
            this.pnlMedSearch = new System.Windows.Forms.Panel();
            this.btnSearchMed = new System.Windows.Forms.Button();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.txtSearchMed = new System.Windows.Forms.TextBox();
            this.lblSearchMed = new System.Windows.Forms.Label();
            this.grpMedForm = new System.Windows.Forms.GroupBox();
            this.btnClearMed = new System.Windows.Forms.Button();
            this.btnDeleteMed = new System.Windows.Forms.Button();
            this.btnUpdateMed = new System.Windows.Forms.Button();
            this.btnAddMed = new System.Windows.Forms.Button();
            this.txtMedDescription = new System.Windows.Forms.TextBox();
            this.lblMedDesc = new System.Windows.Forms.Label();
            this.numReorderLevel = new System.Windows.Forms.NumericUpDown();
            this.lblReorderLevel = new System.Windows.Forms.Label();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.txtManufacturer = new System.Windows.Forms.TextBox();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.cboMedCategory = new System.Windows.Forms.ComboBox();
            this.lblMedCategory = new System.Windows.Forms.Label();
            this.txtGenericName = new System.Windows.Forms.TextBox();
            this.lblGenericName = new System.Windows.Forms.Label();
            this.txtMedicineName = new System.Windows.Forms.TextBox();
            this.lblMedicineName = new System.Windows.Forms.Label();
            this.tabPageCategories = new System.Windows.Forms.TabPage();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.grpCategoryForm = new System.Windows.Forms.GroupBox();
            this.btnClearCat = new System.Windows.Forms.Button();
            this.btnDeleteCat = new System.Windows.Forms.Button();
            this.btnUpdateCat = new System.Windows.Forms.Button();
            this.btnAddCat = new System.Windows.Forms.Button();
            this.txtCatDesc = new System.Windows.Forms.TextBox();
            this.lblCatDesc = new System.Windows.Forms.Label();
            this.txtCatName = new System.Windows.Forms.TextBox();
            this.lblCatName = new System.Windows.Forms.Label();
            this.tabMedicines.SuspendLayout();
            this.tabPageMeds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).BeginInit();
            this.pnlMedSearch.SuspendLayout();
            this.grpMedForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            this.tabPageCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.grpCategoryForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMedicines
            // 
            this.tabMedicines.Controls.Add(this.tabPageMeds);
            this.tabMedicines.Controls.Add(this.tabPageCategories);
            this.tabMedicines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMedicines.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMedicines.Location = new System.Drawing.Point(0, 0);
            this.tabMedicines.Name = "tabMedicines";
            this.tabMedicines.SelectedIndex = 0;
            this.tabMedicines.Size = new System.Drawing.Size(1030, 630);
            this.tabMedicines.TabIndex = 0;
            // 
            // tabPageMeds
            // 
            this.tabPageMeds.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPageMeds.Controls.Add(this.dgvMedicines);
            this.tabPageMeds.Controls.Add(this.pnlMedSearch);
            this.tabPageMeds.Controls.Add(this.grpMedForm);
            this.tabPageMeds.Location = new System.Drawing.Point(4, 26);
            this.tabPageMeds.Name = "tabPageMeds";
            this.tabPageMeds.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageMeds.Size = new System.Drawing.Size(1022, 600);
            this.tabPageMeds.TabIndex = 0;
            this.tabPageMeds.Text = "Medicine Inventory Records";
            // 
            // dgvMedicines
            // 
            this.dgvMedicines.BackgroundColor = System.Drawing.Color.White;
            this.dgvMedicines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMedicines.Location = new System.Drawing.Point(342, 62);
            this.dgvMedicines.Name = "dgvMedicines";
            this.dgvMedicines.Size = new System.Drawing.Size(668, 526);
            this.dgvMedicines.TabIndex = 2;
            this.dgvMedicines.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedicines_CellClick);
            // 
            // pnlMedSearch
            // 
            this.pnlMedSearch.BackColor = System.Drawing.Color.White;
            this.pnlMedSearch.Controls.Add(this.btnSearchMed);
            this.pnlMedSearch.Controls.Add(this.cboFilterCategory);
            this.pnlMedSearch.Controls.Add(this.lblFilterCategory);
            this.pnlMedSearch.Controls.Add(this.txtSearchMed);
            this.pnlMedSearch.Controls.Add(this.lblSearchMed);
            this.pnlMedSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMedSearch.Location = new System.Drawing.Point(342, 12);
            this.pnlMedSearch.Name = "pnlMedSearch";
            this.pnlMedSearch.Size = new System.Drawing.Size(668, 50);
            this.pnlMedSearch.TabIndex = 1;
            // 
            // btnSearchMed
            // 
            this.btnSearchMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.btnSearchMed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchMed.ForeColor = System.Drawing.Color.White;
            this.btnSearchMed.Location = new System.Drawing.Point(560, 10);
            this.btnSearchMed.Name = "btnSearchMed";
            this.btnSearchMed.Size = new System.Drawing.Size(92, 30);
            this.btnSearchMed.TabIndex = 4;
            this.btnSearchMed.Text = "Search";
            this.btnSearchMed.UseVisualStyleBackColor = false;
            this.btnSearchMed.Click += new System.EventHandler(this.btnSearchMed_Click);
            // 
            // cboFilterCategory
            // 
            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.FormattingEnabled = true;
            this.cboFilterCategory.Location = new System.Drawing.Point(378, 12);
            this.cboFilterCategory.Name = "cboFilterCategory";
            this.cboFilterCategory.Size = new System.Drawing.Size(170, 25);
            this.cboFilterCategory.TabIndex = 3;
            this.cboFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cboFilterCategory_SelectedIndexChanged);
            // 
            // lblFilterCategory
            // 
            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Location = new System.Drawing.Point(312, 16);
            this.lblFilterCategory.Name = "lblFilterCategory";
            this.lblFilterCategory.Size = new System.Drawing.Size(63, 17);
            this.lblFilterCategory.TabIndex = 2;
            this.lblFilterCategory.Text = "Category:";
            // 
            // txtSearchMed
            // 
            this.txtSearchMed.Location = new System.Drawing.Point(72, 12);
            this.txtSearchMed.Name = "txtSearchMed";
            this.txtSearchMed.Size = new System.Drawing.Size(226, 24);
            this.txtSearchMed.TabIndex = 1;
            this.txtSearchMed.TextChanged += new System.EventHandler(this.txtSearchMed_TextChanged);
            // 
            // lblSearchMed
            // 
            this.lblSearchMed.AutoSize = true;
            this.lblSearchMed.Location = new System.Drawing.Point(14, 16);
            this.lblSearchMed.Name = "lblSearchMed";
            this.lblSearchMed.Size = new System.Drawing.Size(52, 17);
            this.lblSearchMed.TabIndex = 0;
            this.lblSearchMed.Text = "Search:";
            // 
            // grpMedForm
            // 
            this.grpMedForm.BackColor = System.Drawing.Color.White;
            this.grpMedForm.Controls.Add(this.btnClearMed);
            this.grpMedForm.Controls.Add(this.btnDeleteMed);
            this.grpMedForm.Controls.Add(this.btnUpdateMed);
            this.grpMedForm.Controls.Add(this.btnAddMed);
            this.grpMedForm.Controls.Add(this.txtMedDescription);
            this.grpMedForm.Controls.Add(this.lblMedDesc);
            this.grpMedForm.Controls.Add(this.numReorderLevel);
            this.grpMedForm.Controls.Add(this.lblReorderLevel);
            this.grpMedForm.Controls.Add(this.numUnitPrice);
            this.grpMedForm.Controls.Add(this.lblUnitPrice);
            this.grpMedForm.Controls.Add(this.txtManufacturer);
            this.grpMedForm.Controls.Add(this.lblManufacturer);
            this.grpMedForm.Controls.Add(this.cboMedCategory);
            this.grpMedForm.Controls.Add(this.lblMedCategory);
            this.grpMedForm.Controls.Add(this.txtGenericName);
            this.grpMedForm.Controls.Add(this.lblGenericName);
            this.grpMedForm.Controls.Add(this.txtMedicineName);
            this.grpMedForm.Controls.Add(this.lblMedicineName);
            this.grpMedForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpMedForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMedForm.Location = new System.Drawing.Point(12, 12);
            this.grpMedForm.Name = "grpMedForm";
            this.grpMedForm.Size = new System.Drawing.Size(330, 576);
            this.grpMedForm.TabIndex = 0;
            this.grpMedForm.TabStop = false;
            this.grpMedForm.Text = "Medicine Details";
            // 
            // btnClearMed
            // 
            this.btnClearMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearMed.FlatAppearance.BorderSize = 0;
            this.btnClearMed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearMed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearMed.Location = new System.Drawing.Point(170, 515);
            this.btnClearMed.Name = "btnClearMed";
            this.btnClearMed.Size = new System.Drawing.Size(142, 36);
            this.btnClearMed.TabIndex = 17;
            this.btnClearMed.Text = "Clear";
            this.btnClearMed.UseVisualStyleBackColor = false;
            this.btnClearMed.Click += new System.EventHandler(this.btnClearMed_Click);
            // 
            // btnDeleteMed
            // 
            this.btnDeleteMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnDeleteMed.FlatAppearance.BorderSize = 0;
            this.btnDeleteMed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteMed.ForeColor = System.Drawing.Color.White;
            this.btnDeleteMed.Location = new System.Drawing.Point(18, 515);
            this.btnDeleteMed.Name = "btnDeleteMed";
            this.btnDeleteMed.Size = new System.Drawing.Size(142, 36);
            this.btnDeleteMed.TabIndex = 16;
            this.btnDeleteMed.Text = "Delete";
            this.btnDeleteMed.UseVisualStyleBackColor = false;
            this.btnDeleteMed.Click += new System.EventHandler(this.btnDeleteMed_Click);
            // 
            // btnUpdateMed
            // 
            this.btnUpdateMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnUpdateMed.FlatAppearance.BorderSize = 0;
            this.btnUpdateMed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateMed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateMed.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMed.Location = new System.Drawing.Point(170, 470);
            this.btnUpdateMed.Name = "btnUpdateMed";
            this.btnUpdateMed.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateMed.TabIndex = 15;
            this.btnUpdateMed.Text = "Update";
            this.btnUpdateMed.UseVisualStyleBackColor = false;
            this.btnUpdateMed.Click += new System.EventHandler(this.btnUpdateMed_Click);
            // 
            // btnAddMed
            // 
            this.btnAddMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddMed.FlatAppearance.BorderSize = 0;
            this.btnAddMed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddMed.ForeColor = System.Drawing.Color.White;
            this.btnAddMed.Location = new System.Drawing.Point(18, 470);
            this.btnAddMed.Name = "btnAddMed";
            this.btnAddMed.Size = new System.Drawing.Size(142, 36);
            this.btnAddMed.TabIndex = 14;
            this.btnAddMed.Text = "+ Add Medicine";
            this.btnAddMed.UseVisualStyleBackColor = false;
            this.btnAddMed.Click += new System.EventHandler(this.btnAddMed_Click);
            // 
            // txtMedDescription
            // 
            this.txtMedDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMedDescription.Location = new System.Drawing.Point(18, 386);
            this.txtMedDescription.Multiline = true;
            this.txtMedDescription.Name = "txtMedDescription";
            this.txtMedDescription.Size = new System.Drawing.Size(294, 65);
            this.txtMedDescription.TabIndex = 13;
            // 
            // lblMedDesc
            // 
            this.lblMedDesc.AutoSize = true;
            this.lblMedDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMedDesc.Location = new System.Drawing.Point(18, 366);
            this.lblMedDesc.Name = "lblMedDesc";
            this.lblMedDesc.Size = new System.Drawing.Size(70, 15);
            this.lblMedDesc.TabIndex = 12;
            this.lblMedDesc.Text = "Description:";
            // 
            // numReorderLevel
            // 
            this.numReorderLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numReorderLevel.Location = new System.Drawing.Point(172, 326);
            this.numReorderLevel.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numReorderLevel.Name = "numReorderLevel";
            this.numReorderLevel.Size = new System.Drawing.Size(140, 24);
            this.numReorderLevel.TabIndex = 11;
            this.numReorderLevel.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblReorderLevel
            // 
            this.lblReorderLevel.AutoSize = true;
            this.lblReorderLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReorderLevel.Location = new System.Drawing.Point(172, 306);
            this.lblReorderLevel.Name = "lblReorderLevel";
            this.lblReorderLevel.Size = new System.Drawing.Size(87, 15);
            this.lblReorderLevel.TabIndex = 10;
            this.lblReorderLevel.Text = "Reorder Level:";
            // 
            // numUnitPrice
            // 
            this.numUnitPrice.DecimalPlaces = 2;
            this.numUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numUnitPrice.Location = new System.Drawing.Point(18, 326);
            this.numUnitPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.Size = new System.Drawing.Size(140, 24);
            this.numUnitPrice.TabIndex = 9;
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUnitPrice.Location = new System.Drawing.Point(18, 306);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(91, 15);
            this.lblUnitPrice.TabIndex = 8;
            this.lblUnitPrice.Text = "Unit Price (Rs.):";
            // 
            // txtManufacturer
            // 
            this.txtManufacturer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtManufacturer.Location = new System.Drawing.Point(18, 268);
            this.txtManufacturer.Name = "txtManufacturer";
            this.txtManufacturer.Size = new System.Drawing.Size(294, 24);
            this.txtManufacturer.TabIndex = 7;
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoSize = true;
            this.lblManufacturer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblManufacturer.Location = new System.Drawing.Point(18, 248);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(82, 15);
            this.lblManufacturer.TabIndex = 6;
            this.lblManufacturer.Text = "Manufacturer:";
            // 
            // cboMedCategory
            // 
            this.cboMedCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMedCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboMedCategory.FormattingEnabled = true;
            this.cboMedCategory.Location = new System.Drawing.Point(18, 210);
            this.cboMedCategory.Name = "cboMedCategory";
            this.cboMedCategory.Size = new System.Drawing.Size(294, 25);
            this.cboMedCategory.TabIndex = 5;
            // 
            // lblMedCategory
            // 
            this.lblMedCategory.AutoSize = true;
            this.lblMedCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMedCategory.Location = new System.Drawing.Point(18, 190);
            this.lblMedCategory.Name = "lblMedCategory";
            this.lblMedCategory.Size = new System.Drawing.Size(61, 15);
            this.lblMedCategory.TabIndex = 4;
            this.lblMedCategory.Text = "Category:";
            // 
            // txtGenericName
            // 
            this.txtGenericName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGenericName.Location = new System.Drawing.Point(18, 152);
            this.txtGenericName.Name = "txtGenericName";
            this.txtGenericName.Size = new System.Drawing.Size(294, 24);
            this.txtGenericName.TabIndex = 3;
            // 
            // lblGenericName
            // 
            this.lblGenericName.AutoSize = true;
            this.lblGenericName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGenericName.Location = new System.Drawing.Point(18, 132);
            this.lblGenericName.Name = "lblGenericName";
            this.lblGenericName.Size = new System.Drawing.Size(86, 15);
            this.lblGenericName.TabIndex = 2;
            this.lblGenericName.Text = "Generic Name:";
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMedicineName.Location = new System.Drawing.Point(18, 94);
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.Size = new System.Drawing.Size(294, 24);
            this.txtMedicineName.TabIndex = 1;
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMedicineName.Location = new System.Drawing.Point(18, 74);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(96, 15);
            this.lblMedicineName.TabIndex = 0;
            this.lblMedicineName.Text = "Medicine Name:";
            // 
            // tabPageCategories
            // 
            this.tabPageCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPageCategories.Controls.Add(this.dgvCategories);
            this.tabPageCategories.Controls.Add(this.grpCategoryForm);
            this.tabPageCategories.Location = new System.Drawing.Point(4, 26);
            this.tabPageCategories.Name = "tabPageCategories";
            this.tabPageCategories.Padding = new System.Windows.Forms.Padding(12);
            this.tabPageCategories.Size = new System.Drawing.Size(1022, 600);
            this.tabPageCategories.TabIndex = 1;
            this.tabPageCategories.Text = "Medicine Categories";
            // 
            // dgvCategories
            // 
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategories.Location = new System.Drawing.Point(342, 12);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.Size = new System.Drawing.Size(668, 576);
            this.dgvCategories.TabIndex = 1;
            this.dgvCategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategories_CellClick);
            // 
            // grpCategoryForm
            // 
            this.grpCategoryForm.BackColor = System.Drawing.Color.White;
            this.grpCategoryForm.Controls.Add(this.btnClearCat);
            this.grpCategoryForm.Controls.Add(this.btnDeleteCat);
            this.grpCategoryForm.Controls.Add(this.btnUpdateCat);
            this.grpCategoryForm.Controls.Add(this.btnAddCat);
            this.grpCategoryForm.Controls.Add(this.txtCatDesc);
            this.grpCategoryForm.Controls.Add(this.lblCatDesc);
            this.grpCategoryForm.Controls.Add(this.txtCatName);
            this.grpCategoryForm.Controls.Add(this.lblCatName);
            this.grpCategoryForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpCategoryForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCategoryForm.Location = new System.Drawing.Point(12, 12);
            this.grpCategoryForm.Name = "grpCategoryForm";
            this.grpCategoryForm.Size = new System.Drawing.Size(330, 576);
            this.grpCategoryForm.TabIndex = 0;
            this.grpCategoryForm.TabStop = false;
            this.grpCategoryForm.Text = "Category Details";
            // 
            // btnClearCat
            // 
            this.btnClearCat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearCat.FlatAppearance.BorderSize = 0;
            this.btnClearCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearCat.Location = new System.Drawing.Point(170, 290);
            this.btnClearCat.Name = "btnClearCat";
            this.btnClearCat.Size = new System.Drawing.Size(142, 36);
            this.btnClearCat.TabIndex = 7;
            this.btnClearCat.Text = "Clear";
            this.btnClearCat.UseVisualStyleBackColor = false;
            this.btnClearCat.Click += new System.EventHandler(this.btnClearCat_Click);
            // 
            // btnDeleteCat
            // 
            this.btnDeleteCat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnDeleteCat.FlatAppearance.BorderSize = 0;
            this.btnDeleteCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteCat.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCat.Location = new System.Drawing.Point(18, 290);
            this.btnDeleteCat.Name = "btnDeleteCat";
            this.btnDeleteCat.Size = new System.Drawing.Size(142, 36);
            this.btnDeleteCat.TabIndex = 6;
            this.btnDeleteCat.Text = "Delete";
            this.btnDeleteCat.UseVisualStyleBackColor = false;
            this.btnDeleteCat.Click += new System.EventHandler(this.btnDeleteCat_Click);
            // 
            // btnUpdateCat
            // 
            this.btnUpdateCat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnUpdateCat.FlatAppearance.BorderSize = 0;
            this.btnUpdateCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateCat.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCat.Location = new System.Drawing.Point(170, 244);
            this.btnUpdateCat.Name = "btnUpdateCat";
            this.btnUpdateCat.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateCat.TabIndex = 5;
            this.btnUpdateCat.Text = "Update";
            this.btnUpdateCat.UseVisualStyleBackColor = false;
            this.btnUpdateCat.Click += new System.EventHandler(this.btnUpdateCat_Click);
            // 
            // btnAddCat
            // 
            this.btnAddCat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddCat.FlatAppearance.BorderSize = 0;
            this.btnAddCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddCat.ForeColor = System.Drawing.Color.White;
            this.btnAddCat.Location = new System.Drawing.Point(18, 244);
            this.btnAddCat.Name = "btnAddCat";
            this.btnAddCat.Size = new System.Drawing.Size(142, 36);
            this.btnAddCat.TabIndex = 4;
            this.btnAddCat.Text = "+ Add Category";
            this.btnAddCat.UseVisualStyleBackColor = false;
            this.btnAddCat.Click += new System.EventHandler(this.btnAddCat_Click);
            // 
            // txtCatDesc
            // 
            this.txtCatDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCatDesc.Location = new System.Drawing.Point(18, 134);
            this.txtCatDesc.Multiline = true;
            this.txtCatDesc.Name = "txtCatDesc";
            this.txtCatDesc.Size = new System.Drawing.Size(294, 80);
            this.txtCatDesc.TabIndex = 3;
            // 
            // lblCatDesc
            // 
            this.lblCatDesc.AutoSize = true;
            this.lblCatDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCatDesc.Location = new System.Drawing.Point(18, 114);
            this.lblCatDesc.Name = "lblCatDesc";
            this.lblCatDesc.Size = new System.Drawing.Size(70, 15);
            this.lblCatDesc.TabIndex = 2;
            this.lblCatDesc.Text = "Description:";
            // 
            // txtCatName
            // 
            this.txtCatName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCatName.Location = new System.Drawing.Point(18, 72);
            this.txtCatName.Name = "txtCatName";
            this.txtCatName.Size = new System.Drawing.Size(294, 24);
            this.txtCatName.TabIndex = 1;
            // 
            // lblCatName
            // 
            this.lblCatName.AutoSize = true;
            this.lblCatName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCatName.Location = new System.Drawing.Point(18, 52);
            this.lblCatName.Name = "lblCatName";
            this.lblCatName.Size = new System.Drawing.Size(96, 15);
            this.lblCatName.TabIndex = 0;
            this.lblCatName.Text = "Category Name:";
            // 
            // MedicinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.tabMedicines);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MedicinesForm";
            this.Text = "Medicines & Categories";
            this.Load += new System.EventHandler(this.MedicinesForm_Load);
            this.tabMedicines.ResumeLayout(false);
            this.tabPageMeds.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicines)).EndInit();
            this.pnlMedSearch.ResumeLayout(false);
            this.pnlMedSearch.PerformLayout();
            this.grpMedForm.ResumeLayout(false);
            this.grpMedForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            this.tabPageCategories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.grpCategoryForm.ResumeLayout(false);
            this.grpCategoryForm.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMedicines;
        private System.Windows.Forms.TabPage tabPageMeds;
        private System.Windows.Forms.GroupBox grpMedForm;
        private System.Windows.Forms.Label lblMedicineName;
        private System.Windows.Forms.TextBox txtMedicineName;
        private System.Windows.Forms.Label lblGenericName;
        private System.Windows.Forms.TextBox txtGenericName;
        private System.Windows.Forms.Label lblMedCategory;
        private System.Windows.Forms.ComboBox cboMedCategory;
        private System.Windows.Forms.Label lblManufacturer;
        private System.Windows.Forms.TextBox txtManufacturer;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.NumericUpDown numUnitPrice;
        private System.Windows.Forms.Label lblReorderLevel;
        private System.Windows.Forms.NumericUpDown numReorderLevel;
        private System.Windows.Forms.Label lblMedDesc;
        private System.Windows.Forms.TextBox txtMedDescription;
        private System.Windows.Forms.Button btnAddMed;
        private System.Windows.Forms.Button btnUpdateMed;
        private System.Windows.Forms.Button btnDeleteMed;
        private System.Windows.Forms.Button btnClearMed;
        private System.Windows.Forms.Panel pnlMedSearch;
        private System.Windows.Forms.Label lblSearchMed;
        private System.Windows.Forms.TextBox txtSearchMed;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.Button btnSearchMed;
        private System.Windows.Forms.DataGridView dgvMedicines;
        private System.Windows.Forms.TabPage tabPageCategories;
        private System.Windows.Forms.GroupBox grpCategoryForm;
        private System.Windows.Forms.Label lblCatName;
        private System.Windows.Forms.TextBox txtCatName;
        private System.Windows.Forms.Label lblCatDesc;
        private System.Windows.Forms.TextBox txtCatDesc;
        private System.Windows.Forms.Button btnAddCat;
        private System.Windows.Forms.Button btnUpdateCat;
        private System.Windows.Forms.Button btnDeleteCat;
        private System.Windows.Forms.Button btnClearCat;
        private System.Windows.Forms.DataGridView dgvCategories;
    }
}
