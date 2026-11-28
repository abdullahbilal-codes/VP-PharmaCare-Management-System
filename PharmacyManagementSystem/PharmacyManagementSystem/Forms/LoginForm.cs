using System;
using System.Drawing;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private bool _dbReady;

        public LoginForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            UiTheme.ApplyFormChrome(this);
            UiTheme.EnableDoubleBuffering(pnlBrand);
            UiTheme.EnableDoubleBuffering(pnlLoginCard);

            pnlBrand.BackColor = UiTheme.BgSidebar;
            pnlLoginCard.BackColor = UiTheme.BgCanvas;

            UiTheme.StyleRxLogoControl(lblRxBadge, 20);
            lblBrandTitle.UseMnemonic = false;
            lblBrandSubtitle.UseMnemonic = false;

            UiTheme.StyleCardPanel(pnlAuthBox, 14);
            UiTheme.StyleInputsInContainer(pnlAuthBox);
            UiTheme.StyleButton(btnLogin, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnExit, ButtonVariant.SecondaryDark, 10);

            pnlBrand.Paint += (s, e) =>
            {
                using (Pen divider = new Pen(UiTheme.BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(divider, pnlBrand.Width - 1, 0, pnlBrand.Width - 1, pnlBrand.Height);
                }
            };
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            InitializeDatabase();
            txtUsername.Focus();
        }

        private void InitializeDatabase()
        {
            string status;
            _dbReady = DatabaseInitializer.EnsureDatabaseReady(out status);
            if (_dbReady)
            {
                lblDbStatus.Text = status;
                lblDbStatus.ForeColor = UiTheme.AccentGreenBright;
            }
            else
            {
                lblDbStatus.Text = "SQL Server not connected. Click Database Settings.";
                lblDbStatus.ForeColor = UiTheme.AccentRedBright;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!_dbReady)
            {
                InitializeDatabase();
                if (!_dbReady)
                {
                    MessageBox.Show(
                        "Cannot connect to SQL Server.\nPlease click 'Database Settings' to configure your SQL Server instance (e.g., (localdb)\\MSSQLLocalDB or .\\SQLEXPRESS).",
                        "Database Connection Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = _userRepo.Authenticate(username, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid username or password, or account is inactive.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                SessionManager.CurrentUser = user;
                Hide();
                using (MainDashboardForm dashboard = new MainDashboardForm())
                {
                    dashboard.ShowDialog();
                }

                SessionManager.CurrentUser = null;
                txtPassword.Clear();
                Show();
                txtUsername.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lnkDbConfig_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (DbConfigForm cfg = new DbConfigForm())
            {
                if (cfg.ShowDialog(this) == DialogResult.OK)
                {
                    InitializeDatabase();
                }
            }
        }
    }
}
