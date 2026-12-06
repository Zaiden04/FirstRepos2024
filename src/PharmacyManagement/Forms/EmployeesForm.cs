using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Employee management (Admin only): add, update, delete, search.
    /// The form only handles the screen; all SQL is in EmployeeRepository.
    /// </summary>
    public partial class EmployeesForm : Form
    {
        // Id of the employee shown in the Details box. 0 = no row selected.
        private int selectedEmployeeId = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        public EmployeesForm()
        {
            InitializeComponent();
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();     // this whole form is for administrators only

                cboPosition.Items.AddRange(Employee.Positions);

                cboPositionFilter.Items.Add("All positions");
                cboPositionFilter.Items.AddRange(Employee.Positions);
                cboPositionFilter.SelectedIndex = 0;

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the employees form");
                Close();
            }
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
                // Index 0 is "All positions" = no filter.
                string position = cboPositionFilter.SelectedIndex > 0 ? cboPositionFilter.Text : "";

                DataTable employees = EmployeeRepository.Search(txtSearch.Text, position, chkActiveOnly.Checked);
                dgvEmployees.DataSource = employees;

                UiHelper.HideColumn(dgvEmployees, "EmployeeID");
                UiHelper.FormatColumn(dgvEmployees, "Salary", "N2");
                UiHelper.FormatColumn(dgvEmployees, "Hire Date", "yyyy-MM-dd");

                dgvEmployees.ClearSelection();
                lblCount.Text = employees.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // A row was selected: read the employee from the database and show it in the inputs.
        private void dgvEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvEmployees, "EmployeeID");
                if (id == 0)
                {
                    return;
                }

                Employee employee = EmployeeRepository.GetById(id);
                if (employee == null)
                {
                    UiHelper.ShowWarning("This employee no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowEmployee(employee);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected employee");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowEmployee(Employee employee)
        {
            selectedEmployeeId = employee.EmployeeID;

            txtFirstName.Text = employee.FirstName;
            txtLastName.Text = employee.LastName;
            rbMale.Checked = employee.Gender == "M";
            rbFemale.Checked = employee.Gender == "F";

            // A position that is not in the standard list is added so it can still be shown.
            if (!cboPosition.Items.Contains(employee.Position))
            {
                cboPosition.Items.Add(employee.Position);
            }
            cboPosition.SelectedItem = employee.Position;

            txtPhone.Text = employee.Phone ?? "";
            txtEmail.Text = employee.Email ?? "";
            dtpHireDate.Value = employee.HireDate;
            txtSalary.Text = employee.Salary.ToString("0.00");
            chkActive.Checked = employee.IsActive;

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ClearInputs()
        {
            selectedEmployeeId = 0;

            txtFirstName.Clear();
            txtLastName.Clear();
            rbMale.Checked = true;
            cboPosition.SelectedIndex = -1;
            txtPhone.Clear();
            txtEmail.Clear();
            dtpHireDate.Value = DateTime.Today;
            txtSalary.Clear();
            chkActive.Checked = true;

            // Update and Delete need a selected row.
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            dgvEmployees.ClearSelection();
            txtFirstName.Focus();
        }

        // Checks the inputs. Returns the employee to save, or null when something is wrong
        // (a warning was already shown and the cursor is in the wrong field).
        private Employee ReadInputs()
        {
            decimal salary;

            if (!Validator.Required(txtFirstName, "First name")) return null;
            if (!Validator.MaxLength(txtFirstName, "First name", 50)) return null;
            if (!Validator.Required(txtLastName, "Last name")) return null;
            if (!Validator.MaxLength(txtLastName, "Last name", 50)) return null;
            if (!Validator.Selected(cboPosition, "Position")) return null;
            if (!Validator.Phone(txtPhone, "Phone", false)) return null;
            if (!Validator.MaxLength(txtPhone, "Phone", 20)) return null;
            if (!Validator.OptionalEmail(txtEmail, "E-mail")) return null;
            if (!Validator.MaxLength(txtEmail, "E-mail", 100)) return null;
            if (dtpHireDate.Value.Date > DateTime.Today)
            {
                Validator.Fail(dtpHireDate, "The hire date cannot be in the future.");
                return null;
            }
            if (!Validator.NonNegativeDecimal(txtSalary, "Salary", out salary)) return null;
            if (salary > 99999999.99m)
            {
                Validator.Fail(txtSalary, "The salary is too large.");
                return null;
            }

            Employee employee = new Employee();
            employee.EmployeeID = selectedEmployeeId;
            employee.FirstName = txtFirstName.Text.Trim();
            employee.LastName = txtLastName.Text.Trim();
            employee.Gender = rbFemale.Checked ? "F" : "M";
            employee.Position = cboPosition.Text;
            employee.Phone = txtPhone.Text.Trim();
            employee.Email = txtEmail.Text.Trim();
            employee.HireDate = dtpHireDate.Value.Date;
            employee.Salary = salary;
            employee.IsActive = chkActive.Checked;
            return employee;
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                Employee employee = ReadInputs();
                if (employee == null)
                {
                    return;
                }

                EmployeeRepository.Insert(employee);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Employee " + employee.FullName + " was added.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the employee");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedEmployeeId == 0)
                {
                    UiHelper.ShowWarning("Please select an employee in the list first.");
                    return;
                }

                Employee employee = ReadInputs();
                if (employee == null)
                {
                    return;
                }

                int rows = EmployeeRepository.Update(employee);

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The employee was not found. It may have been deleted by someone else.");
                }
                else if (!employee.IsActive)
                {
                    UiHelper.ShowInfo("Employee " + employee.FullName + " was updated.\n\n"
                        + "The employee is inactive, so a login account linked to this employee can no longer be used.");
                }
                else
                {
                    UiHelper.ShowInfo("Employee " + employee.FullName + " was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the employee");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedEmployeeId == 0)
                {
                    UiHelper.ShowWarning("Please select an employee in the list first.");
                    return;
                }

                string name = (txtFirstName.Text + " " + txtLastName.Text).Trim();
                if (!UiHelper.Confirm("Delete employee " + name + "?\n\nThis cannot be undone."))
                {
                    return;
                }

                // An employee with sales or a user account cannot be deleted:
                // SQL Server raises error 547 (foreign key), which is caught below.
                EmployeeRepository.Delete(selectedEmployeeId);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Employee " + name + " was deleted.");
            }
            catch (SqlException ex) when (Db.IsForeignKeyViolation(ex))
            {
                UiHelper.ShowWarning("This employee cannot be deleted because sales or a user account "
                    + "are linked to him or her.\n\nUntick \"Active\" and click Update to make the employee inactive instead.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the employee");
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
                UiHelper.HandleException(ex, "searching employees");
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
                cboPositionFilter.SelectedIndex = 0;
                chkActiveOnly.Checked = false;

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
