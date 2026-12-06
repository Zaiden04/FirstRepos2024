using PharmacyManagement.Data;
using PharmacyManagement.Models;
using PharmacyManagement.Security;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>
    /// Created once for all database tests. Points the data layer at the test
    /// database named in the PHARMACY_TEST_CONN environment variable.
    /// The database must have been created with database/01 and 02 scripts.
    /// </summary>
    public class DatabaseFixture
    {
        public DatabaseFixture()
        {
            string connectionString = Environment.GetEnvironmentVariable("PHARMACY_TEST_CONN");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "The database tests need the environment variable PHARMACY_TEST_CONN. "
                    + "Set it to the connection string of a TEST copy of PharmacyDB "
                    + "(created with database/01_create_database.sql and 02_seed_data.sql).");
            }

            Db.ConnectionString = connectionString;

            string error;
            if (!Db.TestConnection(out error))
            {
                throw new InvalidOperationException("Cannot connect to the test database: " + error);
            }
        }
    }

    /// <summary>
    /// All test classes marked [Collection("Database")] share the fixture and
    /// run one after the other (never in parallel) against the same database.
    /// </summary>
    [CollectionDefinition("Database")]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
    }

    /// <summary>Helpers for creating unique test rows.</summary>
    public static class TestDb
    {
        /// <summary>A password that satisfies the policy.</summary>
        public const string GoodPassword = "Test@1234";

        /// <summary>Returns e.g. "emp_3f2a9c1b7d4e" - unique for every call.</summary>
        public static string Unique(string prefix)
        {
            return prefix + "_" + Guid.NewGuid().ToString("N").Substring(0, 12);
        }

        /// <summary>Builds (does not save) a valid employee with a unique last name and e-mail.</summary>
        public static Employee NewEmployee(string position = "Cashier", bool isActive = true)
        {
            string unique = Unique("emp");
            return new Employee
            {
                FirstName = "Test",
                LastName = unique,
                Gender = "F",
                Position = position,
                Phone = "+961 3 123 456",
                Email = unique + "@test.example",
                HireDate = new DateTime(2024, 1, 15),
                Salary = 1234.50m,
                IsActive = isActive
            };
        }

        /// <summary>Saves a new employee and returns it with its EmployeeID.</summary>
        public static Employee InsertEmployee(string position = "Cashier", bool isActive = true)
        {
            Employee employee = NewEmployee(position, isActive);
            employee.EmployeeID = EmployeeRepository.Insert(employee);
            return employee;
        }

        /// <summary>Saves a new account (password = GoodPassword unless given) and returns it with its UserID.</summary>
        public static User InsertUser(string role = User.RoleUser, bool isActive = true, int? employeeId = null, string password = GoodPassword)
        {
            User user = new User
            {
                Username = Unique("usr"),
                Role = role,
                IsActive = isActive,
                EmployeeID = employeeId
            };
            AuthService.CreateUser(user, password);
            return user;
        }

        /// <summary>Removes a test account directly (no business rules), ignoring a missing row.</summary>
        public static void RemoveUser(int userId)
        {
            Db.Execute("DELETE FROM dbo.Users WHERE UserID = @UserID", Db.P("@UserID", userId));
        }

        /// <summary>Removes a test employee directly, ignoring a missing row.</summary>
        public static void RemoveEmployee(int employeeId)
        {
            Db.Execute("DELETE FROM dbo.Employees WHERE EmployeeID = @EmployeeID", Db.P("@EmployeeID", employeeId));
        }
    }
}
