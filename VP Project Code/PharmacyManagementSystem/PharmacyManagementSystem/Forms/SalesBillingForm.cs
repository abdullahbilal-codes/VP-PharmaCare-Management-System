using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class SalesBillingForm : Form
    {
        private readonly SalesRepository _salesRepo = new SalesRepository();
        private readonly MedicineRepository _medRepo = new MedicineRepository();
        private readonly BindingList<SaleItem> _cart = new BindingList<SaleItem>();

        public SalesBillingForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleTabControl(tabSales);
            UiTheme.StyleGroupBox(grpCustomer, 14, UiTheme.AccentGold);
            UiTheme.StyleGroupBox(grpAddSaleItem, 14, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlBillSummary, 12, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlInvoiceActions, 12);
            UiTheme.StyleInputsInContainer(tabPos);

            lblMedStockInfo.ForeColor = UiTheme.AccentSky;
            lblFefoNote.ForeColor = UiTheme.TextSecondary;
            lblSubtotalVal.ForeColor = UiTheme.TextPrimary;
            lblDiscountVal.ForeColor = UiTheme.TextSecondary;
            lblNetTotalVal.ForeColor = UiTheme.AccentGold;

            UiTheme.StyleButton(btnAddSaleItem, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnRemoveSaleItem, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnClearSale, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnCompleteSale, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnReprintReceipt, ButtonVariant.PrimaryGold, 10);
            UiTheme.StyleButton(btnRefreshInvoices, ButtonVariant.SecondaryDark, 10);
        }

        private void SalesBillingForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            UiTheme.StyleDataGridView(dgvSaleCart);
            UiTheme.StyleDataGridView(dgvPastInvoices);

            cboPaymentMethod.SelectedIndex = 0;
            dgvSaleCart.DataSource = _cart;
            ConfigureCartColumns();

            RefreshMedicineList();
            txtReceiptNo.Text = _salesRepo.GenerateReceiptNumber();
            LoadPastInvoices();
        }

        private void ConfigureCartColumns()
        {
            if (dgvSaleCart.Columns["SaleItemId"] != null) dgvSaleCart.Columns["SaleItemId"].Visible = false;
            if (dgvSaleCart.Columns["SaleId"] != null) dgvSaleCart.Columns["SaleId"].Visible = false;
            if (dgvSaleCart.Columns["MedicineId"] != null) dgvSaleCart.Columns["MedicineId"].Visible = false;
            if (dgvSaleCart.Columns["BatchId"] != null) dgvSaleCart.Columns["BatchId"].Visible = false;
        }

        private void RefreshMedicineList()
        {
            cboSaleMedicine.DataSource = _medRepo.GetAllMedicines();
            cboSaleMedicine.DisplayMember = "MedicineName";
            cboSaleMedicine.ValueMember = "MedicineId";
        }

        private void cboSaleMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Medicine med = cboSaleMedicine.SelectedItem as Medicine;
            if (med != null)
            {
                int alreadyInCart = GetCartQtyForMedicine(med.MedicineId);
                int remaining = Math.Max(0, med.AvailableStock - alreadyInCart);
                lblMedStockInfo.Text = $"Available (Non-Expired): {remaining}  |  Unit Price: Rs. {med.UnitPrice:N2}";
            }
        }

        private int GetCartQtyForMedicine(int medicineId)
        {
            int qty = 0;
            foreach (SaleItem item in _cart)
            {
                if (item.MedicineId == medicineId) qty += item.Quantity;
            }
            return qty;
        }

        private void btnAddSaleItem_Click(object sender, EventArgs e)
        {
            Medicine med = cboSaleMedicine.SelectedItem as Medicine;
            if (med == null) return;

            int requested = (int)numSaleQty.Value;
            int alreadyInCart = GetCartQtyForMedicine(med.MedicineId);

            try
            {
                // Allocate total needed (existing cart + new) via FEFO so batch splits are exact
                int totalNeeded = alreadyInCart + requested;
                List<SaleItem> allocated = _salesRepo.AllocateFefoBatches(med.MedicineId, med.MedicineName, totalNeeded, med.UnitPrice);

                for (int i = _cart.Count - 1; i >= 0; i--)
                {
                    if (_cart[i].MedicineId == med.MedicineId)
                    {
                        _cart.RemoveAt(i);
                    }
                }

                foreach (SaleItem item in allocated)
                {
                    _cart.Add(item);
                }

                UpdateTotals();
                cboSaleMedicine_SelectedIndexChanged(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stock Allocation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveSaleItem_Click(object sender, EventArgs e)
        {
            if (dgvSaleCart.CurrentRow == null) return;
            SaleItem item = dgvSaleCart.CurrentRow.DataBoundItem as SaleItem;
            if (item != null)
            {
                _cart.Remove(item);
                UpdateTotals();
                cboSaleMedicine_SelectedIndexChanged(null, EventArgs.Empty);
            }
        }

        private void btnClearSale_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            numDiscountPct.Value = 0;
            txtCustName.Text = "Walk-in Customer";
            txtCustPhone.Clear();
            UpdateTotals();
            cboSaleMedicine_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void numDiscountPct_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subtotal = 0;
            foreach (SaleItem item in _cart)
            {
                subtotal += item.LineTotal;
            }

            decimal discPct = numDiscountPct.Value;
            decimal discAmt = Math.Round(subtotal * (discPct / 100m), 2);
            decimal netTotal = subtotal - discAmt;

            lblSubtotalVal.Text = "Subtotal: Rs. " + subtotal.ToString("N2");
            lblDiscountVal.Text = $"Discount ({discPct:0.##}%): Rs. {discAmt:N2}";
            lblNetTotalVal.Text = "Net Total: Rs. " + netTotal.ToString("N2");
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Please add at least one medicine to the bill.", "Empty Bill", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0;
            List<SaleItem> items = new List<SaleItem>();
            foreach (SaleItem item in _cart)
            {
                subtotal += item.LineTotal;
                items.Add(item);
            }

            decimal discPct = numDiscountPct.Value;
            decimal discAmt = Math.Round(subtotal * (discPct / 100m), 2);
            decimal netTotal = subtotal - discAmt;

            Sale sale = new Sale
            {
                ReceiptNumber = _salesRepo.GenerateReceiptNumber(),
                CustomerName = string.IsNullOrWhiteSpace(txtCustName.Text) ? "Walk-in Customer" : txtCustName.Text.Trim(),
                CustomerPhone = txtCustPhone.Text.Trim(),
                SaleDate = DateTime.Now,
                Subtotal = subtotal,
                DiscountPercent = discPct,
                DiscountAmount = discAmt,
                NetTotal = netTotal,
                PaymentMethod = cboPaymentMethod.SelectedItem != null ? cboPaymentMethod.SelectedItem.ToString() : "Cash",
                SoldByUserId = SessionManager.CurrentUser != null ? SessionManager.CurrentUser.UserId : (int?)null,
                SoldByName = SessionManager.CurrentUser != null ? SessionManager.CurrentUser.FullName : "Staff",
                Items = items
            };

            try
            {
                _salesRepo.CompleteSale(sale);
                MessageBox.Show($"Sale completed! Receipt #{sale.ReceiptNumber}\nNet Total: Rs. {sale.NetTotal:N2}", "Sale Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ReceiptPrinter.ShowPrintPreview(sale);

                _cart.Clear();
                numDiscountPct.Value = 0;
                txtCustName.Text = "Walk-in Customer";
                txtCustPhone.Clear();
                UpdateTotals();
                RefreshMedicineList();
                txtReceiptNo.Text = _salesRepo.GenerateReceiptNumber();
                LoadPastInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error completing sale: " + ex.Message, "Sale Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPastInvoices()
        {
            dgvPastInvoices.DataSource = _salesRepo.GetSalesReport(DateTime.Today.AddDays(-30), DateTime.Today);
        }

        private void btnRefreshInvoices_Click(object sender, EventArgs e)
        {
            LoadPastInvoices();
        }

        private void btnReprintReceipt_Click(object sender, EventArgs e)
        {
            if (dgvPastInvoices.CurrentRow == null)
            {
                MessageBox.Show("Select an invoice from the table.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int saleId = Convert.ToInt32(dgvPastInvoices.CurrentRow.Cells["SaleId"].Value);
            Sale sale = _salesRepo.GetSaleWithItems(saleId);
            if (sale != null)
            {
                ReceiptPrinter.ShowPrintPreview(sale);
            }
        }
    }
}
