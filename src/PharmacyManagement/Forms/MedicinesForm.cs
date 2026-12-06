using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Medicine management: add, update, delete (Admin only), search and filter.
    /// The form only handles the screen; all SQL is in MedicineRepository and
    /// the picture files are handled by MedicineImageStore.
    /// </summary>
    public partial class MedicinesForm : Form
    {
        // "Expiring within 60 days" filter.
        private const int ExpiringSoonDays = 60;

        // Largest price that fits in the UnitPrice column, DECIMAL(10,2).
        private const decimal MaxUnitPrice = 99999999.99m;

        // Row colours of the grid (the same colours as the two legend labels).
        private static readonly Color ExpiredColor = Color.FromArgb(255, 205, 210);     // light red
        private static readonly Color LowStockColor = Color.FromArgb(255, 249, 196);    // light yellow

        // Id of the medicine shown in the Details box. 0 = no row selected.
        private int selectedMedicineId = 0;

        // Stock of that medicine at the moment it was loaded. Update only saves when
        // the database still has this value (see MedicineRepository.Update).
        private int loadedStock = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        // Picture of the selected medicine as stored in the database (file name in the Images folder), or null.
        private string savedImageFile = null;

        // Full path of a picture chosen with Browse that is not saved yet, or null.
        private string newImagePath = null;

        // True after "Remove image" was clicked: Update then saves the medicine without a picture.
        private bool imageRemoved = false;

        public MedicinesForm()
        {
            InitializeComponent();
        }

        private void MedicinesForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Only an administrator may delete (the handler checks it again).
                btnDelete.Visible = Session.IsAdmin;

                cboDosageForm.Items.AddRange(Medicine.DosageForms);
                LoadLookups();

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the medicines form");
                Close();
            }
        }

        private void MedicinesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            SetPicture(null);   // frees the memory of the picture
        }

        // Fills the category and supplier ComboBoxes from the database.
        private void LoadLookups()
        {
            // Details: the category of the medicine.
            DataTable categories = CategoryRepository.GetLookup();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
            cboCategory.DataSource = categories;

            // Search: the same list with "All categories" (id 0) as first item.
            DataTable categoryFilter = categories.Copy();
            DataRow allRow = categoryFilter.NewRow();
            allRow["CategoryID"] = 0;
            allRow["CategoryName"] = "All categories";
            categoryFilter.Rows.InsertAt(allRow, 0);
            cboCategoryFilter.DisplayMember = "CategoryName";
            cboCategoryFilter.ValueMember = "CategoryID";
            cboCategoryFilter.DataSource = categoryFilter;
            cboCategoryFilter.SelectedIndex = 0;

            // Details: the supplier of the medicine.
            cboSupplier.DisplayMember = "SupplierName";
            cboSupplier.ValueMember = "SupplierID";
            cboSupplier.DataSource = SupplierRepository.GetLookupWithInactive();
        }

        // ------------------------------------------------------------------
        // Grid
        // ------------------------------------------------------------------

        // Fills the grid using the current search text and filters.
        private void LoadGrid()
        {
            loadingGrid = true;
            try
            {
                // Category: id 0 is "All categories" = no filter.
                int? categoryId = null;
                if (cboCategoryFilter.SelectedValue is int && (int)cboCategoryFilter.SelectedValue > 0)
                {
                    categoryId = (int)cboCategoryFilter.SelectedValue;
                }

                StockFilter stockFilter = StockFilter.All;
                if (rbLowStock.Checked)
                {
                    stockFilter = StockFilter.LowStock;
                }
                else if (rbOutOfStock.Checked)
                {
                    stockFilter = StockFilter.OutOfStock;
                }

                ExpiryFilter expiryFilter = chkExpiringSoon.Checked ? ExpiryFilter.ExpiringWithinDays : ExpiryFilter.All;

                DataTable medicines = MedicineRepository.Search(txtSearch.Text, categoryId, null,
                    stockFilter, expiryFilter, ExpiringSoonDays, chkActiveOnly.Checked, chkPrescriptionOnly.Checked);
                dgvMedicines.DataSource = medicines;

                UiHelper.HideColumn(dgvMedicines, "MedicineID");
                UiHelper.HideColumn(dgvMedicines, "Reorder Level");     // still used for the row colour
                UiHelper.FormatColumn(dgvMedicines, "Price", "N2");
                UiHelper.FormatColumn(dgvMedicines, "Expiry Date", "yyyy-MM-dd");

                dgvMedicines.ClearSelection();
                lblCount.Text = medicines.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // Runs every time the grid has been (re)filled or sorted: colours the rows.
        // Expired = light red, low stock = light yellow.
        private void dgvMedicines_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvMedicines.Rows)
                {
                    DateTime expiryDate = Convert.ToDateTime(row.Cells["Expiry Date"].Value);
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);
                    int reorderLevel = Convert.ToInt32(row.Cells["Reorder Level"].Value);

                    if (expiryDate.Date < DateTime.Today)
                    {
                        row.DefaultCellStyle.BackColor = ExpiredColor;
                    }
                    else if (stock <= reorderLevel)
                    {
                        row.DefaultCellStyle.BackColor = LowStockColor;
                    }
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "colouring the medicine list");
            }
        }

        // A row was selected: read the medicine from the database and show it in the inputs.
        private void dgvMedicines_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvMedicines, "MedicineID");
                if (id == 0)
                {
                    return;
                }

                Medicine medicine = MedicineRepository.GetById(id);
                if (medicine == null)
                {
                    UiHelper.ShowWarning("This medicine no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowMedicine(medicine);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected medicine");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowMedicine(Medicine medicine)
        {
            selectedMedicineId = medicine.MedicineID;
            loadedStock = medicine.QuantityInStock;

            txtMedicineName.Text = medicine.MedicineName;
            txtGenericName.Text = medicine.GenericName ?? "";
            cboCategory.SelectedValue = medicine.CategoryID;
            cboSupplier.SelectedValue = medicine.SupplierID;

            // A dosage form that is not in the standard list is added so it can still be shown.
            if (!cboDosageForm.Items.Contains(medicine.DosageForm))
            {
                cboDosageForm.Items.Add(medicine.DosageForm);
            }
            cboDosageForm.SelectedItem = medicine.DosageForm;

            txtStrength.Text = medicine.Strength;
            txtUnitPrice.Text = medicine.UnitPrice.ToString("0.00");
            nudQuantity.Value = Math.Min(medicine.QuantityInStock, nudQuantity.Maximum);
            nudReorderLevel.Value = Math.Min(medicine.ReorderLevel, nudReorderLevel.Maximum);
            dtpExpiry.Value = medicine.ExpiryDate;
            chkRequiresPrescription.Checked = medicine.RequiresPrescription;
            chkActive.Checked = medicine.IsActive;

            // Picture: a missing or damaged file simply shows no picture.
            savedImageFile = medicine.ImagePath;
            newImagePath = null;
            imageRemoved = false;
            SetPicture(MedicineImageStore.Load(savedImageFile));

            btnUpdate.Enabled = true;
            btnDelete.Enabled = Session.IsAdmin;
        }

        private void ClearInputs()
        {
            selectedMedicineId = 0;

            txtMedicineName.Clear();
            txtGenericName.Clear();
            cboCategory.SelectedIndex = -1;
            cboSupplier.SelectedIndex = -1;
            cboDosageForm.SelectedIndex = -1;
            txtStrength.Clear();
            txtUnitPrice.Clear();
            nudQuantity.Value = 0;
            nudReorderLevel.Value = 10;
            dtpExpiry.Value = DateTime.Today.AddYears(1);
            chkRequiresPrescription.Checked = false;
            chkActive.Checked = true;

            savedImageFile = null;
            newImagePath = null;
            imageRemoved = false;
            SetPicture(null);

            // Update and Delete need a selected row.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            dgvMedicines.ClearSelection();
            txtMedicineName.Focus();
        }

        // Shows a picture (or none) in the PictureBox and frees the previous one.
        private void SetPicture(Image image)
        {
            Image previous = picMedicine.Image;
            picMedicine.Image = image;
            if (previous != null)
            {
                previous.Dispose();
            }
        }

        // Checks the inputs. Returns the medicine to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        // The picture is not handled here; see PrepareImage.
        private Medicine ReadInputs()
        {
            decimal unitPrice;

            if (!Validator.Required(txtMedicineName, "Medicine name")) return null;
            if (!Validator.MaxLength(txtMedicineName, "Medicine name", 100)) return null;
            if (!Validator.MaxLength(txtGenericName, "Generic name", 100)) return null;
            if (!Validator.Selected(cboCategory, "Category")) return null;
            if (!Validator.Selected(cboSupplier, "Supplier")) return null;
            if (!Validator.Selected(cboDosageForm, "Dosage form")) return null;
            if (!Validator.Required(txtStrength, "Strength")) return null;
            if (!Validator.MaxLength(txtStrength, "Strength", 30)) return null;
            if (!Validator.NonNegativeDecimal(txtUnitPrice, "Unit price", out unitPrice)) return null;
            if (unitPrice > MaxUnitPrice)
            {
                Validator.Fail(txtUnitPrice, "The unit price is too large.");
                return null;
            }
            if (decimal.Round(unitPrice, 2) != unitPrice)
            {
                Validator.Fail(txtUnitPrice, "The unit price can have at most 2 decimals.");
                return null;
            }

            // The two NumericUpDown controls only accept whole numbers from 0 up,
            // and the DateTimePicker always contains a date, so these cannot be wrong or empty.
            Medicine medicine = new Medicine();
            medicine.MedicineID = selectedMedicineId;
            medicine.MedicineName = txtMedicineName.Text.Trim();
            medicine.GenericName = txtGenericName.Text.Trim();
            medicine.CategoryID = (int)cboCategory.SelectedValue;
            medicine.SupplierID = (int)cboSupplier.SelectedValue;
            medicine.DosageForm = cboDosageForm.Text;
            medicine.Strength = txtStrength.Text.Trim();
            medicine.UnitPrice = unitPrice;
            medicine.QuantityInStock = (int)nudQuantity.Value;
            medicine.ReorderLevel = (int)nudReorderLevel.Value;
            medicine.ExpiryDate = dtpExpiry.Value.Date;
            medicine.RequiresPrescription = chkRequiresPrescription.Checked;
            medicine.IsActive = chkActive.Checked;
            return medicine;
        }

        // ------------------------------------------------------------------
        // Picture buttons
        // ------------------------------------------------------------------

        // Lets the user choose a picture. It is only shown here; the file is
        // copied into the Images folder when Add or Update is clicked.
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Choose a picture of the medicine";
                    dialog.Filter = MedicineImageStore.DialogFilter;

                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    string problem = MedicineImageStore.CheckFile(dialog.FileName);
                    if (problem != null)
                    {
                        UiHelper.ShowWarning(problem);
                        return;
                    }

                    newImagePath = dialog.FileName;
                    imageRemoved = false;
                    SetPicture(MedicineImageStore.LoadFromFile(newImagePath));
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "choosing the picture");
            }
        }

        // Takes the picture away. For an existing medicine this is saved with Update.
        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            try
            {
                newImagePath = null;
                imageRemoved = true;
                SetPicture(null);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "removing the picture");
            }
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // File name of a picture copied for this medicine; removed again when the insert fails.
            string copiedImage = null;
            try
            {
                Medicine medicine = ReadInputs();
                if (medicine == null)
                {
                    return;
                }

                if (medicine.IsExpired && !UiHelper.Confirm(
                    "The expiry date " + medicine.ExpiryDate.ToString("yyyy-MM-dd") + " is in the past.\n\n"
                    + "Add this medicine anyway?"))
                {
                    dtpExpiry.Focus();
                    return;
                }

                // The new medicine always gets its OWN copy of the picture: a newly chosen
                // file, or a copy of the picture still shown from the selected medicine.
                if (newImagePath != null)
                {
                    copiedImage = MedicineImageStore.Save(newImagePath);
                }
                else if (!imageRemoved && MedicineImageStore.Exists(savedImageFile))
                {
                    copiedImage = MedicineImageStore.Save(MedicineImageStore.GetFullPath(savedImageFile));
                }
                medicine.ImagePath = copiedImage;

                // A duplicate name + strength + dosage form raises a unique-constraint
                // error, which HandleException explains to the user.
                MedicineRepository.Insert(medicine);
                copiedImage = null;     // the picture now belongs to the saved medicine

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Medicine " + medicine.DisplayName + " was added.");
            }
            catch (Exception ex)
            {
                MedicineImageStore.Delete(copiedImage);
                UiHelper.HandleException(ex, "adding the medicine");
            }
        }

        // Refreshes the grid and empties the inputs after a refused update.
        private void ReloadAfterConflict()
        {
            try
            {
                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "reloading the medicines");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // File name of a newly copied picture; removed again when the update fails.
            string copiedImage = null;
            try
            {
                if (selectedMedicineId == 0)
                {
                    UiHelper.ShowWarning("Please select a medicine in the list first.");
                    return;
                }

                Medicine medicine = ReadInputs();
                if (medicine == null)
                {
                    return;
                }

                // Picture: a newly chosen file, no picture (Remove image), or unchanged.
                string oldImage = savedImageFile;
                if (newImagePath != null)
                {
                    copiedImage = MedicineImageStore.Save(newImagePath);
                    medicine.ImagePath = copiedImage;
                }
                else if (imageRemoved)
                {
                    medicine.ImagePath = null;
                }
                else
                {
                    // Unchanged - also when the file is missing on this PC, so the link is not lost.
                    medicine.ImagePath = oldImage;
                }

                // Saved only when no sale changed the stock since the record was loaded.
                int rows = MedicineRepository.Update(medicine, loadedStock);

                if (rows == 0)
                {
                    MedicineImageStore.Delete(copiedImage);
                }
                else if (oldImage != medicine.ImagePath)
                {
                    MedicineImageStore.Delete(oldImage);    // the old picture file is no longer used
                }
                copiedImage = null;

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The medicine was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Medicine " + medicine.DisplayName + " was updated.");
                }
            }
            catch (BusinessRuleException ex)
            {
                // The stock was changed by somebody else: show why and load the current values.
                MedicineImageStore.Delete(copiedImage);
                UiHelper.ShowWarning(ex.Message);
                ReloadAfterConflict();
            }
            catch (Exception ex)
            {
                MedicineImageStore.Delete(copiedImage);
                UiHelper.HandleException(ex, "updating the medicine");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();     // a hidden button is not the only protection

                if (selectedMedicineId == 0)
                {
                    UiHelper.ShowWarning("Please select a medicine in the list first.");
                    return;
                }

                string name = (txtMedicineName.Text + " " + txtStrength.Text).Trim();
                if (!UiHelper.Confirm("Delete medicine " + name + "?\n\nThis cannot be undone."))
                {
                    return;
                }

                string imageFile = savedImageFile;
                MedicineRepository.Delete(selectedMedicineId);
                MedicineImageStore.Delete(imageFile);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Medicine " + name + " was deleted.");
            }
            catch (SqlException ex)
            {
                if (Db.IsForeignKeyViolation(ex))
                {
                    // Error 547: the medicine appears in sales (foreign key FK_SaleItems_Medicines).
                    UiHelper.ShowWarning("This medicine cannot be deleted because it appears in sales.\n\n"
                        + "To stop selling it, untick \"Active\" and click Update instead. "
                        + "The sales history then stays complete.");
                }
                else
                {
                    UiHelper.HandleException(ex, "deleting the medicine");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the medicine");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "clearing the form");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "searching medicines");
            }
        }

        // Pressing Enter in the search box does the same as clicking Search.
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // no "ding" sound
                btnSearch.PerformClick();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
                cboCategoryFilter.SelectedIndex = 0;
                rbStockAll.Checked = true;
                chkExpiringSoon.Checked = false;
                chkActiveOnly.Checked = false;
                chkPrescriptionOnly.Checked = false;

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "resetting the search");
            }
        }
    }
}
