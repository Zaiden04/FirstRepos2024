using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Category management: add, update, delete (Admin only), search.
    /// A category can be selected in the ListBox on the left or in the grid;
    /// its medicines are then listed in the bottom grid.
    /// The form only handles the screen; all SQL is in CategoryRepository / MedicineRepository.
    /// </summary>
    public partial class CategoriesForm : Form
    {
        // Id of the category shown in the Details box. 0 = no category selected.
        private int selectedCategoryId = 0;

        // True while the list or grid is being filled or synchronised, so their
        // selection events do nothing.
        private bool loading = false;

        public CategoriesForm()
        {
            InitializeComponent();
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Only an administrator may delete (the handler checks it again).
                btnDelete.Visible = Session.IsAdmin;

                cboUsageFilter.SelectedIndex = 0;   // "All categories"

                LoadCategories();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the categories form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // ListBox and grids
        // ------------------------------------------------------------------

        // Fills the ListBox (all categories) and the grid (search result with medicine counts).
        private void LoadCategories()
        {
            loading = true;
            try
            {
                // ListBox: bound to the lookup, shows the name and keeps the id as value.
                lstCategories.DisplayMember = "CategoryName";
                lstCategories.ValueMember = "CategoryID";
                lstCategories.DataSource = CategoryRepository.GetLookup();
                lstCategories.ClearSelected();

                // Grid: search by text in SQL, then the "Show" filter on the count column.
                DataTable categories = CategoryRepository.Search(txtSearch.Text);
                if (cboUsageFilter.SelectedIndex == 1)
                {
                    categories.DefaultView.RowFilter = "Medicines > 0";
                }
                else if (cboUsageFilter.SelectedIndex == 2)
                {
                    categories.DefaultView.RowFilter = "Medicines = 0";
                }
                dgvCategories.DataSource = categories;

                UiHelper.HideColumn(dgvCategories, "CategoryID");
                dgvCategories.ClearSelection();
                lblCount.Text = categories.DefaultView.Count + " record(s)";
            }
            finally
            {
                loading = false;
            }
        }

        // A category was clicked in the ListBox.
        private void lstCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                if (lstCategories.SelectedValue is int)
                {
                    ShowCategory((int)lstCategories.SelectedValue);
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected category");
            }
        }

        // A category was selected in the grid.
        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvCategories, "CategoryID");
                if (id != 0)
                {
                    ShowCategory(id);
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected category");
            }
        }

        // Reads the category from the database, shows it in the inputs and lists its medicines.
        private void ShowCategory(int categoryId)
        {
            Category category = CategoryRepository.GetById(categoryId);
            if (category == null)
            {
                UiHelper.ShowWarning("This category no longer exists. The list will be refreshed.");
                LoadCategories();
                ClearInputs();
                return;
            }

            selectedCategoryId = category.CategoryID;
            txtCategoryName.Text = category.CategoryName;
            txtDescription.Text = category.Description ?? "";

            // The medicines of this category (the supplier name comes from a JOIN).
            DataTable medicines = MedicineRepository.GetByCategory(category.CategoryID);
            dgvMedicines.DataSource = medicines;
            UiHelper.HideColumn(dgvMedicines, "MedicineID");
            UiHelper.FormatColumn(dgvMedicines, "Price", "N2");
            UiHelper.FormatColumn(dgvMedicines, "Expiry Date", "yyyy-MM-dd");
            dgvMedicines.ClearSelection();

            lblMedicineCount.Text = "Medicines in this category: " + medicines.Rows.Count;
            lblMedicines.Text = "Medicines in category " + category.CategoryName;

            btnUpdate.Enabled = true;
            btnDelete.Enabled = Session.IsAdmin;

            SelectInListAndGrid(category.CategoryID);
        }

        // Highlights the same category in the ListBox and in the grid,
        // whichever of the two the user clicked.
        private void SelectInListAndGrid(int categoryId)
        {
            loading = true;
            try
            {
                lstCategories.SelectedValue = categoryId;

                dgvCategories.ClearSelection();
                foreach (DataGridViewRow row in dgvCategories.Rows)
                {
                    if (Convert.ToInt32(row.Cells["CategoryID"].Value) == categoryId)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            finally
            {
                loading = false;
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ClearInputs()
        {
            selectedCategoryId = 0;

            txtCategoryName.Clear();
            txtDescription.Clear();
            lblMedicineCount.Text = "No category selected.";
            lblMedicines.Text = "Medicines in the selected category";
            dgvMedicines.DataSource = null;

            // Update and Delete need a selected category.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            loading = true;
            try
            {
                lstCategories.ClearSelected();
                dgvCategories.ClearSelection();
            }
            finally
            {
                loading = false;
            }

            txtCategoryName.Focus();
        }

        // Checks the inputs. Returns the category to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        private Category ReadInputs()
        {
            if (!Validator.Required(txtCategoryName, "Category name")) return null;
            if (!Validator.MaxLength(txtCategoryName, "Category name", 50)) return null;
            if (!Validator.MaxLength(txtDescription, "Description", 200)) return null;

            Category category = new Category();
            category.CategoryID = selectedCategoryId;
            category.CategoryName = txtCategoryName.Text.Trim();
            category.Description = txtDescription.Text.Trim();
            return category;
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Category category = ReadInputs();
                if (category == null)
                {
                    return;
                }

                // A second category with the same name raises a unique-constraint
                // error, which HandleException explains to the user.
                CategoryRepository.Insert(category);

                LoadCategories();
                ClearInputs();
                UiHelper.ShowInfo("Category " + category.CategoryName + " was added.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the category");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCategoryId == 0)
                {
                    UiHelper.ShowWarning("Please select a category in the list first.");
                    return;
                }

                Category category = ReadInputs();
                if (category == null)
                {
                    return;
                }

                int rows = CategoryRepository.Update(category);

                LoadCategories();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The category was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Category " + category.CategoryName + " was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the category");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();     // a hidden button is not the only protection

                if (selectedCategoryId == 0)
                {
                    UiHelper.ShowWarning("Please select a category in the list first.");
                    return;
                }

                string name = txtCategoryName.Text.Trim();
                if (!UiHelper.Confirm("Delete category " + name + "?\n\nThis cannot be undone."))
                {
                    return;
                }

                CategoryRepository.Delete(selectedCategoryId);

                LoadCategories();
                ClearInputs();
                UiHelper.ShowInfo("Category " + name + " was deleted.");
            }
            catch (SqlException ex)
            {
                if (Db.IsForeignKeyViolation(ex))
                {
                    // Error 547: medicines still belong to this category (foreign key FK_Medicines_Categories).
                    UiHelper.ShowWarning("This category cannot be deleted because medicines still belong to it.\n\n"
                        + "Move those medicines to another category (Medicines form) or delete them first.");
                }
                else
                {
                    UiHelper.HandleException(ex, "deleting the category");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the category");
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
                LoadCategories();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "searching categories");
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
                cboUsageFilter.SelectedIndex = 0;

                LoadCategories();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "resetting the search");
            }
        }
    }
}
