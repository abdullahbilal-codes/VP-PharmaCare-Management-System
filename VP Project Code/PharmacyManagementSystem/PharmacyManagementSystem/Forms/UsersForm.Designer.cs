namespace PharmacyManagementSystem.Forms
{
    partial class UsersForm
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
            this.grpUserForm = new System.Windows.Forms.GroupBox();
            this.btnClearUser = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.chkUserActive = new System.Windows.Forms.CheckBox();
            this.txtUserPhone = new System.Windows.Forms.TextBox();
            this.lblUserPhone = new System.Windows.Forms.Label();
            this.cboUserRole = new System.Windows.Forms.ComboBox();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.txtUserPass = new System.Windows.Forms.TextBox();
            this.lblUserPass = new System.Windows.Forms.Label();
            this.txtUserFullName = new System.Windows.Forms.TextBox();
            this.lblUserFullName = new System.Windows.Forms.Label();
            this.txtUserUsername = new System.Windows.Forms.TextBox();
            this.lblUserUsername = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.grpUserForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // grpUserForm
            // 
            this.grpUserForm.BackColor = System.Drawing.Color.White;
            this.grpUserForm.Controls.Add(this.btnClearUser);
            this.grpUserForm.Controls.Add(this.btnDeleteUser);
            this.grpUserForm.Controls.Add(this.btnUpdateUser);
            this.grpUserForm.Controls.Add(this.btnAddUser);
            this.grpUserForm.Controls.Add(this.chkUserActive);
            this.grpUserForm.Controls.Add(this.txtUserPhone);
            this.grpUserForm.Controls.Add(this.lblUserPhone);
            this.grpUserForm.Controls.Add(this.cboUserRole);
            this.grpUserForm.Controls.Add(this.lblUserRole);
            this.grpUserForm.Controls.Add(this.txtUserPass);
            this.grpUserForm.Controls.Add(this.lblUserPass);
            this.grpUserForm.Controls.Add(this.txtUserFullName);
            this.grpUserForm.Controls.Add(this.lblUserFullName);
            this.grpUserForm.Controls.Add(this.txtUserUsername);
            this.grpUserForm.Controls.Add(this.lblUserUsername);
            this.grpUserForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpUserForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpUserForm.Location = new System.Drawing.Point(12, 12);
            this.grpUserForm.Name = "grpUserForm";
            this.grpUserForm.Size = new System.Drawing.Size(330, 606);
            this.grpUserForm.TabIndex = 0;
            this.grpUserForm.TabStop = false;
            this.grpUserForm.Text = "Staff Account & Role Details";
            // 
            // btnClearUser
            // 
            this.btnClearUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.btnClearUser.FlatAppearance.BorderSize = 0;
            this.btnClearUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearUser.Location = new System.Drawing.Point(170, 466);
            this.btnClearUser.Name = "btnClearUser";
            this.btnClearUser.Size = new System.Drawing.Size(142, 36);
            this.btnClearUser.TabIndex = 14;
            this.btnClearUser.Text = "Clear";
            this.btnClearUser.UseVisualStyleBackColor = false;
            this.btnClearUser.Click += new System.EventHandler(this.btnClearUser_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(35)))), ((int)(((byte)(51)))));
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(18, 466);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(142, 36);
            this.btnDeleteUser.TabIndex = 13;
            this.btnDeleteUser.Text = "Delete";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnUpdateUser.FlatAppearance.BorderSize = 0;
            this.btnUpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateUser.ForeColor = System.Drawing.Color.White;
            this.btnUpdateUser.Location = new System.Drawing.Point(170, 420);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(142, 36);
            this.btnUpdateUser.TabIndex = 12;
            this.btnUpdateUser.Text = "Update";
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(18, 420);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(142, 36);
            this.btnAddUser.TabIndex = 11;
            this.btnAddUser.Text = "+ Add Staff";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // chkUserActive
            // 
            this.chkUserActive.AutoSize = true;
            this.chkUserActive.Checked = true;
            this.chkUserActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUserActive.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkUserActive.Location = new System.Drawing.Point(18, 382);
            this.chkUserActive.Name = "chkUserActive";
            this.chkUserActive.Size = new System.Drawing.Size(107, 19);
            this.chkUserActive.TabIndex = 10;
            this.chkUserActive.Text = "Account Active";
            this.chkUserActive.UseVisualStyleBackColor = true;
            // 
            // txtUserPhone
            // 
            this.txtUserPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUserPhone.Location = new System.Drawing.Point(18, 336);
            this.txtUserPhone.Name = "txtUserPhone";
            this.txtUserPhone.Size = new System.Drawing.Size(294, 24);
            this.txtUserPhone.TabIndex = 9;
            // 
            // lblUserPhone
            // 
            this.lblUserPhone.AutoSize = true;
            this.lblUserPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserPhone.Location = new System.Drawing.Point(18, 316);
            this.lblUserPhone.Name = "lblUserPhone";
            this.lblUserPhone.Size = new System.Drawing.Size(44, 15);
            this.lblUserPhone.TabIndex = 8;
            this.lblUserPhone.Text = "Phone:";
            // 
            // cboUserRole
            // 
            this.cboUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboUserRole.FormattingEnabled = true;
            this.cboUserRole.Items.AddRange(new object[] {
            "Admin",
            "Pharmacist",
            "Cashier"});
            this.cboUserRole.Location = new System.Drawing.Point(18, 276);
            this.cboUserRole.Name = "cboUserRole";
            this.cboUserRole.Size = new System.Drawing.Size(294, 25);
            this.cboUserRole.TabIndex = 7;
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserRole.Location = new System.Drawing.Point(18, 256);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(33, 15);
            this.lblUserRole.TabIndex = 6;
            this.lblUserRole.Text = "Role:";
            // 
            // txtUserPass
            // 
            this.txtUserPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUserPass.Location = new System.Drawing.Point(18, 216);
            this.txtUserPass.Name = "txtUserPass";
            this.txtUserPass.Size = new System.Drawing.Size(294, 24);
            this.txtUserPass.TabIndex = 5;
            // 
            // lblUserPass
            // 
            this.lblUserPass.AutoSize = true;
            this.lblUserPass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserPass.Location = new System.Drawing.Point(18, 196);
            this.lblUserPass.Name = "lblUserPass";
            this.lblUserPass.Size = new System.Drawing.Size(60, 15);
            this.lblUserPass.TabIndex = 4;
            this.lblUserPass.Text = "Password:";
            // 
            // txtUserFullName
            // 
            this.txtUserFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUserFullName.Location = new System.Drawing.Point(18, 156);
            this.txtUserFullName.Name = "txtUserFullName";
            this.txtUserFullName.Size = new System.Drawing.Size(294, 24);
            this.txtUserFullName.TabIndex = 3;
            // 
            // lblUserFullName
            // 
            this.lblUserFullName.AutoSize = true;
            this.lblUserFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserFullName.Location = new System.Drawing.Point(18, 136);
            this.lblUserFullName.Name = "lblUserFullName";
            this.lblUserFullName.Size = new System.Drawing.Size(64, 15);
            this.lblUserFullName.TabIndex = 2;
            this.lblUserFullName.Text = "Full Name:";
            // 
            // txtUserUsername
            // 
            this.txtUserUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUserUsername.Location = new System.Drawing.Point(18, 96);
            this.txtUserUsername.Name = "txtUserUsername";
            this.txtUserUsername.Size = new System.Drawing.Size(294, 24);
            this.txtUserUsername.TabIndex = 1;
            // 
            // lblUserUsername
            // 
            this.lblUserUsername.AutoSize = true;
            this.lblUserUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserUsername.Location = new System.Drawing.Point(18, 76);
            this.lblUserUsername.Name = "lblUserUsername";
            this.lblUserUsername.Size = new System.Drawing.Size(62, 15);
            this.lblUserUsername.TabIndex = 0;
            this.lblUserUsername.Text = "Username:";
            // 
            // dgvUsers
            // 
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Location = new System.Drawing.Point(342, 12);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Size = new System.Drawing.Size(676, 606);
            this.dgvUsers.TabIndex = 1;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);
            // 
            // UsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1030, 630);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.grpUserForm);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UsersForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Text = "Staff Accounts & Permissions";
            this.Load += new System.EventHandler(this.UsersForm_Load);
            this.grpUserForm.ResumeLayout(false);
            this.grpUserForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpUserForm;
        private System.Windows.Forms.Label lblUserUsername;
        private System.Windows.Forms.TextBox txtUserUsername;
        private System.Windows.Forms.Label lblUserFullName;
        private System.Windows.Forms.TextBox txtUserFullName;
        private System.Windows.Forms.Label lblUserPass;
        private System.Windows.Forms.TextBox txtUserPass;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.ComboBox cboUserRole;
        private System.Windows.Forms.Label lblUserPhone;
        private System.Windows.Forms.TextBox txtUserPhone;
        private System.Windows.Forms.CheckBox chkUserActive;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnClearUser;
        private System.Windows.Forms.DataGridView dgvUsers;
    }
}
