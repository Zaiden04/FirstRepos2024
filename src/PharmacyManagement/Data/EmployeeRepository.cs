using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>All SQL for the Employees table.</summary>
    public static class EmployeeRepository
    {
        // Columns shown in the grid. The aliases become the column headers.
        private const string GridSelect = @"
            SELECT e.EmployeeID,
                   e.FirstName AS [First Name],
                   e.LastName  AS [Last Name],
                   CASE e.Gender WHEN 'M' THEN 'Male' ELSE 'Female' END AS Gender,
                   e.Position,
                   e.Phone,
                   e.Email,
                   e.HireDate  AS [Hire Date],
                   e.Salary,
                   e.IsActive  AS Active
            FROM dbo.Employees e";

        /// <summary>All employees, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY e.LastName, e.FirstName");
        }

        /// <summary>
        /// Employees filtered for the grid.
        /// text       : part of the name, phone or e-mail ("" = no text filter)
        /// position   : exact position ("" or null = all positions)
        /// activeOnly : true = hide inactive employees
        /// </summary>
        public static DataTable Search(string text, string position, bool activeOnly)
        {
            string sql = GridSelect + @"
            WHERE (@Text = '' OR e.FirstName + ' ' + e.LastName LIKE @Pattern
                              OR e.Phone LIKE @Pattern
                              OR e.Email LIKE @Pattern)
              AND (@Position = '' OR e.Position = @Position)
              AND (@ActiveOnly = 0 OR e.IsActive = 1)
            ORDER BY e.LastName, e.FirstName";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                Db.P("@Position", (position ?? "").Trim()),
                Db.P("@ActiveOnly", activeOnly));
        }

        /// <summary>One employee, or null when the id does not exist. Uses a SqlDataReader.</summary>
        public static Employee GetById(int employeeId)
        {
            const string sql = @"
                SELECT EmployeeID, FirstName, LastName, Gender, Position, Phone, Email, HireDate, Salary, IsActive
                FROM dbo.Employees
                WHERE EmployeeID = @EmployeeID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@EmployeeID", employeeId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Employee employee = new Employee();
                    employee.EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                    employee.FirstName = reader.GetString(reader.GetOrdinal("FirstName"));
                    employee.LastName = reader.GetString(reader.GetOrdinal("LastName"));
                    employee.Gender = reader.GetString(reader.GetOrdinal("Gender"));
                    employee.Position = reader.GetString(reader.GetOrdinal("Position"));
                    employee.Phone = reader["Phone"] as string;     // "as string" gives null for a NULL column
                    employee.Email = reader["Email"] as string;
                    employee.HireDate = reader.GetDateTime(reader.GetOrdinal("HireDate"));
                    employee.Salary = reader.GetDecimal(reader.GetOrdinal("Salary"));
                    employee.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                    return employee;
                }
            }
        }

        /// <summary>Adds an employee and returns the new EmployeeID.</summary>
        public static int Insert(Employee employee)
        {
            const string sql = @"
                INSERT INTO dbo.Employees (FirstName, LastName, Gender, Position, Phone, Email, HireDate, Salary, IsActive)
                VALUES (@FirstName, @LastName, @Gender, @Position, @Phone, @Email, @HireDate, @Salary, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@FirstName", employee.FirstName),
                Db.P("@LastName", employee.LastName),
                Db.P("@Gender", employee.Gender),
                Db.P("@Position", employee.Position),
                Db.P("@Phone", EmptyToNull(employee.Phone)),
                Db.P("@Email", EmptyToNull(employee.Email)),
                Db.P("@HireDate", employee.HireDate.Date),
                Db.P("@Salary", employee.Salary),
                Db.P("@IsActive", employee.IsActive));

            return Convert.ToInt32(newId);
        }

        /// <summary>
        /// Saves the changes of an existing employee. Returns the number of rows changed (0 or 1).
        /// Throws BusinessRuleException when the change would leave no administrator who can log in.
        /// </summary>
        public static int Update(Employee employee)
        {
            const string sql = @"
                UPDATE dbo.Employees
                SET FirstName = @FirstName,
                    LastName  = @LastName,
                    Gender    = @Gender,
                    Position  = @Position,
                    Phone     = @Phone,
                    Email     = @Email,
                    HireDate  = @HireDate,
                    Salary    = @Salary,
                    IsActive  = @IsActive
                WHERE EmployeeID = @EmployeeID";

            // An inactive employee can no longer log in (see AuthService.Login).
            // So making an employee inactive could lock out the last administrator.
            // To prevent that, the UPDATE runs in a transaction: count the
            // administrators who can log in, make the change, count again, and
            // undo the change when nobody is left.
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                int adminsBefore = UserRepository.CountActiveAdminsLocked(connection, transaction);

                int rows;
                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add(Db.P("@FirstName", employee.FirstName));
                    command.Parameters.Add(Db.P("@LastName", employee.LastName));
                    command.Parameters.Add(Db.P("@Gender", employee.Gender));
                    command.Parameters.Add(Db.P("@Position", employee.Position));
                    command.Parameters.Add(Db.P("@Phone", EmptyToNull(employee.Phone)));
                    command.Parameters.Add(Db.P("@Email", EmptyToNull(employee.Email)));
                    command.Parameters.Add(Db.P("@HireDate", employee.HireDate.Date));
                    command.Parameters.Add(Db.P("@Salary", employee.Salary));
                    command.Parameters.Add(Db.P("@IsActive", employee.IsActive));
                    command.Parameters.Add(Db.P("@EmployeeID", employee.EmployeeID));
                    rows = command.ExecuteNonQuery();
                }

                if (adminsBefore > 0 && UserRepository.CountActiveAdminsLocked(connection, transaction) == 0)
                {
                    transaction.Rollback();
                    throw new BusinessRuleException(
                        "This employee has the last administrator account that can log in, "
                        + "so the employee cannot be made inactive. Give another active account the Admin role first.");
                }

                transaction.Commit();
                return rows;
            }
        }

        /// <summary>
        /// Deletes an employee. SQL Server refuses (error 547) when the employee
        /// still has a user account or sales; the form shows a friendly message.
        /// </summary>
        public static int Delete(int employeeId)
        {
            return Db.Execute("DELETE FROM dbo.Employees WHERE EmployeeID = @EmployeeID",
                Db.P("@EmployeeID", employeeId));
        }

        /// <summary>
        /// Active employees for a ComboBox: columns EmployeeID and FullName.
        /// Use DisplayMember = "FullName" and ValueMember = "EmployeeID".
        /// </summary>
        public static DataTable GetLookup()
        {
            return Db.Query(@"
                SELECT EmployeeID, FirstName + ' ' + LastName AS FullName
                FROM dbo.Employees
                WHERE IsActive = 1
                ORDER BY FirstName, LastName");
        }

        // Optional text columns store NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
