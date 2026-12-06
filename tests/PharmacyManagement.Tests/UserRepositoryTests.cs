using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using PharmacyManagement.Security;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class UserRepositoryTests
    {
        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_GetById_and_GetByUsername_round_trip()
        {
            Employee employee = TestDb.InsertEmployee();
            User user = TestDb.InsertUser(User.RoleUser, true, employee.EmployeeID);
            try
            {
                Assert.True(user.UserID > 0);

                User byId = UserRepository.GetById(user.UserID);
                Assert.NotNull(byId);
                Assert.Equal(user.Username, byId.Username);
                Assert.Equal(User.RoleUser, byId.Role);
                Assert.Equal(employee.EmployeeID, byId.EmployeeID);
                Assert.Equal(employee.FullName, byId.EmployeeName);     // from the JOIN
                Assert.True(byId.IsActive);
                Assert.Equal(0, byId.FailedLoginCount);
                Assert.Null(byId.LockedUntil);
                Assert.Null(byId.LastLoginAt);
                Assert.True(byId.CreatedAt > DateTime.MinValue);

                User byName = UserRepository.GetByUsername(user.Username.ToUpperInvariant());
                Assert.NotNull(byName);
                Assert.Equal(user.UserID, byName.UserID);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void GetById_and_GetByUsername_return_null_when_not_found()
        {
            Assert.Null(UserRepository.GetById(-1));
            Assert.Null(UserRepository.GetByUsername(TestDb.Unique("missing")));
        }

        [Fact]
        public void Account_without_employee_has_null_employee_fields()
        {
            User user = TestDb.InsertUser();
            try
            {
                User loaded = UserRepository.GetById(user.UserID);

                Assert.Null(loaded.EmployeeID);
                Assert.Null(loaded.EmployeeName);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Update_changes_the_fields_but_not_the_password()
        {
            Employee employee = TestDb.InsertEmployee();
            User user = TestDb.InsertUser();
            try
            {
                string hashBefore = UserRepository.GetById(user.UserID).PasswordHash;
                string newName = TestDb.Unique("renamed");

                User changed = new User
                {
                    UserID = user.UserID,
                    Username = newName,
                    Role = User.RoleAdmin,
                    EmployeeID = employee.EmployeeID,
                    IsActive = false,
                    PasswordHash = "this must be ignored"
                };
                int rows = UserRepository.Update(changed);

                Assert.Equal(1, rows);
                User loaded = UserRepository.GetById(user.UserID);
                Assert.Equal(newName, loaded.Username);
                Assert.Equal(User.RoleAdmin, loaded.Role);
                Assert.Equal(employee.EmployeeID, loaded.EmployeeID);
                Assert.False(loaded.IsActive);
                Assert.Equal(hashBefore, loaded.PasswordHash);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Update_of_a_missing_account_returns_zero()
        {
            User ghost = new User { UserID = -1, Username = TestDb.Unique("ghost"), Role = User.RoleUser };

            Assert.Equal(0, UserRepository.Update(ghost));
        }

        [Fact]
        public void SetPassword_replaces_the_hash()
        {
            User user = TestDb.InsertUser();
            try
            {
                UserRepository.SetPassword(user.UserID, PasswordHasher.Hash("Another#555"));

                Assert.True(PasswordHasher.Verify("Another#555", UserRepository.GetById(user.UserID).PasswordHash));
                Assert.Throws<BusinessRuleException>(() => UserRepository.SetPassword(user.UserID, ""));
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void Delete_removes_the_account()
        {
            User user = TestDb.InsertUser();

            int rows = UserRepository.Delete(user.UserID);

            Assert.Equal(1, rows);
            Assert.Null(UserRepository.GetById(user.UserID));
            Assert.Equal(0, UserRepository.Delete(user.UserID));    // second time: nothing to delete
        }

        [Fact]
        public void Insert_without_a_password_hash_or_with_a_bad_role_is_refused()
        {
            User noHash = new User { Username = TestDb.Unique("usr"), Role = User.RoleUser };
            User badRole = new User { Username = TestDb.Unique("usr"), Role = "Boss", PasswordHash = PasswordHasher.Hash(TestDb.GoodPassword) };
            User noName = new User { Username = "  ", Role = User.RoleUser, PasswordHash = PasswordHasher.Hash(TestDb.GoodPassword) };

            Assert.Throws<BusinessRuleException>(() => UserRepository.Insert(noHash));
            Assert.Throws<BusinessRuleException>(() => UserRepository.Insert(badRole));
            Assert.Throws<BusinessRuleException>(() => UserRepository.Insert(noName));
        }

        // ------------------------------------------------------------------ unique username

        [Fact]
        public void Insert_with_an_existing_username_is_refused_with_a_friendly_error()
        {
            User first = TestDb.InsertUser();
            try
            {
                // Same name in upper case: usernames are unique without looking at the case.
                User duplicate = new User { Username = first.Username.ToUpperInvariant(), Role = User.RoleUser };

                BusinessRuleException ex = Assert.Throws<BusinessRuleException>(
                    () => AuthService.CreateUser(duplicate, TestDb.GoodPassword));

                Assert.Contains("already taken", ex.Message);
                Assert.True(UserRepository.UsernameExists(first.Username, 0));
                Assert.False(UserRepository.UsernameExists(first.Username, first.UserID));  // own row is ignored
            }
            finally
            {
                TestDb.RemoveUser(first.UserID);
            }
        }

        [Fact]
        public void Update_to_an_existing_username_is_refused()
        {
            User first = TestDb.InsertUser();
            User second = TestDb.InsertUser();
            try
            {
                second.Username = first.Username;

                BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() => UserRepository.Update(second));
                Assert.Contains("already taken", ex.Message);
            }
            finally
            {
                TestDb.RemoveUser(first.UserID);
                TestDb.RemoveUser(second.UserID);
            }
        }

        [Fact]
        public void Database_itself_also_rejects_a_duplicate_username()
        {
            User first = TestDb.InsertUser();
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                    "INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES (@Username, 'x', 'User')",
                    Db.P("@Username", first.Username)));

                Assert.True(Db.IsUniqueViolation(ex));
                Assert.False(Db.IsForeignKeyViolation(ex));
            }
            finally
            {
                TestDb.RemoveUser(first.UserID);
            }
        }

        [Fact]
        public void One_employee_cannot_have_two_accounts()
        {
            Employee employee = TestDb.InsertEmployee();
            User first = TestDb.InsertUser(User.RoleUser, true, employee.EmployeeID);
            try
            {
                User second = new User { Username = TestDb.Unique("usr"), Role = User.RoleUser, EmployeeID = employee.EmployeeID };

                SqlException ex = Assert.Throws<SqlException>(() => AuthService.CreateUser(second, TestDb.GoodPassword));
                Assert.True(Db.IsUniqueViolation(ex));
            }
            finally
            {
                TestDb.RemoveUser(first.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        // ------------------------------------------------------------------ last administrator rules

        [Fact]
        public void The_last_active_admin_cannot_be_deleted_deactivated_or_demoted()
        {
            // The seed data has exactly one active administrator: "admin".
            Assert.Equal(1, UserRepository.CountActiveAdmins());
            User admin = UserRepository.GetByUsername("admin");

            // Delete
            BusinessRuleException deleteError = Assert.Throws<BusinessRuleException>(() => UserRepository.Delete(admin.UserID));
            Assert.Contains("last active administrator", deleteError.Message);

            // Deactivate
            User deactivated = Copy(admin);
            deactivated.IsActive = false;
            Assert.Throws<BusinessRuleException>(() => UserRepository.Update(deactivated));

            // Demote to the User role
            User demoted = Copy(admin);
            demoted.Role = User.RoleUser;
            Assert.Throws<BusinessRuleException>(() => UserRepository.Update(demoted));

            // Nothing changed.
            User after = UserRepository.GetById(admin.UserID);
            Assert.NotNull(after);
            Assert.True(after.IsActive);
            Assert.Equal(User.RoleAdmin, after.Role);
            Assert.Equal(1, UserRepository.CountActiveAdmins());

            // A normal change of the last admin (same role, still active) is allowed.
            Assert.Equal(1, UserRepository.Update(Copy(admin)));
        }

        [Fact]
        public void An_admin_can_be_demoted_deactivated_or_deleted_while_another_admin_exists()
        {
            int adminsBefore = UserRepository.CountActiveAdmins();
            User demoteMe = TestDb.InsertUser(User.RoleAdmin);
            User deactivateMe = TestDb.InsertUser(User.RoleAdmin);
            User deleteMe = TestDb.InsertUser(User.RoleAdmin);
            try
            {
                Assert.Equal(adminsBefore + 3, UserRepository.CountActiveAdmins());

                demoteMe.Role = User.RoleUser;
                Assert.Equal(1, UserRepository.Update(demoteMe));

                deactivateMe.IsActive = false;
                Assert.Equal(1, UserRepository.Update(deactivateMe));

                Assert.Equal(1, UserRepository.Delete(deleteMe.UserID));

                Assert.Equal(adminsBefore, UserRepository.CountActiveAdmins());
            }
            finally
            {
                TestDb.RemoveUser(demoteMe.UserID);
                TestDb.RemoveUser(deactivateMe.UserID);
                TestDb.RemoveUser(deleteMe.UserID);
            }
        }

        [Fact]
        public void Two_admins_cannot_remove_each_other_at_the_same_moment()
        {
            // For this test A and B must be the ONLY active administrators, so the
            // other ones are switched off for a moment and restored in "finally".
            User a = TestDb.InsertUser(User.RoleAdmin);
            User b = TestDb.InsertUser(User.RoleAdmin);
            DataTable others = Db.Query(
                "SELECT UserID FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1 AND UserID NOT IN (@A, @B)",
                Db.P("@A", a.UserID), Db.P("@B", b.UserID));
            try
            {
                foreach (DataRow row in others.Rows)
                {
                    Db.Execute("UPDATE dbo.Users SET IsActive = 0 WHERE UserID = @Id", Db.P("@Id", (int)row["UserID"]));
                }

                for (int round = 1; round <= 25; round++)
                {
                    Db.Execute("UPDATE dbo.Users SET Role = 'Admin', IsActive = 1 WHERE UserID IN (@A, @B)",
                        Db.P("@A", a.UserID), Db.P("@B", b.UserID));
                    Assert.Equal(2, UserRepository.CountActiveAdmins());

                    // Two threads start together: one demotes A, the other deactivates B.
                    User demoteA = Copy(a);
                    demoteA.Role = User.RoleUser;
                    User deactivateB = Copy(b);
                    deactivateB.IsActive = false;

                    List<Exception> errors = new List<Exception>();
                    using (Barrier startTogether = new Barrier(2))
                    {
                        Thread first = new Thread(() => RunTogether(startTogether, errors, () => UserRepository.Update(demoteA)));
                        Thread second = new Thread(() => RunTogether(startTogether, errors, () => UserRepository.Update(deactivateB)));
                        first.Start();
                        second.Start();
                        first.Join();
                        second.Join();
                    }

                    // Exactly one of the two was refused, and one administrator is left.
                    Exception error = Assert.Single(errors);
                    Assert.IsType<BusinessRuleException>(error);
                    Assert.Equal(1, UserRepository.CountActiveAdmins());
                }
            }
            finally
            {
                foreach (DataRow row in others.Rows)
                {
                    Db.Execute("UPDATE dbo.Users SET IsActive = 1 WHERE UserID = @Id", Db.P("@Id", (int)row["UserID"]));
                }
                TestDb.RemoveUser(a.UserID);
                TestDb.RemoveUser(b.UserID);
            }
        }

        // Waits until both threads are ready, runs the action and remembers an exception.
        private static void RunTogether(Barrier startTogether, List<Exception> errors, Action action)
        {
            try
            {
                startTogether.SignalAndWait();
                action();
            }
            catch (Exception ex)
            {
                lock (errors)
                {
                    errors.Add(ex);
                }
            }
        }

        [Fact]
        public void An_admin_linked_to_an_inactive_employee_does_not_count()
        {
            int adminsBefore = UserRepository.CountActiveAdmins();
            Employee employee = TestDb.InsertEmployee("Manager", true);
            User admin = TestDb.InsertUser(User.RoleAdmin, true, employee.EmployeeID);
            try
            {
                Assert.Equal(adminsBefore + 1, UserRepository.CountActiveAdmins());

                // Allowed, because the seeded administrator is still there.
                employee.IsActive = false;
                Assert.Equal(1, EmployeeRepository.Update(employee));
                Assert.Equal(adminsBefore, UserRepository.CountActiveAdmins());
            }
            finally
            {
                TestDb.RemoveUser(admin.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void The_employee_of_the_last_admin_cannot_be_made_inactive()
        {
            // The seeded "admin" is the only administrator and is linked to the manager.
            Assert.Equal(1, UserRepository.CountActiveAdmins());
            User admin = UserRepository.GetByUsername("admin");
            Employee manager = EmployeeRepository.GetById(admin.EmployeeID.Value);

            manager.IsActive = false;
            BusinessRuleException error = Assert.Throws<BusinessRuleException>(() => EmployeeRepository.Update(manager));
            Assert.Contains("last administrator", error.Message);

            // Rolled back: nothing changed.
            Assert.True(EmployeeRepository.GetById(manager.EmployeeID).IsActive);
            Assert.Equal(1, UserRepository.CountActiveAdmins());
            Assert.True(AuthService.Login("admin", "Admin@123").Success);

            // Other changes of the same employee are still possible.
            manager.IsActive = true;
            Assert.Equal(1, EmployeeRepository.Update(manager));
        }

        [Fact]
        public void An_inactive_admin_does_not_count_and_can_be_deleted()
        {
            int adminsBefore = UserRepository.CountActiveAdmins();
            User inactiveAdmin = TestDb.InsertUser(User.RoleAdmin, false);
            try
            {
                Assert.Equal(adminsBefore, UserRepository.CountActiveAdmins());
                Assert.Equal(1, UserRepository.Delete(inactiveAdmin.UserID));
            }
            finally
            {
                TestDb.RemoveUser(inactiveAdmin.UserID);
            }
        }

        [Fact]
        public void A_user_cannot_delete_their_own_account()
        {
            User me = TestDb.InsertUser(User.RoleAdmin);
            try
            {
                Session.Login(UserRepository.GetById(me.UserID));

                BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() => UserRepository.Delete(me.UserID));

                Assert.Contains("logged in", ex.Message);
                Assert.NotNull(UserRepository.GetById(me.UserID));
            }
            finally
            {
                Session.Logout();
                TestDb.RemoveUser(me.UserID);
            }
        }

        // ------------------------------------------------------------------ grid queries

        [Fact]
        public void GetAll_returns_the_grid_columns_with_the_employee_name()
        {
            DataTable table = UserRepository.GetAll();

            foreach (string column in new[] { "UserID", "Username", "Role", "Employee", "Active", "Last Login", "Locked Until" })
            {
                Assert.True(table.Columns.Contains(column), "missing column " + column);
            }
            Assert.False(table.Columns.Contains("PasswordHash"));   // the hash is never shown in a grid

            DataRow admin = table.Select("Username = 'admin'").Single();
            Assert.Equal("Admin", admin["Role"]);
            Assert.False(string.IsNullOrEmpty(Convert.ToString(admin["Employee"])));
            Assert.True(table.Rows.Count >= 2);
        }

        [Fact]
        public void Search_filters_by_text_role_and_active()
        {
            Employee employee = TestDb.InsertEmployee();
            User activeUser = TestDb.InsertUser(User.RoleUser, true, employee.EmployeeID);
            User inactiveAdmin = TestDb.InsertUser(User.RoleAdmin, false);
            try
            {
                // By username (part of it, different case)
                DataTable byName = UserRepository.Search(activeUser.Username.Substring(2).ToUpperInvariant(), "", false);
                Assert.Single(byName.Rows);
                Assert.Equal(activeUser.UserID, byName.Rows[0]["UserID"]);

                // By the name of the linked employee
                DataTable byEmployee = UserRepository.Search(employee.LastName, null, false);
                Assert.Single(byEmployee.Rows);
                Assert.Equal(employee.FullName, byEmployee.Rows[0]["Employee"]);

                // By role
                DataTable admins = UserRepository.Search("", User.RoleAdmin, false);
                Assert.All(admins.Rows.Cast<DataRow>(), row => Assert.Equal("Admin", row["Role"]));
                Assert.Contains(admins.Rows.Cast<DataRow>(), row => (int)row["UserID"] == inactiveAdmin.UserID);
                Assert.DoesNotContain(admins.Rows.Cast<DataRow>(), row => (int)row["UserID"] == activeUser.UserID);

                // Active only
                DataTable activeAdmins = UserRepository.Search("", User.RoleAdmin, true);
                Assert.All(activeAdmins.Rows.Cast<DataRow>(), row => Assert.True((bool)row["Active"]));
                Assert.DoesNotContain(activeAdmins.Rows.Cast<DataRow>(), row => (int)row["UserID"] == inactiveAdmin.UserID);

                // Text + role that do not match together
                Assert.Empty(UserRepository.Search(activeUser.Username, User.RoleAdmin, false).Rows);

                // No filter = everything
                Assert.Equal(UserRepository.GetAll().Rows.Count, UserRepository.Search("", "", false).Rows.Count);
            }
            finally
            {
                TestDb.RemoveUser(activeUser.UserID);
                TestDb.RemoveUser(inactiveAdmin.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Theory]
        [InlineData("%")]
        [InlineData("_")]
        [InlineData("[")]
        [InlineData("' OR 1=1 --")]
        public void Search_treats_special_characters_as_normal_text(string text)
        {
            // None of the usernames or employee names contains these characters.
            Assert.Empty(UserRepository.Search(text, "", false).Rows);
        }

        [Fact]
        public void Locked_until_is_only_shown_while_the_lock_is_active()
        {
            User user = TestDb.InsertUser();
            try
            {
                UserRepository.RegisterFailedLogin(user.UserID, 1, 5);      // locks at the first failure
                DataRow locked = UserRepository.Search(user.Username, "", false).Rows[0];
                Assert.NotEqual(DBNull.Value, locked["Locked Until"]);

                Db.Execute("UPDATE dbo.Users SET LockedUntil = DATEADD(MINUTE, -1, SYSDATETIME()) WHERE UserID = @UserID",
                    Db.P("@UserID", user.UserID));
                DataRow expired = UserRepository.Search(user.Username, "", false).Rows[0];
                Assert.Equal(DBNull.Value, expired["Locked Until"]);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
            }
        }

        [Fact]
        public void GetEmployeesWithoutAccount_hides_linked_employees_except_for_the_edited_account()
        {
            Employee free = TestDb.InsertEmployee();
            Employee linked = TestDb.InsertEmployee();
            Employee inactive = TestDb.InsertEmployee("Cashier", false);
            User user = TestDb.InsertUser(User.RoleUser, true, linked.EmployeeID);
            try
            {
                DataTable forNewAccount = UserRepository.GetEmployeesWithoutAccount(0);
                Assert.True(forNewAccount.Columns.Contains("EmployeeID"));
                Assert.True(forNewAccount.Columns.Contains("FullName"));
                Assert.Contains(forNewAccount.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == free.EmployeeID);
                Assert.DoesNotContain(forNewAccount.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == linked.EmployeeID);
                Assert.DoesNotContain(forNewAccount.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == inactive.EmployeeID);

                DataTable forThisAccount = UserRepository.GetEmployeesWithoutAccount(user.UserID);
                Assert.Contains(forThisAccount.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == linked.EmployeeID);
                Assert.Contains(forThisAccount.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == free.EmployeeID);
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
                TestDb.RemoveEmployee(free.EmployeeID);
                TestDb.RemoveEmployee(linked.EmployeeID);
                TestDb.RemoveEmployee(inactive.EmployeeID);
            }
        }

        private static User Copy(User source)
        {
            return new User
            {
                UserID = source.UserID,
                Username = source.Username,
                Role = source.Role,
                EmployeeID = source.EmployeeID,
                IsActive = source.IsActive
            };
        }
    }
}
