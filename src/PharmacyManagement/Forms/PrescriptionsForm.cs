using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Prescription management: add, update, delete (Admin only) and search by
    /// text, customer and date range. The customer name in the grid comes from a JOIN.
    /// The form only handles the screen; all SQL is in PrescriptionRepository.
    /// </summary>
    public partial class PrescriptionsForm : Form
    {
        // Id of the prescription shown in the Details box. 0 = no row selected.
        private int selectedPrescriptionId = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        // True when the customer list of the Details box contains an inactive customer
        // (added to be able to show an old prescription).
        private bool customerListHasInactive = false;

        public PrescriptionsForm()
        {
            InitializeComponent();
        }

        private void PrescriptionsForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Regular users can add and update, but only an administrator can delete.
                btnDelete.Visible = Session.IsAdmin;
                lblRoleHint.Text = Session.IsAdmin ? "" : "Only an administrator can delete prescriptions.";

                LoadCustomerList(0);
                LoadCustomerFilter();
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
                dtpTo.Value = DateTime.Today;

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the prescriptions form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // ComboBoxes
        // ------------------------------------------------------------------

        // Customer list of the Details box: the active customers, plus one extra
        // customer (by id) when an old prescription of an inactive customer is shown.
        private void LoadCustomerList(int includeCustomerId)
        {
            cboCustomer.DisplayMember = "DisplayText";
            cboCustomer.ValueMember = "CustomerID";
            cboCustomer.DataSource = CustomerRepository.GetLookup(includeCustomerId);
            cboCustomer.SelectedIndex = -1;

            customerListHasInactive = includeCustomerId != 0;
        }

        // Customer filter of the Search box: "All customers" followed by the active customers.
        private void LoadCustomerFilter()
        {
            DataTable customers = CustomerRepository.GetLookup();

            DataRow allRow = customers.NewRow();
            allRow["CustomerID"] = 0;               // 0 = no filter
            allRow["FullName"] = "All customers";
            allRow["DisplayText"] = "All customers";
            customers.Rows.InsertAt(allRow, 0);

            cboCustomerFilter.DisplayMember = "DisplayText";
            cboCustomerFilter.ValueMember = "CustomerID";
            cboCustomerFilter.DataSource = customers;
            cboCustomerFilter.SelectedIndex = 0;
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
                // Customer filter: the first item ("All customers") means no filter.
                int? customerId = null;
                if (cboCustomerFilter.SelectedIndex > 0)
                {
                    customerId = (int)cboCustomerFilter.SelectedValue;
                }

                // Date filter: only used when the CheckBox is ticked.
                DateTime? fromDate = null;
                DateTime? toDate = null;
                if (chkDateRange.Checked)
                {
                    fromDate = dtpFrom.Value.Date;
                    toDate = dtpTo.Value.Date;
                }

                DataTable prescriptions = PrescriptionRepository.Search(txtSearch.Text, customerId, fromDate, toDate);
                dgvPrescriptions.DataSource = prescriptions;

                UiHelper.HideColumn(dgvPrescriptions, "PrescriptionID");
                UiHelper.FormatColumn(dgvPrescriptions, "Date", "yyyy-MM-dd");

                dgvPrescriptions.ClearSelection();
                lblCount.Text = prescriptions.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // A row was selected: read the prescription from the database and show it in the inputs.
        private void dgvPrescriptions_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvPrescriptions, "PrescriptionID");
                if (id == 0)
                {
                    return;
                }

                Prescription prescription = PrescriptionRepository.GetById(id);
                if (prescription == null)
                {
                    UiHelper.ShowWarning("This prescription no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowPrescription(prescription);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected prescription");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowPrescription(Prescription prescription)
        {
            selectedPrescriptionId = prescription.PrescriptionID;

            // Select the customer. An inactive customer is not in the normal list,
            // so the list is loaded again with that customer included.
            cboCustomer.SelectedValue = prescription.CustomerID;
            if (cboCustomer.SelectedIndex < 0)
            {
                LoadCustomerList(prescription.CustomerID);
                cboCustomer.SelectedValue = prescription.CustomerID;
            }

            txtDoctorName.Text = prescription.DoctorName;
            dtpPrescriptionDate.Value = prescription.PrescriptionDate;
            txtNotes.Text = prescription.Notes ?? "";

            int sales = PrescriptionRepository.CountSales(prescription.PrescriptionID);
            lblUsage.Text = sales == 0 ? "Not used in a sale yet." : "Used in " + sales + " sale(s).";

            // A prescription that was used in a sale must stay with its customer
            // (PrescriptionRepository.Update checks the same rule).
            cboCustomer.Enabled = sales == 0;

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearInputs()
        {
            selectedPrescriptionId = 0;

            // Back to the normal list with active customers only.
            if (customerListHasInactive)
            {
                LoadCustomerList(0);
            }

            cboCustomer.Enabled = true;
            cboCustomer.SelectedIndex = -1;
            txtDoctorName.Clear();
            dtpPrescriptionDate.Value = DateTime.Today;
            txtNotes.Clear();
            lblUsage.Text = "";

            // Update and Delete need a selected row.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            dgvPrescriptions.ClearSelection();
            cboCustomer.Focus();
        }

        // Checks the inputs. Returns the prescription to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        private Prescription ReadInputs()
        {
            if (!Validator.Selected(cboCustomer, "Customer")) return null;
            if (!Validator.Required(txtDoctorName, "Doctor name")) return null;
            if (!Validator.MaxLength(txtDoctorName, "Doctor name", 100)) return null;
            if (dtpPrescriptionDate.Value.Date > DateTime.Today)
            {
                Validator.Fail(dtpPrescriptionDate, "The prescription date cannot be in the future.");
                return null;
            }
            if (!Validator.MaxLength(txtNotes, "Notes", 500)) return null;

            Prescription prescription = new Prescription();
            prescription.PrescriptionID = selectedPrescriptionId;
            prescription.CustomerID = (int)cboCustomer.SelectedValue;
            prescription.CustomerName = cboCustomer.Text;
            prescription.DoctorName = txtDoctorName.Text.Trim();
            prescription.PrescriptionDate = dtpPrescriptionDate.Value.Date;
            prescription.Notes = txtNotes.Text.Trim();
            return prescription;
        }

        // The date filter must be a valid range before searching.
        private bool CheckDateRange()
        {
            if (chkDateRange.Checked && dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                return Validator.Fail(dtpFrom, "The first date of the range cannot be after the second date.");
            }
            return true;
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Prescription prescription = ReadInputs();
                if (prescription == null)
                {
                    return;
                }

                // A new prescription cannot be written for a customer who is no longer active.
                Customer customer = CustomerRepository.GetById(prescription.CustomerID);
                if (customer == null || !customer.IsActive)
                {
                    Validator.Fail(cboCustomer, "This customer is not active. Please choose an active customer.");
                    return;
                }

                int newId = PrescriptionRepository.Insert(prescription);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Prescription #" + newId + " for " + customer.FullName + " was added.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the prescription");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedPrescriptionId == 0)
                {
                    UiHelper.ShowWarning("Please select a prescription in the list first.");
                    return;
                }

                Prescription prescription = ReadInputs();
                if (prescription == null)
                {
                    return;
                }

                int rows = PrescriptionRepository.Update(prescription);

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The prescription was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Prescription #" + prescription.PrescriptionID + " was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the prescription");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // The button is hidden for regular users, but the rule is checked here as well.
                Session.RequireAdmin();

                if (selectedPrescriptionId == 0)
                {
                    UiHelper.ShowWarning("Please select a prescription in the list first.");
                    return;
                }

                int id = selectedPrescriptionId;
                if (!UiHelper.Confirm("Delete prescription #" + id + " (" + txtDoctorName.Text.Trim() + ")?\n\nThis cannot be undone."))
                {
                    return;
                }

                PrescriptionRepository.Delete(id);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Prescription #" + id + " was deleted.");
            }
            catch (SqlException ex) when (Db.IsForeignKeyViolation(ex))
            {
                // Error 547: a sale still points to this prescription.
                UiHelper.ShowWarning("This prescription cannot be deleted because it was used in a sale.\n\n"
                    + "The sale needs it as proof, so the prescription has to stay.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the prescription");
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
                if (!CheckDateRange())
                {
                    return;
                }

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "searching prescriptions");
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
                cboCustomerFilter.SelectedIndex = 0;
                chkDateRange.Checked = false;
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
                dtpTo.Value = DateTime.Today;

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "resetting the search");
            }
        }

        // The two date pickers of the filter are only usable when the CheckBox is ticked.
        private void chkDateRange_CheckedChanged(object sender, EventArgs e)
        {
            dtpFrom.Enabled = chkDateRange.Checked;
            dtpTo.Enabled = chkDateRange.Checked;
        }
    }
}
