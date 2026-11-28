using System;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class SuppliersForm : Form
    {
        private readonly SupplierRepository _repo = new SupplierRepository();
        private int _selectedSupplierId;

        public SuppliersForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleGroupBox(grpSupplier, 14, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlSupSearch, 12);
            UiTheme.StyleInputsInContainer(this);

            UiTheme.StyleButton(btnAddSupplier, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnUpdateSupplier, ButtonVariant.Info, 10);
            UiTheme.StyleButton(btnDeleteSupplier, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnClearSupplier, ButtonVariant.SecondaryDark, 10);
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvSuppliers);
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = _repo.GetAllSuppliers(txtSearchSupplier.Text);
        }

        private void ClearForm()
        {
            _selectedSupplierId = 0;
            txtCompanyName.Clear();
            txtContactPerson.Clear();
            txtSupPhone.Clear();
            txtSupEmail.Clear();
            txtSupAddress.Clear();
            chkSupActive.Checked = true;
        }

        private Supplier ReadInput()
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text) || string.IsNullOrWhiteSpace(txtSupPhone.Text))
            {
                MessageBox.Show("Company Name and Phone are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new Supplier
            {
                SupplierId = _selectedSupplierId,
                CompanyName = txtCompanyName.Text.Trim(),
                ContactPerson = txtContactPerson.Text.Trim(),
                Phone = txtSupPhone.Text.Trim(),
                Email = txtSupEmail.Text.Trim(),
                Address = txtSupAddress.Text.Trim(),
                IsActive = chkSupActive.Checked
            };
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            Supplier sup = ReadInput();
            if (sup == null) return;

            try
            {
                _repo.AddSupplier(sup);
                LoadSuppliers();
                ClearForm();
                MessageBox.Show("Supplier added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId <= 0)
            {
                MessageBox.Show("Select a supplier first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Supplier sup = ReadInput();
            if (sup == null) return;

            try
            {
                _repo.UpdateSupplier(sup);
                LoadSuppliers();
                ClearForm();
                MessageBox.Show("Supplier updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating supplier: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId <= 0) return;

            if (MessageBox.Show("Delete selected supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _repo.DeleteSupplier(_selectedSupplierId);
                LoadSuppliers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot delete supplier with existing purchase/batch records: " + ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearSupplier_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Supplier sup = dgvSuppliers.Rows[e.RowIndex].DataBoundItem as Supplier;
            if (sup == null) return;

            _selectedSupplierId = sup.SupplierId;
            txtCompanyName.Text = sup.CompanyName;
            txtContactPerson.Text = sup.ContactPerson;
            txtSupPhone.Text = sup.Phone;
            txtSupEmail.Text = sup.Email;
            txtSupAddress.Text = sup.Address;
            chkSupActive.Checked = sup.IsActive;
        }

        private void txtSearchSupplier_TextChanged(object sender, EventArgs e)
        {
            LoadSuppliers();
        }
    }
}
