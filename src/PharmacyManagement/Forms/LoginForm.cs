using PharmacyManagement.Helpers;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Asks for username and password. When the login is correct the user is
    /// stored in Session and the form closes with DialogResult.OK.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            txtUsername.Select();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "";

                // Validation before the database is used.
                if (!Validator.Required(txtUsername.Text))
                {
                    ShowStatus("Please enter your username.");
                    txtUsername.Focus();
                    return;
                }
                if (txtPassword.Text.Length == 0)
                {
                    ShowStatus("Please enter your password.");
                    txtPassword.Focus();
                    return;
                }

                Cursor = Cursors.WaitCursor;
                AuthResult result = AuthService.Login(txtUsername.Text.Trim(), txtPassword.Text);
                Cursor = Cursors.Default;

                if (!result.Success)
                {
                    ShowStatus(result.Message);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Session.Login(result.User);
                DialogResult = DialogResult.OK;     // tells Program.cs that the login succeeded
                Close();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                UiHelper.HandleException(ex, "logging in");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // CheckBox "Show password": switch between dots and readable text.
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void picLogo_Paint(object sender, PaintEventArgs e)
        {
            LogoPainter.DrawPharmacyCross(e.Graphics, picLogo.ClientRectangle);
        }

        private void ShowStatus(string message)
        {
            lblStatus.Text = message;
        }
    }
}
