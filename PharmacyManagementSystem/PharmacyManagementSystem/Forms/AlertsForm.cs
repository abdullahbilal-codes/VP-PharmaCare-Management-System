using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;

namespace PharmacyManagementSystem.Forms
{
    public partial class AlertsForm : Form
    {
        private readonly MedicineRepository _repo = new MedicineRepository();

        public AlertsForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleCardPanel(pnlAlertHeader, 12, UiTheme.AccentGold);
            UiTheme.StyleInputsInContainer(pnlAlertHeader);
            UiTheme.StyleButton(btnRefreshAlerts, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleTabControl(tabAlerts);
            lblAlertCounts.ForeColor = UiTheme.AccentGold;
        }

        private void AlertsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvLowStock);
            UiTheme.StyleDataGridView(dgvNearExpiry);
            UiTheme.StyleDataGridView(dgvExpired);
            LoadAllAlerts();
        }

        private void LoadAllAlerts()
        {
            int days = (int)numNearDays.Value;
            DataTable lowDt = _repo.GetLowStockMedicines();
            DataTable nearDt = _repo.GetNearExpiryBatches(days);
            DataTable expDt = _repo.GetExpiredBatches();

            dgvLowStock.DataSource = lowDt;
            dgvNearExpiry.DataSource = nearDt;
            dgvExpired.DataSource = expDt;

            foreach (DataGridViewRow r in dgvLowStock.Rows)
            {
                r.DefaultCellStyle.BackColor = Color.FromArgb(46, 33, 18);
                r.DefaultCellStyle.ForeColor = Color.FromArgb(253, 186, 116);
            }
            foreach (DataGridViewRow r in dgvNearExpiry.Rows)
            {
                r.DefaultCellStyle.BackColor = Color.FromArgb(52, 42, 16);
                r.DefaultCellStyle.ForeColor = Color.FromArgb(253, 224, 71);
            }
            foreach (DataGridViewRow r in dgvExpired.Rows)
            {
                r.DefaultCellStyle.BackColor = Color.FromArgb(56, 22, 26);
                r.DefaultCellStyle.ForeColor = Color.FromArgb(252, 165, 165);
            }

            lblAlertCounts.Text = $"Low Stock: {lowDt.Rows.Count}   |   Near-Expiry ({days}d): {nearDt.Rows.Count}   |   Expired: {expDt.Rows.Count}";
        }

        private void btnRefreshAlerts_Click(object sender, EventArgs e)
        {
            LoadAllAlerts();
        }

        private void numNearDays_ValueChanged(object sender, EventArgs e)
        {
            LoadAllAlerts();
        }
    }
}
