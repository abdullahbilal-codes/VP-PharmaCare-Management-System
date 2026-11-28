using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Helpers;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Forms
{
    public partial class MedicinesForm : Form
    {
        private readonly MedicineRepository _repo = new MedicineRepository();
        private int _selectedMedId;
        private int _selectedCatId;

        public MedicinesForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
        }

        private void ApplyVisualTheme()
        {
            BackColor = UiTheme.BgCanvas;
            ForeColor = UiTheme.TextPrimary;
            UiTheme.EnableDoubleBuffering(this);
            UiTheme.StyleTabControl(tabMedicines);
            UiTheme.StyleGroupBox(grpMedForm, 14, UiTheme.AccentGold);
            UiTheme.StyleGroupBox(grpCategoryForm, 14, UiTheme.AccentGold);
            UiTheme.StyleCardPanel(pnlMedSearch, 12);
            UiTheme.StyleInputsInContainer(tabPageMeds);
            UiTheme.StyleInputsInContainer(tabPageCategories);

            UiTheme.StyleButton(btnAddMed, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnUpdateMed, ButtonVariant.Info, 10);
            UiTheme.StyleButton(btnDeleteMed, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnClearMed, ButtonVariant.SecondaryDark, 10);
            UiTheme.StyleButton(btnSearchMed, ButtonVariant.PrimaryGold, 10);

            UiTheme.StyleButton(btnAddCat, ButtonVariant.Success, 10);
            UiTheme.StyleButton(btnUpdateCat, ButtonVariant.Info, 10);
            UiTheme.StyleButton(btnDeleteCat, ButtonVariant.Danger, 10);
            UiTheme.StyleButton(btnClearCat, ButtonVariant.SecondaryDark, 10);
        }

        private void MedicinesForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            UiTheme.StyleDataGridView(dgvMedicines);
            UiTheme.StyleDataGridView(dgvCategories);

            if (SessionManager.IsCashier)
            {
                grpMedForm.Enabled = false;
                grpCategoryForm.Enabled = false;
            }

            LoadCategories();
            LoadMedicines();
        }

        private void LoadCategories()
        {
            List<Category> cats = _repo.GetAllCategories();
            dgvCategories.DataSource = cats;

            cboMedCategory.DataSource = new List<Category>(cats);
            cboMedCategory.DisplayMember = "CategoryName";
            cboMedCategory.ValueMember = "CategoryId";

            List<Category> filterCats = new List<Category> { new Category { CategoryId = 0, CategoryName = "All Categories" } };
            filterCats.AddRange(cats);
            cboFilterCategory.DataSource = filterCats;
            cboFilterCategory.DisplayMember = "CategoryName";
            cboFilterCategory.ValueMember = "CategoryId";
        }

        private void LoadMedicines()
        {
            int? catFilter = null;
            if (cboFilterCategory.SelectedValue is int val && val > 0)
            {
                catFilter = val;
            }

            List<Medicine> meds = _repo.GetAllMedicines(txtSearchMed.Text, catFilter);
            dgvMedicines.DataSource = meds;
            if (dgvMedicines.Columns["CategoryId"] != null) dgvMedicines.Columns["CategoryId"].Visible = false;
            if (dgvMedicines.Columns["Description"] != null) dgvMedicines.Columns["Description"].Visible = false;
        }

        private void ClearMedForm()
        {
            _selectedMedId = 0;
            txtMedicineName.Clear();
            txtGenericName.Clear();
            txtManufacturer.Clear();
            txtMedDescription.Clear();
            numUnitPrice.Value = 0;
            numReorderLevel.Value = 20;
            if (cboMedCategory.Items.Count > 0) cboMedCategory.SelectedIndex = 0;
        }

        private Medicine ReadMedInput()
        {
            if (string.IsNullOrWhiteSpace(txtMedicineName.Text))
            {
                MessageBox.Show("Medicine Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (cboMedCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new Medicine
            {
                MedicineId = _selectedMedId,
                MedicineName = txtMedicineName.Text.Trim(),
                GenericName = txtGenericName.Text.Trim(),
                CategoryId = (int)cboMedCategory.SelectedValue,
                Manufacturer = txtManufacturer.Text.Trim(),
                UnitPrice = numUnitPrice.Value,
                ReorderLevel = (int)numReorderLevel.Value,
                Description = txtMedDescription.Text.Trim()
            };
        }

        private void btnAddMed_Click(object sender, EventArgs e)
        {
            Medicine med = ReadMedInput();
            if (med == null) return;

            try
            {
                _repo.AddMedicine(med);
                LoadMedicines();
                ClearMedForm();
                MessageBox.Show("Medicine added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateMed_Click(object sender, EventArgs e)
        {
            if (_selectedMedId <= 0)
            {
                MessageBox.Show("Select a medicine from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Medicine med = ReadMedInput();
            if (med == null) return;

            try
            {
                _repo.UpdateMedicine(med);
                LoadMedicines();
                ClearMedForm();
                MessageBox.Show("Medicine updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating medicine: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteMed_Click(object sender, EventArgs e)
        {
            if (_selectedMedId <= 0)
            {
                MessageBox.Show("Select a medicine to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete selected medicine?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _repo.DeleteMedicine(_selectedMedId);
                LoadMedicines();
                ClearMedForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot delete medicine (it may have batch or sales history): " + ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearMed_Click(object sender, EventArgs e)
        {
            ClearMedForm();
        }

        private void dgvMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Medicine med = dgvMedicines.Rows[e.RowIndex].DataBoundItem as Medicine;
            if (med == null) return;

            _selectedMedId = med.MedicineId;
            txtMedicineName.Text = med.MedicineName;
            txtGenericName.Text = med.GenericName;
            cboMedCategory.SelectedValue = med.CategoryId;
            txtManufacturer.Text = med.Manufacturer;
            numUnitPrice.Value = med.UnitPrice;
            numReorderLevel.Value = med.ReorderLevel;
            txtMedDescription.Text = med.Description;
        }

        private void btnSearchMed_Click(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void txtSearchMed_TextChanged(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void ClearCatForm()
        {
            _selectedCatId = 0;
            txtCatName.Clear();
            txtCatDesc.Clear();
        }

        private void btnAddCat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCatName.Text))
            {
                MessageBox.Show("Category Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repo.AddCategory(txtCatName.Text, txtCatDesc.Text);
                LoadCategories();
                ClearCatForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateCat_Click(object sender, EventArgs e)
        {
            if (_selectedCatId <= 0 || string.IsNullOrWhiteSpace(txtCatName.Text))
            {
                MessageBox.Show("Select a category and provide a name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repo.UpdateCategory(_selectedCatId, txtCatName.Text, txtCatDesc.Text);
                LoadCategories();
                LoadMedicines();
                ClearCatForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCat_Click(object sender, EventArgs e)
        {
            if (_selectedCatId <= 0) return;

            if (MessageBox.Show("Delete selected category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _repo.DeleteCategory(_selectedCatId);
                LoadCategories();
                ClearCatForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot delete category in use: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearCat_Click(object sender, EventArgs e)
        {
            ClearCatForm();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Category cat = dgvCategories.Rows[e.RowIndex].DataBoundItem as Category;
            if (cat == null) return;

            _selectedCatId = cat.CategoryId;
            txtCatName.Text = cat.CategoryName;
            txtCatDesc.Text = cat.Description;
        }
    }
}
