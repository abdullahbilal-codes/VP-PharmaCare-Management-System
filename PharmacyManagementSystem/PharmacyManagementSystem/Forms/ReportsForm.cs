using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;

namespace PharmacyManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly SalesRepository _salesRepo = new SalesRepository();
        private string _lastSummaryLine = string.Empty;

        public ReportsForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleCardPanel(pnlReportFilters, 12);
            UiTheme.StyleCardPanel(pnlReportSummary, 12, UiTheme.AccentGold);
            UiTheme.StyleInputsInContainer(pnlReportFilters);
            UiTheme.StyleTabControl(tabReportGrids);

            lblSumBills.ForeColor = UiTheme.TextPrimary;
            lblSumUnits.ForeColor = UiTheme.TextPrimary;
            lblSumDiscount.ForeColor = UiTheme.TextPrimary;
            lblSumRevenue.ForeColor = UiTheme.AccentGold;

            UiTheme.StyleButton(btnToday, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnThisMonth, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnGenerateReport, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnExportCsv, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnPrintReport, ButtonVariant.Info, 10);
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvSalesReport);
            UiTheme.StyleDataGridView(dgvTopMedicines);

            dtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpToDate.Value = DateTime.Today;
            LoadReport();
        }

        private void LoadReport()
        {
            DateTime from = dtpFromDate.Value.Date;
            DateTime to = dtpToDate.Value.Date;

            DataTable salesDt = _salesRepo.GetSalesReport(from, to);
            DataTable topDt = _salesRepo.GetTopSellingMedicines(from, to);

            dgvSalesReport.DataSource = salesDt;
            dgvTopMedicines.DataSource = topDt;

            int bills = salesDt.Rows.Count;
            int totalItems = 0;
            decimal totalDiscount = 0;
            decimal totalRevenue = 0;

            foreach (DataRow row in salesDt.Rows)
            {
                totalItems += Convert.ToInt32(row["ItemsSold"]);
                totalDiscount += Convert.ToDecimal(row["DiscountAmount"]);
                totalRevenue += Convert.ToDecimal(row["NetTotal"]);
            }

            lblSumBills.Text = "Total Bills: " + bills;
            lblSumUnits.Text = "Items Sold: " + totalItems;
            lblSumDiscount.Text = "Discounts: Rs. " + totalDiscount.ToString("N2");
            lblSumRevenue.Text = "Net Revenue: Rs. " + totalRevenue.ToString("N2");

            _lastSummaryLine = $"{lblSumBills.Text}  |  {lblSumUnits.Text}  |  {lblSumDiscount.Text}  |  {lblSumRevenue.Text}";
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
            LoadReport();
        }

        private void btnThisMonth_Click(object sender, EventArgs e)
        {
            dtpFromDate.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpToDate.Value = DateTime.Today;
            LoadReport();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            ReceiptPrinter.ShowSalesReportPreview(
                "Sales Revenue Report",
                dtpFromDate.Value.Date,
                dtpToDate.Value.Date,
                dgvSalesReport,
                _lastSummaryLine);
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvSalesReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = $"SalesReport_{dtpFromDate.Value:yyyyMMdd}_{dtpToDate.Value:yyyyMMdd}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                for (int c = 0; c < dgvSalesReport.Columns.Count; c++)
                {
                    if (c > 0) sb.Append(",");
                    sb.Append("\"" + dgvSalesReport.Columns[c].HeaderText.Replace("\"", "\"\"") + "\"");
                }
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvSalesReport.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int c = 0; c < dgvSalesReport.Columns.Count; c++)
                    {
                        if (c > 0) sb.Append(",");
                        string val = Convert.ToString(row.Cells[c].Value).Replace("\"", "\"\"");
                        sb.Append("\"" + val + "\"");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
