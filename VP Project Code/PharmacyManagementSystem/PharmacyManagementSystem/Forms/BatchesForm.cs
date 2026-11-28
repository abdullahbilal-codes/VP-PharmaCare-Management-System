using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class BatchesForm : Form
    {
        private readonly MedicineRepository _medRepo = new MedicineRepository();
        private readonly SupplierRepository _supRepo = new SupplierRepository();
        private int _selectedBatchId;

        public BatchesForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleGroupBox(grpBatchForm, 14, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlFilter, 12);
            UiTheme.StyleInputsInContainer(grpBatchForm);
            UiTheme.StyleInputsInContainer(pnlFilter);
            UiTheme.StyleButton(btnSaveBatch, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnClearBatch, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnRefreshBatches, ButtonVariant.SecondaryDark, 10);
        }

        private void BatchesForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvBatches);

            if (SessionManager.IsCashier)
            {
                grpBatchForm.Enabled = false;
            }

            cboMedicine.DataSource = _medRepo.GetAllMedicines();
            cboMedicine.DisplayMember = "MedicineName";
            cboMedicine.ValueMember = "MedicineId";

            cboSupplier.DataSource = _supRepo.GetAllSuppliers();
            cboSupplier.DisplayMember = "CompanyName";
            cboSupplier.ValueMember = "SupplierId";

            cboFilterStatus.SelectedIndex = 0;
            dtpExpiry.Value = DateTime.Today.AddMonths(12);
            LoadBatches();
        }

        private void LoadBatches()
        {
            string filter = cboFilterStatus.SelectedItem != null ? cboFilterStatus.SelectedItem.ToString() : "All";
            List<MedicineBatch> list = _medRepo.GetBatches(filter, txtSearchBatch.Text);
            dgvBatches.DataSource = list;

            if (dgvBatches.Columns["MedicineId"] != null) dgvBatches.Columns["MedicineId"].Visible = false;
            if (dgvBatches.Columns["SupplierId"] != null) dgvBatches.Columns["SupplierId"].Visible = false;
        }

        private void ClearForm()
        {
            _selectedBatchId = 0;
            txtBatchNumber.Clear();
            dtpExpiry.Value = DateTime.Today.AddMonths(12);
            numBatchQty.Value = 0;
            numPurchasePrice.Value = 0;
            numSellPrice.Value = 0;
        }

        private void btnSaveBatch_Click(object sender, EventArgs e)
        {
            if (cboMedicine.SelectedValue == null || string.IsNullOrWhiteSpace(txtBatchNumber.Text))
            {
                MessageBox.Show("Medicine and Batch Number are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MedicineBatch batch = new MedicineBatch
            {
                BatchId = _selectedBatchId,
                MedicineId = (int)cboMedicine.SelectedValue,
                SupplierId = cboSupplier.SelectedValue as int?,
                BatchNumber = txtBatchNumber.Text.Trim(),
                ExpiryDate = dtpExpiry.Value.Date,
                Quantity = (int)numBatchQty.Value,
                PurchasePrice = numPurchasePrice.Value,
                SellingPrice = numSellPrice.Value
            };

            try
            {
                _medRepo.AddOrUpdateBatch(batch);
                LoadBatches();
                ClearForm();
                MessageBox.Show("Batch saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving batch: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearBatch_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvBatches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MedicineBatch b = dgvBatches.Rows[e.RowIndex].DataBoundItem as MedicineBatch;
            if (b == null) return;

            _selectedBatchId = b.BatchId;
            cboMedicine.SelectedValue = b.MedicineId;
            if (b.SupplierId.HasValue) cboSupplier.SelectedValue = b.SupplierId.Value;
            txtBatchNumber.Text = b.BatchNumber;
            dtpExpiry.Value = b.ExpiryDate;
            numBatchQty.Value = b.Quantity;
            numPurchasePrice.Value = b.PurchasePrice;
            numSellPrice.Value = b.SellingPrice;
        }

        private void dgvBatches_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            MedicineBatch b = dgvBatches.Rows[e.RowIndex].DataBoundItem as MedicineBatch;
            if (b == null) return;

            if (b.IsExpired)
            {
                dgvBatches.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(56, 22, 26);
                dgvBatches.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(252, 165, 165);
            }
            else if (b.IsNearExpiry(30))
            {
                dgvBatches.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(52, 42, 16);
                dgvBatches.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(253, 224, 71);
            }
        }

        private void txtSearchBatch_TextChanged(object sender, EventArgs e)
        {
            LoadBatches();
        }

        private void cboFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBatches();
        }

        private void btnRefreshBatches_Click(object sender, EventArgs e)
        {
            LoadBatches();
        }
    }
}
