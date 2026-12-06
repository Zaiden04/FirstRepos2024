using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// The main menu. Shows who is logged in, a small summary of the pharmacy
    /// and one button per module. Admin-only buttons are hidden for the User role.
    /// </summary>
    public partial class MainDashboardForm : Form
    {
        /// <summary>True when the form was closed with the Logout button (Program.cs then shows the login form again).</summary>
        public bool LoggedOut { get; private set; }

        public MainDashboardForm()
        {
            InitializeComponent();
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                ShowCurrentUser();
                ApplyRolePermissions();
                LoadSummary();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the dashboard");
            }
        }

        // Header: "Logged in as admin (Admin)" and the linked employee.
        private void ShowCurrentUser()
        {
            if (!Session.IsLoggedIn)
            {
                lblUser.Text = "Not logged in";
                lblEmployee.Text = "";
                return;
            }

            lblUser.Text = "Logged in as " + Session.CurrentUser.Username + " (" + Session.CurrentUser.Role + ")";
            lblEmployee.Text = string.IsNullOrEmpty(Session.CurrentUser.EmployeeName)
                ? "Not linked to an employee"
                : "Employee: " + Session.CurrentUser.EmployeeName;
        }

        // Role check in the user interface: a normal user does not see the admin modules.
        // (The click handlers check again with Session.RequireAdmin.)
        private void ApplyRolePermissions()
        {
            grpAdmin.Visible = Session.IsAdmin;
            btnEmployees.Visible = Session.IsAdmin;
            btnUsers.Visible = Session.IsAdmin;
        }

        // Fills the counters and the low-stock ListBox from the database.
        private void LoadSummary()
        {
            try
            {
                lblMedicinesCount.Text = DashboardRepository.CountMedicines().ToString();
                lblCustomersCount.Text = DashboardRepository.CountCustomers().ToString();
                lblSalesToday.Text = DashboardRepository.CountSalesToday()
                    + "   (total " + DashboardRepository.TotalSalesToday().ToString("N2") + ")";

                lstLowStock.Items.Clear();
                DataTable lowStock = DashboardRepository.GetLowStockMedicines();
                foreach (DataRow row in lowStock.Rows)
                {
                    // e.g. "Augmentin 1 g — 6 / 15"
                    lstLowStock.Items.Add(row["MedicineName"] + " " + row["Strength"]
                        + " — " + row["QuantityInStock"] + " / " + row["ReorderLevel"]);
                }
                if (lowStock.Rows.Count == 0)
                {
                    lstLowStock.Items.Add("(no medicine is below its reorder level)");
                }

                lblLastRefresh.Text = "Updated at " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the summary");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSummary();
        }

        // ------------------------------------------------------------------
        // Module buttons. Each one opens its form as a dialog and refreshes
        // the summary afterwards (stock or sales may have changed).
        // ------------------------------------------------------------------

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new MedicinesForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Medicines");
            }
            LoadSummary();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new CategoriesForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Categories");
            }
            LoadSummary();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new SuppliersForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Suppliers");
            }
            LoadSummary();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new CustomersForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Customers");
            }
            LoadSummary();
        }

        private void btnPrescriptions_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new PrescriptionsForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Prescriptions");
            }
            LoadSummary();
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new SalesForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Sales");
            }
            LoadSummary();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new ReportsForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Reports");
            }
            LoadSummary();
        }

        // ------------------------------------------------------------------
        // Admin-only modules: the role is checked again before the form opens.
        // ------------------------------------------------------------------

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();
                using (var form = new EmployeesForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Employees");
            }
            LoadSummary();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            try
            {
                Session.RequireAdmin();
                using (var form = new UsersForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening User Accounts");
            }
            LoadSummary();
        }

        // ------------------------------------------------------------------
        // My account
        // ------------------------------------------------------------------

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new ChangePasswordForm()) form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening Change Password");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                if (!UiHelper.Confirm("Do you want to log out?"))
                {
                    return;
                }
                LoggedOut = true;
                Close();    // Program.cs clears the session and shows the login form again
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "logging out");
            }
        }

        private void picLogo_Paint(object sender, PaintEventArgs e)
        {
            LogoPainter.DrawPharmacyCross(e.Graphics, picLogo.ClientRectangle);
        }
    }
}
