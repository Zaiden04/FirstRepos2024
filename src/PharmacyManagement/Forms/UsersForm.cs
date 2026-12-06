using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// User-account management (Admin only): add, update, delete, search,
    /// reset a password and unlock a locked account.
    /// Passwords are never shown or stored: only their hash goes to the database.
    /// </summary>
    public partial class UsersForm : Form
    {
        // Id of the account shown in the Details box. 0 = no row selected.
        private int selectedUserId = 0;

        // True while the grid is being filled, so SelectionChanged does nothing.
        private bool loadingGrid = false;

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();     // this whole form is for administrators only

                cboRoleFilter.Items.Add("All roles");
                cboRoleFilter.Items.Add(User.RoleAdmin);
                cboRoleFilter.Items.Add(User.RoleUser);
                cboRoleFilter.SelectedIndex = 0;

                LoadGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the user accounts form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // Grid and employee list
        // ------------------------------------------------------------------

        // Fills the grid using the current search text and filters.
        private void LoadGrid()
        {
            loadingGrid = true;
            try
            {
                // Index 0 is "All roles" = no filter.
                string role = cboRoleFilter.SelectedIndex > 0 ? cboRoleFilter.Text : "";

                DataTable users = UserRepository.Search(txtSearch.Text, role, chkActiveOnly.Checked);
                dgvUsers.DataSource = users;

                UiHelper.HideColumn(dgvUsers, "UserID");
                UiHelper.FormatColumn(dgvUsers, "Last Login", "yyyy-MM-dd HH:mm");
                UiHelper.FormatColumn(dgvUsers, "Locked Until", "yyyy-MM-dd HH:mm");

                dgvUsers.ClearSelection();
                lblCount.Text = users.Rows.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        // Fills the Employee ComboBox with "(none)" + the employees that have no account yet
        // (+ the employee of the account being edited).
        private void LoadEmployeeList(int userId)
        {
            DataTable employees = UserRepository.GetEmployeesWithoutAccount(userId);

            DataRow none = employees.NewRow();
            none["EmployeeID"] = 0;
            none["FullName"] = "(none)";
            employees.Rows.InsertAt(none, 0);

            cboEmployee.DisplayMember = "FullName";
            cboEmployee.ValueMember = "EmployeeID";
            cboEmployee.DataSource = employees;
        }

        // A row was selected: read the account from the database and show it in the inputs.
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvUsers, "UserID");
                if (id == 0)
                {
                    return;
                }

                User user = UserRepository.GetById(id);
                if (user == null)
                {
                    UiHelper.ShowWarning("This account no longer exists. The list will be refreshed.");
                    LoadGrid();
                    ClearInputs();
                    return;
                }

                ShowUser(user);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected account");
            }
        }

        // ------------------------------------------------------------------
        // Inputs
        // ------------------------------------------------------------------

        private void ShowUser(User user)
        {
            selectedUserId = user.UserID;

            txtUsername.Text = user.Username;
            rbAdmin.Checked = user.IsAdmin;
            rbUser.Checked = !user.IsAdmin;

            LoadEmployeeList(user.UserID);
            cboEmployee.SelectedValue = user.EmployeeID ?? 0;

            chkActive.Checked = user.IsActive;
            txtPassword.Clear();            // the password can never be read back
            txtConfirmPassword.Clear();

            SetSelectionButtons(true);
        }

        private void ClearInputs()
        {
            selectedUserId = 0;

            txtUsername.Clear();
            rbUser.Checked = true;
            LoadEmployeeList(0);
            cboEmployee.SelectedValue = 0;
            chkActive.Checked = true;
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            SetSelectionButtons(false);

            dgvUsers.ClearSelection();
            txtUsername.Focus();
        }

        // Update, Delete, Reset Password and Unlock need a selected row.
        private void SetSelectionButtons(bool enabled)
        {
            btnUpdate.Enabled = enabled;
            btnDelete.Enabled = enabled;
            btnResetPassword.Enabled = enabled;
            btnUnlock.Enabled = enabled;
        }

        // Checks username / role / employee / active. Returns null when something is wrong.
        private User ReadInputs()
        {
            if (!Validator.Required(txtUsername, "Username")) return null;
            if (!Validator.MaxLength(txtUsername, "Username", 50)) return null;

            string username = txtUsername.Text.Trim();
            if (username.Length < 3 || username.Contains(" "))
            {
                Validator.Fail(txtUsername, "The username must have at least 3 characters and no spaces.");
                return null;
            }

            User user = new User();
            user.UserID = selectedUserId;
            user.Username = username;
            user.Role = rbAdmin.Checked ? User.RoleAdmin : User.RoleUser;
            user.IsActive = chkActive.Checked;

            // SelectedValue 0 is the "(none)" entry.
            int employeeId = cboEmployee.SelectedValue == null ? 0 : Convert.ToInt32(cboEmployee.SelectedValue);
            user.EmployeeID = employeeId == 0 ? (int?)null : employeeId;

            return user;
        }

        // Checks the two password boxes (policy + both the same).
        private bool ValidatePasswordInputs()
        {
            string policyError;
            if (!AuthService.IsPasswordValid(txtPassword.Text, out policyError))
            {
                return Validator.Fail(txtPassword, policyError);
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                return Validator.Fail(txtConfirmPassword, "The password and the confirmation are not the same.");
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
                Session.RequireAdmin();

                User user = ReadInputs();
                if (user == null)
                {
                    return;
                }
                if (!ValidatePasswordInputs())
                {
                    return;
                }
                if (UserRepository.UsernameExists(user.Username, 0))
                {
                    Validator.Fail(txtUsername, "The username \"" + user.Username + "\" is already taken.");
                    return;
                }

                // CreateUser hashes the password; the plain text is not stored anywhere.
                AuthService.CreateUser(user, txtPassword.Text);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Account \"" + user.Username + "\" was created.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "creating the account");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedUserId == 0)
                {
                    UiHelper.ShowWarning("Please select an account in the list first.");
                    return;
                }

                User user = ReadInputs();
                if (user == null)
                {
                    return;
                }

                // Changing your own role or switching yourself off would lock you out of this form.
                bool isOwnAccount = Session.CurrentUser.UserID == user.UserID;
                if (isOwnAccount && (!user.IsAdmin || !user.IsActive))
                {
                    UiHelper.ShowWarning("You cannot deactivate or change the role of the account you are logged in with.");
                    return;
                }

                // The repository also refuses to remove the last active administrator.
                int rows = UserRepository.Update(user);

                LoadGrid();
                ClearInputs();
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The account was not found. It may have been deleted by someone else.");
                }
                else
                {
                    UiHelper.ShowInfo("Account \"" + user.Username + "\" was updated.");
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the account");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedUserId == 0)
                {
                    UiHelper.ShowWarning("Please select an account in the list first.");
                    return;
                }

                string username = txtUsername.Text.Trim();
                if (!UiHelper.Confirm("Delete the account \"" + username + "\"?\n\nThis cannot be undone."))
                {
                    return;
                }

                // The repository refuses to delete your own account or the last active administrator.
                UserRepository.Delete(selectedUserId);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("Account \"" + username + "\" was deleted.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the account");
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedUserId == 0)
                {
                    UiHelper.ShowWarning("Please select an account in the list first.");
                    return;
                }
                if (!ValidatePasswordInputs())
                {
                    return;
                }

                string username = txtUsername.Text.Trim();
                if (!UiHelper.Confirm("Set a new password for the account \"" + username + "\"?"))
                {
                    return;
                }

                AuthService.ResetPassword(selectedUserId, txtPassword.Text);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("The password of \"" + username + "\" was changed.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "resetting the password");
            }
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();

                if (selectedUserId == 0)
                {
                    UiHelper.ShowWarning("Please select an account in the list first.");
                    return;
                }

                string username = txtUsername.Text.Trim();
                UserRepository.ClearLockout(selectedUserId);

                LoadGrid();
                ClearInputs();
                UiHelper.ShowInfo("The account \"" + username + "\" is unlocked.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "unlocking the account");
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
                UiHelper.HandleException(ex, "searching accounts");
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
                cboRoleFilter.SelectedIndex = 0;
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
