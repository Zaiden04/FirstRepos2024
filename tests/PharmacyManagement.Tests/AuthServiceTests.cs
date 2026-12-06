using PharmacyManagement.Data;
using PharmacyManagement.Models;
using PharmacyManagement.Security;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class AuthServiceTests
    {
        private const string GenericMessage = "Invalid username or password.";

        // ------------------------------------------------------------------ seeded accounts

        [Fact]
        public void Seeded_admin_hash_verifies_with_the_documented_password()
        {
            User admin = UserRepository.GetByUsername("admin");

            Assert.NotNull(admin);
            Assert.StartsWith("PBKDF2$100000$", admin.PasswordHash);
            Assert.True(PasswordHasher.Verify("Admin@123", admin.PasswordHash));
            Assert.False(PasswordHasher.Verify("User@123", admin.PasswordHash));
        }

        [Fact]
        public void Seeded_user_hash_verifies_with_the_documented_password()
        {
            User user = UserRepository.GetByUsername("user");

            Assert.NotNull(user);
            Assert.True(PasswordHasher.Verify("User@123", user.PasswordHash));
        }

        [Fact]
        public void Seeded_admin_can_log_in()
        {
            AuthResult result = AuthService.Login("admin", "Admin@123");

            Assert.True(result.Success, result.Message);
            Assert.Equal("admin", result.User.Username);
            Assert.Equal(User.RoleAdmin, result.User.Role);
            Assert.True(result.User.IsAdmin);
            Assert.False(string.IsNullOrEmpty(result.User.EmployeeName));   // linked to the manager
            Assert.NotNull(result.User.LastLoginAt);
        }

        [Fact]
        public void Seeded_user_can_log_in_and_is_not_admin()
        {
            AuthResult result = AuthService.Login("user", "User@123");

            Assert.True(result.Success, result.Message);
            Assert.Equal(User.RoleUser, result.User.Role);
            Assert.False(result.User.IsAdmin);
            Assert.NotNull(result.User.EmployeeID);
        }

        [Fact]
        public void Username_is_not_case_sensitive_and_spaces_are_trimmed()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthResult result = AuthService.Login("  " + user.Username.ToUpperInvariant() + " ", TestDb.GoodPassword);

                Assert.True(result.Success, result.Message);
                Assert.Equal(user.UserID, result.User.UserID);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        // ------------------------------------------------------------------ failures

        [Fact]
        public void Wrong_password_fails_with_the_generic_message()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthResult result = AuthService.Login(user.Username, "Wrong@999");

                Assert.False(result.Success);
                Assert.Null(result.User);
                Assert.Equal(GenericMessage, result.Message);
                Assert.Equal(1, UserRepository.GetById(user.UserID).FailedLoginCount);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Unknown_user_fails_with_the_same_generic_message()
        {
            AuthResult result = AuthService.Login(TestDb.Unique("nobody"), "Whatever@123");

            Assert.False(result.Success);
            Assert.Null(result.User);
            Assert.Equal(GenericMessage, result.Message);
        }

        [Theory]
        [InlineData("", "Admin@123")]
        [InlineData("   ", "Admin@123")]
        [InlineData("admin", "")]
        [InlineData(null, null)]
        public void Empty_username_or_password_is_refused(string username, string password)
        {
            AuthResult result = AuthService.Login(username, password);

            Assert.False(result.Success);
        }

        [Fact]
        public void Sql_injection_text_is_treated_as_a_normal_username()
        {
            AuthResult result = AuthService.Login("admin' OR '1'='1' --", "x' OR '1'='1");

            Assert.False(result.Success);
            Assert.Equal(GenericMessage, result.Message);
        }

        [Fact]
        public void Inactive_user_cannot_log_in_even_with_the_correct_password()
        {
            User user = TestDb.InsertUser(User.RoleUser, false);
            try
            {
                AuthResult result = AuthService.Login(user.Username, TestDb.GoodPassword);

                Assert.False(result.Success);
                Assert.Null(result.User);
                Assert.Contains("deactivated", result.Message);
                Assert.Null(UserRepository.GetById(user.UserID).LastLoginAt);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        // ------------------------------------------------------------------ lockout

        [Fact]
        public void Account_of_an_inactive_employee_cannot_log_in()
        {
            Employee employee = TestDb.InsertEmployee();
            User user = TestDb.InsertUser(User.RoleUser, true, employee.EmployeeID);
            try
            {
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);

                // The employee leaves: only the Employees row is made inactive.
                employee.IsActive = false;
                Assert.Equal(1, EmployeeRepository.Update(employee));
                Assert.True(UserRepository.GetById(user.UserID).IsActive);
                Assert.False(UserRepository.GetById(user.UserID).EmployeeIsActive);

                AuthResult refused = AuthService.Login(user.Username, TestDb.GoodPassword);
                Assert.False(refused.Success);
                Assert.Null(refused.User);
                Assert.Contains("deactivated", refused.Message);

                // Active again: the account works again.
                employee.IsActive = true;
                EmployeeRepository.Update(employee);
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Account_without_employee_counts_as_active_employee()
        {
            User user = TestDb.InsertUser();
            try
            {
                Assert.True(UserRepository.GetById(user.UserID).EmployeeIsActive);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Unknown_username_gets_the_same_answers_as_a_real_account_including_the_lock()
        {
            // Otherwise the lock message would tell which usernames exist.
            User real = TestDb.InsertUser();
            string unknown = TestDb.Unique("nobody");
            try
            {
                for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts + 1; attempt++)
                {
                    AuthResult realResult = AuthService.Login(real.Username, "Wrong@999");
                    AuthResult unknownResult = AuthService.Login(unknown, "Wrong@999");

                    Assert.False(unknownResult.Success);
                    Assert.Null(unknownResult.User);
                    Assert.Equal(realResult.Message, unknownResult.Message);
                    Assert.Equal(realResult.IsLocked, unknownResult.IsLocked);

                    if (attempt < AuthService.MaxFailedAttempts)
                    {
                        Assert.Equal(GenericMessage, unknownResult.Message);
                    }
                    else
                    {
                        Assert.True(unknownResult.IsLocked);
                        Assert.Contains("locked", unknownResult.Message);
                    }
                }

                // Upper/lower case and spaces make no difference, as for a real username.
                Assert.True(AuthService.Login("  " + unknown.ToUpperInvariant() + " ", "x").IsLocked);

                // Another unknown name starts from zero.
                Assert.Equal(GenericMessage, AuthService.Login(TestDb.Unique("nobody"), "Wrong@999").Message);
            }
            finally
            {
                TestDb.RemoveUser(real.UserID);
            }
        }

        [Fact]
        public void ChangePassword_locks_the_account_after_five_wrong_current_passwords()
        {
            User user = TestDb.InsertUser();
            try
            {
                for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts - 1; attempt++)
                {
                    AuthResult wrong = AuthService.ChangePassword(user.UserID, "Wrong@999", "Brand#New77");
                    Assert.False(wrong.Success);
                    Assert.False(wrong.IsLocked);
                    Assert.Contains("current password", wrong.Message);
                }
                Assert.Equal(AuthService.MaxFailedAttempts - 1, UserRepository.GetById(user.UserID).FailedLoginCount);

                // 5th wrong guess: locked.
                AuthResult fifth = AuthService.ChangePassword(user.UserID, "Wrong@999", "Brand#New77");
                Assert.False(fifth.Success);
                Assert.True(fifth.IsLocked);
                Assert.Contains("Too many failed attempts", fifth.Message);

                // While locked even the correct current password is refused, here and on the login form.
                AuthResult locked = AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, "Brand#New77");
                Assert.False(locked.Success);
                Assert.True(locked.IsLocked);
                Assert.False(AuthService.Login(user.Username, TestDb.GoodPassword).Success);
                Assert.True(PasswordHasher.Verify(TestDb.GoodPassword, UserRepository.GetById(user.UserID).PasswordHash));

                // After the unlock everything works again.
                UserRepository.ClearLockout(user.UserID);
                Assert.True(AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, "Brand#New77").Success);
                Assert.True(AuthService.Login(user.Username, "Brand#New77").Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ChangePassword_with_the_correct_current_password_forgets_earlier_wrong_attempts()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthService.ChangePassword(user.UserID, "Wrong@999", "Brand#New77");
                AuthService.ChangePassword(user.UserID, "Wrong@999", "Brand#New77");
                Assert.Equal(2, UserRepository.GetById(user.UserID).FailedLoginCount);

                Assert.True(AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, "Brand#New77").Success);
                Assert.Equal(0, UserRepository.GetById(user.UserID).FailedLoginCount);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Account_is_locked_after_five_failures_and_refused_while_locked()
        {
            User user = TestDb.InsertUser();
            try
            {
                // Failures 1 to 4: generic message, not locked yet.
                for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts - 1; attempt++)
                {
                    AuthResult failed = AuthService.Login(user.Username, "Wrong@999");
                    Assert.False(failed.Success);
                    Assert.Equal(GenericMessage, failed.Message);
                }
                Assert.Null(UserRepository.GetById(user.UserID).LockedUntil);

                // Failure 5 locks the account.
                AuthResult fifth = AuthService.Login(user.Username, "Wrong@999");
                Assert.False(fifth.Success);
                Assert.Contains("locked", fifth.Message);
                Assert.Contains("5 minutes", fifth.Message);

                User locked = UserRepository.GetById(user.UserID);
                Assert.Equal(5, locked.FailedLoginCount);
                Assert.NotNull(locked.LockedUntil);
                int seconds = UserRepository.GetLockSecondsRemaining(user.UserID);
                Assert.InRange(seconds, 4 * 60, 5 * 60);

                // While locked, even the correct password is refused and the message says when to retry.
                AuthResult whileLocked = AuthService.Login(user.Username, TestDb.GoodPassword);
                Assert.False(whileLocked.Success);
                Assert.Null(whileLocked.User);
                Assert.Contains("locked", whileLocked.Message);
                Assert.Contains("Try again in", whileLocked.Message);

                // More wrong attempts while locked do not extend the count.
                AuthService.Login(user.Username, "Wrong@999");
                Assert.Equal(5, UserRepository.GetById(user.UserID).FailedLoginCount);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Login_works_again_when_the_lock_has_expired()
        {
            User user = TestDb.InsertUser();
            try
            {
                // Simulate a lock that ended one minute ago.
                Db.Execute(
                    "UPDATE dbo.Users SET FailedLoginCount = 5, LockedUntil = DATEADD(MINUTE, -1, SYSDATETIME()) WHERE UserID = @UserID",
                    Db.P("@UserID", user.UserID));

                Assert.Equal(0, UserRepository.GetLockSecondsRemaining(user.UserID));

                AuthResult result = AuthService.Login(user.Username, TestDb.GoodPassword);

                Assert.True(result.Success, result.Message);
                Assert.Equal(0, result.User.FailedLoginCount);
                Assert.Null(result.User.LockedUntil);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void After_an_expired_lock_the_failure_count_starts_again_from_zero()
        {
            User user = TestDb.InsertUser();
            try
            {
                Db.Execute(
                    "UPDATE dbo.Users SET FailedLoginCount = 5, LockedUntil = DATEADD(MINUTE, -1, SYSDATETIME()) WHERE UserID = @UserID",
                    Db.P("@UserID", user.UserID));

                AuthResult result = AuthService.Login(user.Username, "Wrong@999");

                Assert.False(result.Success);
                Assert.Equal(GenericMessage, result.Message);       // one failure does not lock again
                User after = UserRepository.GetById(user.UserID);
                Assert.Equal(1, after.FailedLoginCount);
                Assert.Null(after.LockedUntil);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Successful_login_resets_the_failure_counter_and_sets_last_login()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthService.Login(user.Username, "Wrong@999");
                AuthService.Login(user.Username, "Wrong@999");
                Assert.Equal(2, UserRepository.GetById(user.UserID).FailedLoginCount);
                Assert.Null(UserRepository.GetById(user.UserID).LastLoginAt);

                AuthResult result = AuthService.Login(user.Username, TestDb.GoodPassword);

                Assert.True(result.Success, result.Message);
                User after = UserRepository.GetById(user.UserID);
                Assert.Equal(0, after.FailedLoginCount);
                Assert.Null(after.LockedUntil);
                Assert.NotNull(after.LastLoginAt);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ClearLockout_unlocks_a_locked_account()
        {
            User user = TestDb.InsertUser();
            try
            {
                for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts; attempt++)
                {
                    AuthService.Login(user.Username, "Wrong@999");
                }
                Assert.True(UserRepository.GetLockSecondsRemaining(user.UserID) > 0);

                UserRepository.ClearLockout(user.UserID);

                Assert.Equal(0, UserRepository.GetLockSecondsRemaining(user.UserID));
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        // ------------------------------------------------------------------ change password

        [Fact]
        public void ChangePassword_with_the_correct_current_password_works()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthResult result = AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, "Brand#New77");

                Assert.True(result.Success, result.Message);
                Assert.True(AuthService.Login(user.Username, "Brand#New77").Success);
                Assert.False(AuthService.Login(user.Username, TestDb.GoodPassword).Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ChangePassword_with_a_wrong_current_password_is_refused()
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthResult result = AuthService.ChangePassword(user.UserID, "Wrong@999", "Brand#New77");

                Assert.False(result.Success);
                Assert.Contains("current password", result.Message);
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);   // unchanged
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Theory]
        [InlineData("Ab1")]             // too short
        [InlineData("abcdefghij")]      // no digit
        [InlineData("1234567890")]      // no letter
        [InlineData("")]
        public void ChangePassword_with_a_weak_new_password_is_refused(string weakPassword)
        {
            User user = TestDb.InsertUser();
            try
            {
                AuthResult result = AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, weakPassword);

                Assert.False(result.Success);
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);   // unchanged
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ChangePassword_to_the_same_password_is_refused()
        {
            User user = TestDb.InsertUser();
            try
            {
                Assert.False(AuthService.ChangePassword(user.UserID, TestDb.GoodPassword, TestDb.GoodPassword).Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ChangePassword_for_a_missing_account_fails_without_an_exception()
        {
            Assert.False(AuthService.ChangePassword(-1, "Whatever@1", "Another@22").Success);
        }

        // ------------------------------------------------------------------ password policy

        [Theory]
        [InlineData("Admin@123", true)]
        [InlineData("abcdefg1", true)]      // exactly 8, a letter and a digit
        [InlineData("abcdef1", false)]      // 7 characters
        [InlineData("abcdefgh", false)]     // no digit
        [InlineData("12345678", false)]     // no letter
        [InlineData("", false)]
        [InlineData(null, false)]
        public void Password_policy_needs_8_characters_a_letter_and_a_digit(string password, bool expected)
        {
            string error;
            bool valid = AuthService.IsPasswordValid(password, out error);

            Assert.Equal(expected, valid);
            Assert.Equal(expected, error == null);
        }

        [Theory]
        [InlineData("short1")]
        [InlineData("nodigitshere")]
        [InlineData("1234567890")]
        public void CreateUser_with_a_weak_password_is_refused_and_nothing_is_saved(string weakPassword)
        {
            User user = new User { Username = TestDb.Unique("usr"), Role = User.RoleUser };

            Assert.Throws<BusinessRuleException>(() => AuthService.CreateUser(user, weakPassword));
            Assert.Null(UserRepository.GetByUsername(user.Username));
        }

        [Fact]
        public void CreateUser_stores_a_hash_and_never_the_plain_password()
        {
            User user = TestDb.InsertUser();
            try
            {
                string stored = Convert.ToString(Db.Scalar(
                    "SELECT PasswordHash FROM dbo.Users WHERE UserID = @UserID", Db.P("@UserID", user.UserID)));

                Assert.StartsWith("PBKDF2$", stored);
                Assert.DoesNotContain(TestDb.GoodPassword, stored);
                Assert.True(PasswordHasher.Verify(TestDb.GoodPassword, stored));
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ResetPassword_sets_a_new_password_and_removes_a_lock()
        {
            User user = TestDb.InsertUser();
            try
            {
                for (int attempt = 1; attempt <= AuthService.MaxFailedAttempts; attempt++)
                {
                    AuthService.Login(user.Username, "Wrong@999");
                }

                AuthService.ResetPassword(user.UserID, "Reset#4567");

                Assert.True(AuthService.Login(user.Username, "Reset#4567").Success);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void ResetPassword_with_a_weak_password_is_refused()
        {
            User user = TestDb.InsertUser();
            try
            {
                Assert.Throws<BusinessRuleException>(() => AuthService.ResetPassword(user.UserID, "weak"));
                Assert.True(AuthService.Login(user.Username, TestDb.GoodPassword).Success);   // unchanged
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        // ------------------------------------------------------------------ session / roles

        [Fact]
        public void RequireAdmin_throws_unless_an_admin_is_logged_in()
        {
            try
            {
                Session.Logout();
                Assert.False(Session.IsLoggedIn);
                Assert.Throws<UnauthorizedAccessException>(() => Session.RequireAdmin());

                Session.Login(new User { UserID = 1001, Username = "staff", Role = User.RoleUser });
                Assert.True(Session.IsLoggedIn);
                Assert.False(Session.IsAdmin);
                UnauthorizedAccessException ex = Assert.Throws<UnauthorizedAccessException>(() => Session.RequireAdmin());
                Assert.Equal("Only an administrator can perform this action.", ex.Message);

                Session.Login(new User { UserID = 1002, Username = "boss", Role = User.RoleAdmin });
                Assert.True(Session.IsAdmin);
                Session.RequireAdmin();     // does not throw

                Session.Logout();
                Assert.Null(Session.CurrentUser);
                Assert.False(Session.IsAdmin);
            }
            finally
            {
                Session.Logout();
            }
        }
    }
}
