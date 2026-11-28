namespace PharmacyManagementSystem.Forms
{
    partial class SuppliersForm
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
            this.grpSupplier = new System.Windows.Forms.GroupBox();
            this.btnClearSupplier = new System.Windows.Forms.Button();
            this.btnDeleteSupplier = new System.Windows.Forms.Button();
            this.btnUpdateSupplier = new System.Windows.Forms.Button();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.chkSupActive = new System.Windows.Forms.CheckBox();
            this.txtSupAddress = new System.Windows.Forms.TextBox();
            this.lblSupAddress = new System.Windows.Forms.Label();
            this.txtSupEmail = new System.Windows.Forms.TextBox();
            this.lblSupEmail = new System.Windows.Forms.Label();
            this.txtSupPhone = new System.Windows.Forms.TextBox();
            this.lblSupPhone = new System.Windows.Forms.Label();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.lblContactPerson = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.pnlSupSearch = new System.Windows.Forms.Panel();
            this.txtSearchSupplier = new System.Windows.Forms.TextBox();
            this.lblSearchSupplier = new System.Windows.Forms.Label();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.grpSupplier.SuspendLayout();
            this.pnlSupSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.SuspendLayout();
            // 
            // grpSupplier
            // 
            this.grpSupplier.BackColor = System.Drawing.Color.White;
            this.grpSupplier.Controls.Add(this.btnClearSupplier);
            this.grpSupplier.Controls.Add(this.btnDeleteSupplier);
            this.grpSupplier.Controls.Add(this.btnUpdateSupplier);
            this.grpSupplier.Controls.Add(this.btnAddSupplier);
            this.grpSupplier.Controls.Add(this.chkSupActive);
            this.grpSupplier.Controls.Add(this.txtSupAddress);
            this.grpSupplier.Controls.Add(this.lblSupAddress);
            this.grpSupplier.Controls.Add(this.txtSupEmail);
            this.grpSupplier.Controls.Add(this.lblSupEmail);
            this.grpSupplier.Controls.Add(this.txtSupPhone);
            this.grpSupplier.Controls.Add(this.lblSupPhone);
            this.grpSupplier.Controls.Add(this.txtContactPerson);
            this.grpSupplier.Controls.Add(this.lblContactPerson);
            this.grpSupplier.Controls.Add(this.txtCompanyName);
            this.grpSupplier.Controls.Add(this.lblCompanyName);
            this.grpSupplier.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSupplier.Location = new System.Drawing.Point(12, 12);
            this.grpSupplier.Name = "grpSupplier";
            this.grpSupplier.Size = new System.Drawing.Size(330, 606);
            this.grpSupplier.TabIndex = 0;
            this.grpSupplier.TabStop = false;
            this.grpSupplier.Text = "Supplier Information";
            // 
            // btnClearSupplier
            // 
            this.btnClearSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearSupplier.FlatAppearance.BorderSize = 0;
            this.btnClearSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearSupplier.Location = new System.Drawing.Point(170, 488);
            this.btnClearSupplier.Name = "btnClearSupplier";
            this.btnClearSupplier.Size = new System.Drawing.Size(142, 36);
            this.btnClearSupplier.TabIndex = 14;
            this.btnClearSupplier.Text = "Clear";
            this.btnClearSupplier.UseVisualStyleBackColor = false;
            this.btnClearSupplier.Click += new System.EventHandler(this.btnClearSupplier_Click);
            // 
            // btnDeleteSupplier
            // 
            this.btnDeleteSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnDeleteSupplier.FlatAppearance.BorderSize = 0;
            this.btnDeleteSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSupplier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSupplier.Location = new System.Drawing.Point(18, 488);
            this.btnDeleteSupplier.Name = "btnDeleteSupplier";
            this.btnDeleteSupplier.Size = new System.Drawing.Size(142, 36);
            this.btnDeleteSupplier.TabIndex = 13;
            this.btnDeleteSupplier.Text = "Delete";
            this.btnDeleteSupplier.UseVisualStyleBackColor = false;
            this.btnDeleteSupplier.Click += new System.EventHandler(this.btnDeleteSupplier_Click);
            // 
            // btnUpdateSupplier
            // 
            this.btnUpdateSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnUpdateSupplier.FlatAppearance.BorderSize = 0;
            this.btnUpdateSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateSupplier.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSupplier.Location = new System.Drawing.Point(170, 442);
            this.btnUpdateSupplier.Name = "btnUpdateSupplier";
            this.btnUpdateSupplier.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateSupplier.TabIndex = 12;
            this.btnUpdateSupplier.Text = "Update";
            this.btnUpdateSupplier.UseVisualStyleBackColor = false;
            this.btnUpdateSupplier.Click += new System.EventHandler(this.btnUpdateSupplier_Click);
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddSupplier.FlatAppearance.BorderSize = 0;
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(18, 442);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(142, 36);
            this.btnAddSupplier.TabIndex = 11;
            this.btnAddSupplier.Text = "+ Add Supplier";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            // 
            // chkSupActive
            // 
            this.chkSupActive.AutoSize = true;
            this.chkSupActive.Checked = true;
            this.chkSupActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSupActive.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSupActive.Location = new System.Drawing.Point(18, 405);
            this.chkSupActive.Name = "chkSupActive";
            this.chkSupActive.Size = new System.Drawing.Size(107, 19);
            this.chkSupActive.TabIndex = 10;
            this.chkSupActive.Text = "Active Supplier";
            this.chkSupActive.UseVisualStyleBackColor = true;
            // 
            // txtSupAddress
            // 
            this.txtSupAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSupAddress.Location = new System.Drawing.Point(18, 326);
            this.txtSupAddress.Multiline = true;
            this.txtSupAddress.Name = "txtSupAddress";
            this.txtSupAddress.Size = new System.Drawing.Size(294, 65);
            this.txtSupAddress.TabIndex = 9;
            // 
            // lblSupAddress
            // 
            this.lblSupAddress.AutoSize = true;
            this.lblSupAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupAddress.Location = new System.Drawing.Point(18, 306);
            this.lblSupAddress.Name = "lblSupAddress";
            this.lblSupAddress.Size = new System.Drawing.Size(52, 15);
            this.lblSupAddress.TabIndex = 8;
            this.lblSupAddress.Text = "Address:";
            // 
            // txtSupEmail
            // 
            this.txtSupEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSupEmail.Location = new System.Drawing.Point(18, 266);
            this.txtSupEmail.Name = "txtSupEmail";
            this.txtSupEmail.Size = new System.Drawing.Size(294, 24);
            this.txtSupEmail.TabIndex = 7;
            // 
            // lblSupEmail
            // 
            this.lblSupEmail.AutoSize = true;
            this.lblSupEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupEmail.Location = new System.Drawing.Point(18, 246);
            this.lblSupEmail.Name = "lblSupEmail";
            this.lblSupEmail.Size = new System.Drawing.Size(39, 15);
            this.lblSupEmail.TabIndex = 6;
            this.lblSupEmail.Text = "Email:";
            // 
            // txtSupPhone
            // 
            this.txtSupPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSupPhone.Location = new System.Drawing.Point(18, 206);
            this.txtSupPhone.Name = "txtSupPhone";
            this.txtSupPhone.Size = new System.Drawing.Size(294, 24);
            this.txtSupPhone.TabIndex = 5;
            // 
            // lblSupPhone
            // 
            this.lblSupPhone.AutoSize = true;
            this.lblSupPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupPhone.Location = new System.Drawing.Point(18, 186);
            this.lblSupPhone.Name = "lblSupPhone";
            this.lblSupPhone.Size = new System.Drawing.Size(44, 15);
            this.lblSupPhone.TabIndex = 4;
            this.lblSupPhone.Text = "Phone:";
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtContactPerson.Location = new System.Drawing.Point(18, 146);
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(294, 24);
            this.txtContactPerson.TabIndex = 3;
            // 
            // lblContactPerson
            // 
            this.lblContactPerson.AutoSize = true;
            this.lblContactPerson.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblContactPerson.Location = new System.Drawing.Point(18, 126);
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.Size = new System.Drawing.Size(90, 15);
            this.lblContactPerson.TabIndex = 2;
            this.lblContactPerson.Text = "Contact Person:";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCompanyName.Location = new System.Drawing.Point(18, 86);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(294, 24);
            this.txtCompanyName.TabIndex = 1;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompanyName.Location = new System.Drawing.Point(18, 66);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(96, 15);
            this.lblCompanyName.TabIndex = 0;
            this.lblCompanyName.Text = "Company Name:";
            // 
            // pnlSupSearch
            // 
            this.pnlSupSearch.BackColor = System.Drawing.Color.White;
            this.pnlSupSearch.Controls.Add(this.txtSearchSupplier);
            this.pnlSupSearch.Controls.Add(this.lblSearchSupplier);
            this.pnlSupSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSupSearch.Location = new System.Drawing.Point(342, 12);
            this.pnlSupSearch.Name = "pnlSupSearch";
            this.pnlSupSearch.Size = new System.Drawing.Size(676, 50);
            this.pnlSupSearch.TabIndex = 1;
            // 
            // txtSearchSupplier
            // 
            this.txtSearchSupplier.Location = new System.Drawing.Point(110, 13);
            this.txtSearchSupplier.Name = "txtSearchSupplier";
            this.txtSearchSupplier.Size = new System.Drawing.Size(340, 23);
            this.txtSearchSupplier.TabIndex = 1;
            this.txtSearchSupplier.TextChanged += new System.EventHandler(this.txtSearchSupplier_TextChanged);
            // 
            // lblSearchSupplier
            // 
            this.lblSearchSupplier.AutoSize = true;
            this.lblSearchSupplier.Location = new System.Drawing.Point(16, 16);
            this.lblSearchSupplier.Name = "lblSearchSupplier";
            this.lblSearchSupplier.Size = new System.Drawing.Size(88, 15);
            this.lblSearchSupplier.TabIndex = 0;
            this.lblSearchSupplier.Text = "Search Supplier:";
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSuppliers.Location = new System.Drawing.Point(342, 62);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.Size = new System.Drawing.Size(676, 556);
            this.dgvSuppliers.TabIndex = 2;
            this.dgvSuppliers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuppliers_CellClick);
            // 
            // SuppliersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.dgvSuppliers);
            this.Controls.Add(this.pnlSupSearch);
            this.Controls.Add(this.grpSupplier);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SuppliersForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Supplier Directory";
            this.Load += new System.EventHandler(this.SuppliersForm_Load);
            this.grpSupplier.ResumeLayout(false);
            this.grpSupplier.PerformLayout();
            this.pnlSupSearch.ResumeLayout(false);
            this.pnlSupSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpSupplier;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblSupPhone;
        private System.Windows.Forms.TextBox txtSupPhone;
        private System.Windows.Forms.Label lblSupEmail;
        private System.Windows.Forms.TextBox txtSupEmail;
        private System.Windows.Forms.Label lblSupAddress;
        private System.Windows.Forms.TextBox txtSupAddress;
        private System.Windows.Forms.CheckBox chkSupActive;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.Button btnUpdateSupplier;
        private System.Windows.Forms.Button btnDeleteSupplier;
        private System.Windows.Forms.Button btnClearSupplier;
        private System.Windows.Forms.Panel pnlSupSearch;
        private System.Windows.Forms.Label lblSearchSupplier;
        private System.Windows.Forms.TextBox txtSearchSupplier;
        private System.Windows.Forms.DataGridView dgvSuppliers;
    }
}
