using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class PurchasesForm : Form
    {
        private readonly PurchaseRepository _purchaseRepo = new PurchaseRepository();
        private readonly MedicineRepository _medRepo = new MedicineRepository();
        private readonly SupplierRepository _supRepo = new SupplierRepository();
        private readonly BindingList<PurchaseItem> _cart = new BindingList<PurchaseItem>();

        public PurchasesForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleTabControl(tabPurchases);
            UiTheme.StyleGroupBox(grpPurchaseHeader, 14, UiTheme.AccentGold);
            UiTheme.StyleGroupBox(grpAddPurchaseItem, 14, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlPurchaseFooter, 12, UiTheme.AccentGold);
            UiTheme.StyleInputsInContainer(tabNewPurchase);

            lblPurchaseTotal.ForeColor = UiTheme.AccentGold;
            lblHistoryItems.ForeColor = UiTheme.AccentGold;

            UiTheme.StyleButton(btnAddToPurchaseCart, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnRemovePurchaseItem, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnSavePurchase, ButtonVariant.Success, 10);
        }

        private void PurchasesForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            UiTheme.StyleDataGridView(dgvPurchaseCart);
            UiTheme.StyleDataGridView(dgvPurchaseHistory);
            UiTheme.StyleDataGridView(dgvPurchaseItemsHistory);

            cboPurSupplier.DataSource = _supRepo.GetAllSuppliers();
            cboPurSupplier.DisplayMember = "CompanyName";
            cboPurSupplier.ValueMember = "SupplierId";

            cboPurMedicine.DataSource = _medRepo.GetAllMedicines();
            cboPurMedicine.DisplayMember = "MedicineName";
            cboPurMedicine.ValueMember = "MedicineId";

            dtpPurExpiry.Value = DateTime.Today.AddMonths(12);
            txtPurInvoice.Text = "SUP-" + DateTime.Now.ToString("yyyyMMdd-HHmm");

            dgvPurchaseCart.DataSource = _cart;
            ConfigureCartColumns();
            LoadHistory();
        }

        private void ConfigureCartColumns()
        {
            if (dgvPurchaseCart.Columns["PurchaseItemId"] != null) dgvPurchaseCart.Columns["PurchaseItemId"].Visible = false;
            if (dgvPurchaseCart.Columns["PurchaseId"] != null) dgvPurchaseCart.Columns["PurchaseId"].Visible = false;
            if (dgvPurchaseCart.Columns["MedicineId"] != null) dgvPurchaseCart.Columns["MedicineId"].Visible = false;
        }

        private void cboPurMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Medicine med = cboPurMedicine.SelectedItem as Medicine;
            if (med != null)
            {
                numPurSellPrice.Value = med.UnitPrice;
                if (numPurCost.Value == 0 && med.UnitPrice > 0)
                {
                    numPurCost.Value = Math.Round(med.UnitPrice * 0.80m, 2);
                }
            }
        }

        private void btnAddToPurchaseCart_Click(object sender, EventArgs e)
        {
            Medicine med = cboPurMedicine.SelectedItem as Medicine;
            if (med == null)
            {
                MessageBox.Show("Select a medicine.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPurBatch.Text))
            {
                MessageBox.Show("Batch Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpPurExpiry.Value.Date <= DateTime.Today)
            {
                MessageBox.Show("Expiry date must be in the future.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cart.Add(new PurchaseItem
            {
                MedicineId = med.MedicineId,
                MedicineName = med.MedicineName,
                BatchNumber = txtPurBatch.Text.Trim(),
                ExpiryDate = dtpPurExpiry.Value.Date,
                Quantity = (int)numPurQty.Value,
                UnitCost = numPurCost.Value,
                SellingPrice = numPurSellPrice.Value
            });

            txtPurBatch.Clear();
            UpdateTotal();
        }

        private void btnRemovePurchaseItem_Click(object sender, EventArgs e)
        {
            if (dgvPurchaseCart.CurrentRow == null) return;
            PurchaseItem item = dgvPurchaseCart.CurrentRow.DataBoundItem as PurchaseItem;
            if (item != null)
            {
                _cart.Remove(item);
                UpdateTotal();
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (PurchaseItem item in _cart)
            {
                total += item.LineTotal;
            }
            lblPurchaseTotal.Text = "Total: Rs. " + total.ToString("N2");
        }

        private void btnSavePurchase_Click(object sender, EventArgs e)
        {
            if (cboPurSupplier.SelectedValue == null)
            {
                MessageBox.Show("Select a supplier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPurInvoice.Text))
            {
                MessageBox.Show("Enter Supplier Invoice Number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cart.Count == 0)
            {
                MessageBox.Show("Add at least one medicine batch to the purchase.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            List<PurchaseItem> items = new List<PurchaseItem>();
            foreach (PurchaseItem item in _cart)
            {
                total += item.LineTotal;
                items.Add(item);
            }

            Purchase purchase = new Purchase
            {
                SupplierId = (int)cboPurSupplier.SelectedValue,
                InvoiceNumber = txtPurInvoice.Text.Trim(),
                PurchaseDate = dtpPurDate.Value,
                TotalAmount = total,
                CreatedByUserId = SessionManager.CurrentUser != null ? SessionManager.CurrentUser.UserId : (int?)null,
                Notes = txtPurNotes.Text.Trim(),
                Items = items
            };

            try
            {
                _purchaseRepo.RecordPurchase(purchase);
                _cart.Clear();
                UpdateTotal();
                txtPurInvoice.Text = "SUP-" + DateTime.Now.ToString("yyyyMMdd-HHmm");
                txtPurNotes.Clear();
                LoadHistory();
                MessageBox.Show("Purchase recorded and batch inventory automatically updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording purchase: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            dgvPurchaseHistory.DataSource = _purchaseRepo.GetPurchaseHistory();
            if (dgvPurchaseHistory.Rows.Count > 0)
            {
                int firstId = Convert.ToInt32(dgvPurchaseHistory.Rows[0].Cells["PurchaseId"].Value);
                dgvPurchaseItemsHistory.DataSource = _purchaseRepo.GetPurchaseItems(firstId);
            }
        }

        private void dgvPurchaseHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object idObj = dgvPurchaseHistory.Rows[e.RowIndex].Cells["PurchaseId"].Value;
            if (idObj != null && idObj != DBNull.Value)
            {
                dgvPurchaseItemsHistory.DataSource = _purchaseRepo.GetPurchaseItems(Convert.ToInt32(idObj));
            }
        }
    }
}
