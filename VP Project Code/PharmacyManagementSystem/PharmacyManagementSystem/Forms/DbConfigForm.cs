using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;

namespace PharmacyManagementSystem.Forms
{
    public partial class DbConfigForm : Form
    {
        public DbConfigForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            UiTheme.ApplyFormChrome(this);
            UiTheme.StyleInputsInContainer(this);
            UiTheme.StyleButton(btnTest, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnSave, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnCancel, ButtonVariant.SecondaryDark, 10);

            foreach (Control ctrl in new Control[] { cboServer, txtDatabase, txtSqlUser, txtSqlPass })
            {
                ctrl.Enter += (s, e) => Invalidate();
                ctrl.Leave += (s, e) => Invalidate();
            }

            Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (Control ctrl in new Control[] { cboServer, txtDatabase, txtSqlUser, txtSqlPass })
                {
                    Rectangle r = ctrl.Bounds;
                    RectangleF frame = new RectangleF(r.X - 1.5f, r.Y - 1.5f, r.Width + 2f, r.Height + 2f);
                    Color ring = ctrl.Focused ? UiTheme.AccentGold : UiTheme.BorderSubtle;
                    using (GraphicsPath path = UiTheme.CreateRoundedRectPathF(frame, 6f))
                    using (Pen pen = new Pen(ring, ctrl.Focused ? 1.5f : 1f))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };
        }

        private void DbConfigForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(DatabaseHelper.ConnectionString);
            cboServer.Text = builder.DataSource;
            txtDatabase.Text = string.IsNullOrWhiteSpace(builder.InitialCatalog) ? "PharmacyManagementDB" : builder.InitialCatalog;
            chkWindowsAuth.Checked = builder.IntegratedSecurity;
            txtSqlUser.Text = builder.UserID;
            txtSqlPass.Text = builder.Password;
        }

        private void chkWindowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            bool useSql = !chkWindowsAuth.Checked;
            txtSqlUser.Enabled = useSql;
            txtSqlPass.Enabled = useSql;
        }

        private string BuildConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = cboServer.Text.Trim(),
                InitialCatalog = string.IsNullOrWhiteSpace(txtDatabase.Text) ? "PharmacyManagementDB" : txtDatabase.Text.Trim(),
                IntegratedSecurity = chkWindowsAuth.Checked,
                ConnectTimeout = 10
            };

            if (!chkWindowsAuth.Checked)
            {
                builder.UserID = txtSqlUser.Text.Trim();
                builder.Password = txtSqlPass.Text;
            }

            return builder.ConnectionString;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string cs = BuildConnectionString();
            string err;
            if (DatabaseHelper.TestConnection(cs, out err))
            {
                MessageBox.Show("SQL Server connection successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Connection failed:\n" + err, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string cs = BuildConnectionString();
            string err;
            if (!DatabaseHelper.TestConnection(cs, out err))
            {
                MessageBox.Show("Connection failed:\n" + err, "Cannot Save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DatabaseHelper.ConnectionString = cs;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
