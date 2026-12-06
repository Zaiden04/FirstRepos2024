using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Customer management: add, update, delete (Admin only), search, and the
    /// purchase history of the selected customer.
    /// The form only handles the screen; all SQL is in CustomerRepository.
    /// </summary>
    public partial class CustomersForm : Form
    {
        // Id of the customer shown in the Details box. 0 = no row selected.
        private int selectedCustomerId = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        public CustomersForm()
        {
            InitializeComponent();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Regular users can add and update, but only an administrator can delete.
                btnDelete.Visible = Session.IsAdmin;
                lblRoleHint.Text = Session.IsAdmin ? "" : "Only an administrator can delete customers.";

                cboFilter.SelectedIndex = 0;        // "All customers"

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the customers form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // Grids
        // ------------------------------------------------------------------

        // Translates the "Show" ComboBox into the filter of the repository:
        // null = all, true = only with purchases, false = only without.
        private bool? SelectedFilter()
        {
            switch (cboFilter.SelectedIndex)
            {
                case 1: return true;
                case 2: return false;
                default: return null;
            }
        }

        // Fills the customer grid using the current search text and filter.
        private void LoadGrid()
        {
            loadingGrid = true;
            try
            {
                DataTable customers = CustomerRepository.Search(txtSearch.Text, chkActiveOnly.Checked, SelectedFilter());
                dgvCustomers.DataSource = customers;

                UiHelper.HideColumn(dgvCustomers, "CustomerID");
                UiHelper.FormatColumn(dgvCustomers, "Date of Birth", "yyyy-MM-dd");

                dgvCustomers.ClearSelection();
                lblCount.Text = customers.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // Shows what the customer bought (JOIN over Sales, SaleItems and Medicines).
        private void LoadHistory(int customerId)
        {
            DataTable history = CustomerRepository.GetPurchaseHistory(customerId);
            dgvHistory.DataSource = history;

            dgvHistory.Columns["SaleID"].HeaderText = "Sale No.";
            UiHelper.FormatColumn(dgvHistory, "Sale Date", "yyyy-MM-dd HH:mm");
            UiHelper.FormatColumn(dgvHistory, "Unit Price", "N2");
            UiHelper.FormatColumn(dgvHistory, "Line Total", "N2");
            dgvHistory.ClearSelection();

            // Add up the line totals for the label under the grid.
            decimal total = 0;
            foreach (DataRow row in history.Rows)
            {
                total += (decimal)row["Line Total"];
            }

            if (history.Rows.Count == 0)
            {
                lblHistoryTotal.Text = "This customer has not bought anything yet.";
            }
            else
            {
                lblHistoryTotal.Text = history.Rows.Count + " item(s) bought, total " + total.ToString("N2");
            }
        }

        private void ClearHistory()
        {
            dgvHistory.DataSource = null;
            lblHistoryTotal.Text = "Select a customer to see the purchases.";
        }

        // A row was selected: read the customer from the database and show it in the inputs.
        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvCustomers, "CustomerID");
                if (id == 0)
                {
                    return;
                }

                Customer customer = CustomerRepository.GetById(id);
                if (customer == null)
                {
                    UiHelper.ShowWarning("This customer no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowCustomer(customer);
                LoadHistory(customer.CustomerID);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected customer");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowCustomer(Customer customer)
        {
            selectedCustomerId = customer.CustomerID;

            txtFirstName.Text = customer.FirstName;
            txtLastName.Text = customer.LastName;
            txtPhone.Text = customer.Phone;
            txtEmail.Text = customer.Email ?? "";
            txtAddress.Text = customer.Address ?? "";
            chkActive.Checked = customer.IsActive;

            // The date of birth is optional: the tick box of the date picker says if there is one.
            // Set the value first, because setting a value also ticks the box.
            if (customer.DateOfBirth.HasValue)
            {
                dtpDateOfBirth.Value = customer.DateOfBirth.Value;
                dtpDateOfBirth.Checked = true;
            }
            else
            {
                dtpDateOfBirth.Value = DateTime.Today;
                dtpDateOfBirth.Checked = false;
            }

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearInputs()
        {
            selectedCustomerId = 0;

            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            dtpDateOfBirth.Value = DateTime.Today;
            dtpDateOfBirth.Checked = false;
            chkActive.Checked = true;

            // Update and Delete need a selected row.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            ClearHistory();
            dgvCustomers.ClearSelection();
            txtFirstName.Focus();
        }

        // Checks the inputs. Returns the customer to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        private Customer ReadInputs()
        {
            if (!Validator.Required(txtFirstName, "First name")) return null;
            if (!Validator.MaxLength(txtFirstName, "First name", 50)) return null;
            if (!Validator.Required(txtLastName, "Last name")) return null;
            if (!Validator.MaxLength(txtLastName, "Last name", 50)) return null;
            if (!Validator.Phone(txtPhone, "Phone", true)) return null;
            if (!Validator.MaxLength(txtPhone, "Phone", 20)) return null;
            if (!Validator.OptionalEmail(txtEmail, "E-mail")) return null;
            if (!Validator.MaxLength(txtEmail, "E-mail", 100)) return null;
            if (!Validator.MaxLength(txtAddress, "Address", 200)) return null;
            if (dtpDateOfBirth.Checked && dtpDateOfBirth.Value.Date > DateTime.Today)
            {
                Validator.Fail(dtpDateOfBirth, "The date of birth cannot be in the future.");
                return null;
            }

            Customer customer = new Customer();
            customer.CustomerID = selectedCustomerId;
            customer.FirstName = txtFirstName.Text.Trim();
            customer.LastName = txtLastName.Text.Trim();
            customer.Phone = txtPhone.Text.Trim();
            customer.Email = txtEmail.Text.Trim();
            customer.Address = txtAddress.Text.Trim();
            customer.DateOfBirth = dtpDateOfBirth.Checked ? dtpDateOfBirth.Value.Date : (DateTime?)null;
            customer.IsActive = chkActive.Checked;
            return customer;
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Customer customer = ReadInputs();
                if (customer == null)
                {
                    return;
                }

                CustomerRepository.Insert(customer);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Customer " + customer.FullName + " was added.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the customer");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedCustomerId == 0)
                {
                    UiHelper.ShowWarning("Please select a customer in the list first.");
                    return;
                }

                Customer customer = ReadInputs();
                if (customer == null)
                {
                    return;
                }

                int rows = CustomerRepository.Update(customer);

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The customer was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Customer " + customer.FullName + " was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the customer");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // The button is hidden for regular users, but the rule is checked here as well.
                Session.RequireAdmin();

                if (selectedCustomerId == 0)
                {
                    UiHelper.ShowWarning("Please select a customer in the list first.");
                    return;
                }

                string name = (txtFirstName.Text + " " + txtLastName.Text).Trim();
                if (!UiHelper.Confirm("Delete customer " + name + "?\n\nThis cannot be undone."))
                {
                    return;
                }

                CustomerRepository.Delete(selectedCustomerId);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Customer " + name + " was deleted.");
            }
            catch (SqlException ex) when (Db.IsForeignKeyViolation(ex))
            {
                // Error 547: sales or prescriptions still point to this customer.
                UiHelper.ShowWarning("This customer cannot be deleted because sales or prescriptions are "
                    + "recorded for him or her.\n\n"
                    + "To stop using the customer, untick \"Active\" and click Update instead.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the customer");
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
                UiHelper.HandleException(ex, "searching customers");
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
