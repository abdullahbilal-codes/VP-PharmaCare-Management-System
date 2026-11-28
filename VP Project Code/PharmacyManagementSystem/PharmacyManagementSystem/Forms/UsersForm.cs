using System;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class UsersForm : Form
    {
        private readonly UserRepository _repo = new UserRepository();
        private int _selectedUserId;

        public UsersForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleGroupBox(grpUserForm, 14, UiTheme.AccentGold);
            UiTheme.StyleInputsInContainer(this);

            UiTheme.StyleButton(btnAddUser, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnUpdateUser, ButtonVariant.Info, 10);
            UiTheme.StyleButton(btnDeleteUser, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnClearUser, ButtonVariant.SecondaryDark, 10);
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvUsers);
            cboUserRole.SelectedIndex = 1;
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = _repo.GetAllUsers();
            if (dgvUsers.Columns["PasswordHash"] != null)
            {
                dgvUsers.Columns["PasswordHash"].Visible = false;
            }
        }

        private void ClearForm()
        {
            _selectedUserId = 0;
            txtUserUsername.Clear();
            txtUserFullName.Clear();
            txtUserPass.Clear();
            txtUserPhone.Clear();
            cboUserRole.SelectedIndex = 1;
            chkUserActive.Checked = true;
        }

        private User ReadInput()
        {
            if (string.IsNullOrWhiteSpace(txtUserUsername.Text) ||
                string.IsNullOrWhiteSpace(txtUserFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUserPass.Text))
            {
                MessageBox.Show("Username, Full Name, and Password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new User
            {
                UserId = _selectedUserId,
                Username = txtUserUsername.Text.Trim(),
                FullName = txtUserFullName.Text.Trim(),
                PasswordHash = txtUserPass.Text,
                Role = cboUserRole.SelectedItem != null ? cboUserRole.SelectedItem.ToString() : "Cashier",
                Phone = txtUserPhone.Text.Trim(),
                IsActive = chkUserActive.Checked
            };
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            User u = ReadInput();
            if (u == null) return;

            try
            {
                _repo.AddUser(u);
                LoadUsers();
                ClearForm();
                MessageBox.Show("Staff account created.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Select a staff account first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            User u = ReadInput();
            if (u == null) return;

            try
            {
                _repo.UpdateUser(u);
                LoadUsers();
                ClearForm();
                MessageBox.Show("Staff account updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0) return;

            if (SessionManager.CurrentUser != null && _selectedUserId == SessionManager.CurrentUser.UserId)
            {
                MessageBox.Show("You cannot delete the currently signed-in account.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete selected staff account?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _repo.DeleteUser(_selectedUserId);
                LoadUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot delete user with existing sales/purchase history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearUser_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            User u = dgvUsers.Rows[e.RowIndex].DataBoundItem as User;
            if (u == null) return;

            _selectedUserId = u.UserId;
            txtUserUsername.Text = u.Username;
            txtUserFullName.Text = u.FullName;
            txtUserPass.Text = u.PasswordHash;
            cboUserRole.SelectedItem = u.Role;
            txtUserPhone.Text = u.Phone;
            chkUserActive.Checked = u.IsActive;
        }
    }
}
