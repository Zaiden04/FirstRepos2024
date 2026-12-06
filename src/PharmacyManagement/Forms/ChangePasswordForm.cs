using PharmacyManagement.Helpers;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>Lets the logged-in user change their own password.</summary>
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
            if (!Session.IsLoggedIn)
            {
                UiHelper.ShowWarning("Please log in first.");
                Close();
                return;
            }
            lblAccount.Text = "Account: " + Session.CurrentUser.Username;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (txtCurrentPassword.Text.Length == 0)
                {
                    Validator.Fail(txtCurrentPassword, "Please enter your current password.");
                    return;
                }
                string policyError;
                if (!AuthService.IsPasswordValid(txtNewPassword.Text, out policyError))
                {
                    Validator.Fail(txtNewPassword, policyError);
                    return;
                }
                if (txtNewPassword.Text != txtConfirmPassword.Text)
                {
                    Validator.Fail(txtConfirmPassword, "The new password and the confirmation are not the same.");
                    return;
                }

                AuthResult result = AuthService.ChangePassword(
                    Session.CurrentUser.UserID, txtCurrentPassword.Text, txtNewPassword.Text);

                if (result.IsLocked)
                {
                    // Too many wrong guesses of the current password: stop here.
                    UiHelper.ShowWarning(result.Message);
                    Close();
                    return;
                }
                if (!result.Success)
                {
                    Validator.Fail(txtCurrentPassword, result.Message);
                    return;
                }

                UiHelper.ShowInfo(result.Message);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "changing the password");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chkShowPasswords_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPasswords.Checked;
            txtCurrentPassword.UseSystemPasswordChar = hide;
            txtNewPassword.UseSystemPasswordChar = hide;
            txtConfirmPassword.UseSystemPasswordChar = hide;
        }
    }
}
