using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class EmployeeRepositoryTests
    {
        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Employee employee = TestDb.NewEmployee("Pharmacist");
            employee.EmployeeID = EmployeeRepository.Insert(employee);
            try
            {
                Assert.True(employee.EmployeeID > 0);

                Employee loaded = EmployeeRepository.GetById(employee.EmployeeID);
                Assert.NotNull(loaded);
                Assert.Equal("Test", loaded.FirstName);
                Assert.Equal(employee.LastName, loaded.LastName);
                Assert.Equal("F", loaded.Gender);
                Assert.Equal("Pharmacist", loaded.Position);
                Assert.Equal("+961 3 123 456", loaded.Phone);
                Assert.Equal(employee.Email, loaded.Email);
                Assert.Equal(new DateTime(2024, 1, 15), loaded.HireDate);
                Assert.Equal(1234.50m, loaded.Salary);
                Assert.True(loaded.IsActive);
                Assert.Equal("Test " + employee.LastName, loaded.FullName);
            }
            finally
            {
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Empty_phone_and_email_are_stored_as_null()
        {
            Employee first = TestDb.NewEmployee();
            first.Phone = "";
            first.Email = "   ";
            Employee second = TestDb.NewEmployee();
            second.Phone = null;
            second.Email = "";
            first.EmployeeID = EmployeeRepository.Insert(first);
            second.EmployeeID = EmployeeRepository.Insert(second);  // two empty e-mails do not clash with the unique index
            try
            {
                Employee loaded = EmployeeRepository.GetById(first.EmployeeID);
                Assert.Null(loaded.Phone);
                Assert.Null(loaded.Email);
            }
            finally
            {
                TestDb.RemoveEmployee(first.EmployeeID);
                TestDb.RemoveEmployee(second.EmployeeID);
            }
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(EmployeeRepository.GetById(-1));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Employee employee = TestDb.InsertEmployee();
            try
            {
                string newLastName = TestDb.Unique("changed");
                employee.FirstName = "Updated";
                employee.LastName = newLastName;
                employee.Gender = "M";
                employee.Position = "Manager";
                employee.Phone = "+961 70 999 888";
                employee.Email = newLastName + "@test.example";
                employee.HireDate = new DateTime(2020, 5, 20);
                employee.Salary = 2750.25m;
                employee.IsActive = false;

                int rows = EmployeeRepository.Update(employee);

                Assert.Equal(1, rows);
                Employee loaded = EmployeeRepository.GetById(employee.EmployeeID);
                Assert.Equal("Updated", loaded.FirstName);
                Assert.Equal(newLastName, loaded.LastName);
                Assert.Equal("M", loaded.Gender);
                Assert.Equal("Manager", loaded.Position);
                Assert.Equal("+961 70 999 888", loaded.Phone);
                Assert.Equal(newLastName + "@test.example", loaded.Email);
                Assert.Equal(new DateTime(2020, 5, 20), loaded.HireDate);
                Assert.Equal(2750.25m, loaded.Salary);
                Assert.False(loaded.IsActive);
            }
            finally
            {
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Update_of_a_missing_employee_returns_zero()
        {
            Employee ghost = TestDb.NewEmployee();
            ghost.EmployeeID = -1;

            Assert.Equal(0, EmployeeRepository.Update(ghost));
        }

        [Fact]
        public void Delete_removes_the_employee()
        {
            Employee employee = TestDb.InsertEmployee();

            Assert.Equal(1, EmployeeRepository.Delete(employee.EmployeeID));
            Assert.Null(EmployeeRepository.GetById(employee.EmployeeID));
            Assert.Equal(0, EmployeeRepository.Delete(employee.EmployeeID));
        }

        // ------------------------------------------------------------------ constraints

        [Fact]
        public void Delete_of_an_employee_with_a_user_account_fails_with_a_foreign_key_error()
        {
            Employee employee = TestDb.InsertEmployee();
            User user = TestDb.InsertUser(User.RoleUser, true, employee.EmployeeID);
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => EmployeeRepository.Delete(employee.EmployeeID));

                Assert.Equal(547, ex.Number);
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.False(Db.IsUniqueViolation(ex));
                Assert.NotNull(EmployeeRepository.GetById(employee.EmployeeID));    // still there
            }
            finally
            {
                TestDb.RemoveUser(user.UserID);
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Delete_of_an_employee_with_sales_fails_with_a_foreign_key_error()
        {
            Employee employee = TestDb.InsertEmployee();
            int saleId = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Sales (EmployeeID, PaymentMethod) VALUES (@EmployeeID, 'Cash');
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@EmployeeID", employee.EmployeeID)));
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => EmployeeRepository.Delete(employee.EmployeeID));

                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.NotNull(EmployeeRepository.GetById(employee.EmployeeID));
            }
            finally
            {
                Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @SaleID", Db.P("@SaleID", saleId));
                TestDb.RemoveEmployee(employee.EmployeeID);
            }
        }

        [Fact]
        public void Seeded_manager_cannot_be_deleted_because_the_admin_account_uses_it()
        {
            int managerId = UserRepository.GetByUsername("admin").EmployeeID.Value;

            SqlException ex = Assert.Throws<SqlException>(() => EmployeeRepository.Delete(managerId));

            Assert.True(Db.IsForeignKeyViolation(ex));
        }

        [Fact]
        public void Duplicate_email_is_rejected_by_the_unique_index()
        {
            Employee first = TestDb.InsertEmployee();
            try
            {
                Employee second = TestDb.NewEmployee();
                second.Email = first.Email;

                SqlException ex = Assert.Throws<SqlException>(() => EmployeeRepository.Insert(second));
                Assert.True(Db.IsUniqueViolation(ex));
            }
            finally
            {
                TestDb.RemoveEmployee(first.EmployeeID);
            }
        }

        [Fact]
        public void Invalid_gender_and_negative_salary_are_rejected_by_check_constraints()
        {
            Employee badGender = TestDb.NewEmployee();
            badGender.Gender = "X";
            Employee badSalary = TestDb.NewEmployee();
            badSalary.Salary = -1m;

            Assert.Equal(547, Assert.Throws<SqlException>(() => EmployeeRepository.Insert(badGender)).Number);
            Assert.Equal(547, Assert.Throws<SqlException>(() => EmployeeRepository.Insert(badSalary)).Number);
        }

        // ------------------------------------------------------------------ grid queries

        [Fact]
        public void GetAll_returns_the_grid_columns_and_the_seeded_employees()
        {
            DataTable table = EmployeeRepository.GetAll();

            foreach (string column in new[] { "EmployeeID", "First Name", "Last Name", "Gender", "Position", "Phone", "Email", "Hire Date", "Salary", "Active" })
            {
                Assert.True(table.Columns.Contains(column), "missing column " + column);
            }
            Assert.True(table.Rows.Count >= 6);
            Assert.All(table.Rows.Cast<DataRow>(), row => Assert.Contains(Convert.ToString(row["Gender"]), new[] { "Male", "Female" }));
        }

        [Fact]
        public void Search_filters_by_text_position_and_active()
        {
            Employee activeCashier = TestDb.InsertEmployee("Cashier", true);
            Employee inactivePharmacist = TestDb.InsertEmployee("Pharmacist", false);
            try
            {
                // By part of the last name, different case
                DataTable byName = EmployeeRepository.Search(activeCashier.LastName.ToUpperInvariant().Substring(1), "", false);
                Assert.Single(byName.Rows);
                Assert.Equal(activeCashier.EmployeeID, byName.Rows[0]["EmployeeID"]);

                // By full name "First Last"
                Assert.Single(EmployeeRepository.Search("Test " + activeCashier.LastName, "", false).Rows);

                // By e-mail
                Assert.Single(EmployeeRepository.Search(inactivePharmacist.Email, null, false).Rows);

                // By position
                DataTable pharmacists = EmployeeRepository.Search("", "Pharmacist", false);
                Assert.All(pharmacists.Rows.Cast<DataRow>(), row => Assert.Equal("Pharmacist", row["Position"]));
                Assert.Contains(pharmacists.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == inactivePharmacist.EmployeeID);

                // Active only
                DataTable activePharmacists = EmployeeRepository.Search("", "Pharmacist", true);
                Assert.All(activePharmacists.Rows.Cast<DataRow>(), row => Assert.True((bool)row["Active"]));
                Assert.DoesNotContain(activePharmacists.Rows.Cast<DataRow>(), row => (int)row["EmployeeID"] == inactivePharmacist.EmployeeID);

                // Text and position that do not match together
                Assert.Empty(EmployeeRepository.Search(activeCashier.LastName, "Pharmacist", false).Rows);

                // No filter = everything
                Assert.Equal(EmployeeRepository.GetAll().Rows.Count, EmployeeRepository.Search("", "", false).Rows.Count);
            }
            finally
            {
                TestDb.RemoveEmployee(activeCashier.EmployeeID);
                TestDb.RemoveEmployee(inactivePharmacist.EmployeeID);
            }
        }

        [Theory]
        [InlineData("%")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DROP TABLE Employees; --")]
        public void Search_treats_special_characters_as_normal_text(string text)
        {
            Assert.Empty(EmployeeRepository.Search(text, "", false).Rows);
            Assert.True(EmployeeRepository.GetAll().Rows.Count >= 6);      // the table is still there
        }

        [Fact]
        public void GetLookup_lists_only_active_employees_with_id_and_full_name()
        {
            Employee active = TestDb.InsertEmployee("Cashier", true);
            Employee inactive = TestDb.InsertEmployee("Cashier", false);
            try
            {
                DataTable lookup = EmployeeRepository.GetLookup();

                Assert.Equal(2, lookup.Columns.Count);
                Assert.True(lookup.Columns.Contains("EmployeeID"));
                Assert.True(lookup.Columns.Contains("FullName"));

                DataRow row = lookup.Rows.Cast<DataRow>().Single(r => (int)r["EmployeeID"] == active.EmployeeID);
                Assert.Equal(active.FullName, row["FullName"]);
                Assert.DoesNotContain(lookup.Rows.Cast<DataRow>(), r => (int)r["EmployeeID"] == inactive.EmployeeID);
            }
            finally
            {
                TestDb.RemoveEmployee(active.EmployeeID);
                TestDb.RemoveEmployee(inactive.EmployeeID);
            }
        }
    }
}
