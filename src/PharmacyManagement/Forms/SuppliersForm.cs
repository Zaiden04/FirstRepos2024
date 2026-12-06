using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Supplier management: add, update, delete (Admin only), search, and the
    /// list of medicines delivered by the selected supplier.
    /// The form only handles the screen; all SQL is in SupplierRepository.
    /// </summary>
    public partial class SuppliersForm : Form
    {
        // Id of the supplier shown in the Details box. 0 = no row selected.
        private int selectedSupplierId = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        public SuppliersForm()
        {
            InitializeComponent();
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Regular users can add and update, but only an administrator can delete.
                btnDelete.Visible = Session.IsAdmin;
                lblRoleHint.Text = Session.IsAdmin ? "" : "Only an administrator can delete suppliers.";

                cboFilter.SelectedIndex = 0;        // "All suppliers"

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the suppliers form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // Grid and medicine list
        // ------------------------------------------------------------------

        // Translates the "Show" ComboBox into the filter of the repository:
        // null = all, true = only with medicines, false = only without.
        private bool? SelectedFilter()
        {
            switch (cboFilter.SelectedIndex)
            {
                case 1: return true;
                case 2: return false;
                default: return null;
            }
        }

        // Fills the grid using the current search text and filter.
        private void LoadGrid()
        {
            loadingGrid = true;
            try
            {
                DataTable suppliers = SupplierRepository.Search(txtSearch.Text, chkActiveOnly.Checked, SelectedFilter());
                dgvSuppliers.DataSource = suppliers;

                UiHelper.HideColumn(dgvSuppliers, "SupplierID");

                dgvSuppliers.ClearSelection();
                lblCount.Text = suppliers.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // Fills the ListBox with the medicines of one supplier (JOIN over Medicines and Categories).
        private void LoadMedicines(int supplierId)
        {
            DataTable medicines = SupplierRepository.GetMedicines(supplierId);

            lstMedicines.Items.Clear();
            foreach (DataRow row in medicines.Rows)
            {
                // e.g. "Panadol 500 mg  -  Pain Relief  -  120 in stock"
                string line = row["Medicine"] + " " + row["Strength"]
                    + "  -  " + row["Category"]
                    + "  -  " + row["In Stock"] + " in stock";
                if (!(bool)row["Active"])
                {
                    line += "  (inactive)";
                }
                lstMedicines.Items.Add(line);
            }

            if (medicines.Rows.Count == 0)
            {
                lblMedicineCount.Text = "This supplier has no medicines yet.";
            }
            else
            {
                lblMedicineCount.Text = medicines.Rows.Count + " medicine(s)";
            }
        }

        private void ClearMedicines()
        {
            lstMedicines.Items.Clear();
            lblMedicineCount.Text = "Select a supplier to see the medicines.";
        }

        // A row was selected: read the supplier from the database and show it in the inputs.
        private void dgvSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvSuppliers, "SupplierID");
                if (id == 0)
                {
                    return;
                }

                Supplier supplier = SupplierRepository.GetById(id);
                if (supplier == null)
                {
                    UiHelper.ShowWarning("This supplier no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowSupplier(supplier);
                LoadMedicines(supplier.SupplierID);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected supplier");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowSupplier(Supplier supplier)
        {
            selectedSupplierId = supplier.SupplierID;

            txtSupplierName.Text = supplier.SupplierName;
            txtContactName.Text = supplier.ContactName ?? "";
            txtPhone.Text = supplier.Phone;
            txtEmail.Text = supplier.Email ?? "";
            txtAddress.Text = supplier.Address ?? "";
            chkActive.Checked = supplier.IsActive;

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearInputs()
        {
            selectedSupplierId = 0;

            txtSupplierName.Clear();
            txtContactName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            chkActive.Checked = true;

            // Update and Delete need a selected row.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            ClearMedicines();
            dgvSuppliers.ClearSelection();
            txtSupplierName.Focus();
        }

        // Checks the inputs. Returns the supplier to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        // supplierId is 0 for a new supplier, or the id of the supplier being updated.
        private Supplier ReadInputs(int supplierId)
        {
            if (!Validator.Required(txtSupplierName, "Supplier name")) return null;
            if (!Validator.MaxLength(txtSupplierName, "Supplier name", 100)) return null;
            if (!Validator.MaxLength(txtContactName, "Contact person", 100)) return null;
            if (!Validator.Phone(txtPhone, "Phone", true)) return null;
            if (!Validator.MaxLength(txtPhone, "Phone", 20)) return null;
            if (!Validator.OptionalEmail(txtEmail, "E-mail")) return null;
            if (!Validator.MaxLength(txtEmail, "E-mail", 100)) return null;
            if (!Validator.MaxLength(txtAddress, "Address", 200)) return null;

            // The supplier name must be unique. Checking here gives a clearer message;
            // the UNIQUE constraint in the database is still the final protection.
            if (SupplierRepository.NameExists(txtSupplierName.Text, supplierId))
            {
                Validator.Fail(txtSupplierName, "A supplier named \"" + txtSupplierName.Text.Trim() + "\" already exists.");
                return null;
            }

            Supplier supplier = new Supplier();
            supplier.SupplierID = supplierId;
            supplier.SupplierName = txtSupplierName.Text.Trim();
            supplier.ContactName = txtContactName.Text.Trim();
            supplier.Phone = txtPhone.Text.Trim();
            supplier.Email = txtEmail.Text.Trim();
            supplier.Address = txtAddress.Text.Trim();
            supplier.IsActive = chkActive.Checked;
            return supplier;
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Add always creates a new supplier (id 0), even when a row is selected.
                Supplier supplier = ReadInputs(0);
                if (supplier == null)
                {
                    return;
                }

                SupplierRepository.Insert(supplier);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Supplier " + supplier.SupplierName + " was added.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the supplier");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSupplierId == 0)
                {
                    UiHelper.ShowWarning("Please select a supplier in the list first.");
                    return;
                }

                Supplier supplier = ReadInputs(selectedSupplierId);
                if (supplier == null)
                {
                    return;
                }

                int rows = SupplierRepository.Update(supplier);

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The supplier was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Supplier " + supplier.SupplierName + " was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the supplier");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // The button is hidden for regular users, but the rule is checked here as well.
                Session.RequireAdmin();

                if (selectedSupplierId == 0)
                {
                    UiHelper.ShowWarning("Please select a supplier in the list first.");
                    return;
                }

                string name = txtSupplierName.Text.Trim();
                if (!UiHelper.Confirm("Delete supplier " + name + "?\n\nThis cannot be undone."))
                {
                    return;
                }

                SupplierRepository.Delete(selectedSupplierId);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Supplier " + name + " was deleted.");
            }
            catch (SqlException ex) when (Db.IsForeignKeyViolation(ex))
            {
                // Error 547: medicines still point to this supplier.
                UiHelper.ShowWarning("This supplier cannot be deleted because medicines are linked to it "
                    + "(see the list on the left).\n\n"
                    + "To stop using the supplier, untick \"Active\" and click Update instead.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the supplier");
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
                UiHelper.HandleException(ex, "searching suppliers");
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
                chkActiveOnly.Checked = false;
                cboFilter.SelectedIndex = 0;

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
