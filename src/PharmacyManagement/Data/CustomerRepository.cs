using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>All SQL for the Customers table.</summary>
    public static class CustomerRepository
    {
        // Columns shown in the grid. The aliases become the column headers.
        private const string GridSelect = @"
            SELECT c.CustomerID,
                   c.FirstName   AS [First Name],
                   c.LastName    AS [Last Name],
                   c.Phone,
                   c.Email,
                   c.Address,
                   c.DateOfBirth AS [Date of Birth],
                   c.IsActive    AS Active
            FROM dbo.Customers c";

        /// <summary>All customers, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY c.LastName, c.FirstName");
        }

        /// <summary>
        /// Customers filtered for the grid.
        /// text       : part of the name, phone or e-mail ("" = no text filter)
        /// activeOnly : true = hide inactive customers
        /// </summary>
        public static DataTable Search(string text, bool activeOnly)
        {
            return Search(text, activeOnly, null);
        }

        /// <summary>
        /// The same search with one more filter:
        /// hasPurchases : true  = only customers with at least one sale,
        ///                false = only customers without a sale,
        ///                null  = all customers.
        /// </summary>
        public static DataTable Search(string text, bool activeOnly, bool? hasPurchases)
        {
            // @HasPurchases is -1 (all), 1 (with) or 0 (without). The CASE gives 1
            // when a sale exists for the customer and 0 when not.
            string sql = GridSelect + @"
            WHERE (@Text = '' OR c.FirstName + ' ' + c.LastName LIKE @Pattern
                              OR c.Phone LIKE @Pattern
                              OR c.Email LIKE @Pattern)
              AND (@ActiveOnly = 0 OR c.IsActive = 1)
              AND (@HasPurchases = -1
                   OR @HasPurchases = CASE WHEN EXISTS (SELECT 1 FROM dbo.Sales s WHERE s.CustomerID = c.CustomerID)
                                           THEN 1 ELSE 0 END)
            ORDER BY c.LastName, c.FirstName";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                Db.P("@ActiveOnly", activeOnly),
                Db.P("@HasPurchases", hasPurchases == null ? -1 : (hasPurchases.Value ? 1 : 0)));
        }

        /// <summary>One customer, or null when the id does not exist. Uses a SqlDataReader.</summary>
        public static Customer GetById(int customerId)
        {
            const string sql = @"
                SELECT CustomerID, FirstName, LastName, Phone, Email, Address, DateOfBirth, IsActive
                FROM dbo.Customers
                WHERE CustomerID = @CustomerID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@CustomerID", customerId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Customer customer = new Customer();
                    customer.CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID"));
                    customer.FirstName = reader.GetString(reader.GetOrdinal("FirstName"));
                    customer.LastName = reader.GetString(reader.GetOrdinal("LastName"));
                    customer.Phone = reader.GetString(reader.GetOrdinal("Phone"));
                    customer.Email = reader["Email"] as string;       // "as string" gives null for a NULL column
                    customer.Address = reader["Address"] as string;
                    customer.DateOfBirth = reader["DateOfBirth"] as DateTime?;
                    customer.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                    return customer;
                }
            }
        }

        /// <summary>Adds a customer and returns the new CustomerID.</summary>
        public static int Insert(Customer customer)
        {
            const string sql = @"
                INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, Address, DateOfBirth, IsActive)
                VALUES (@FirstName, @LastName, @Phone, @Email, @Address, @DateOfBirth, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@FirstName", customer.FirstName),
                Db.P("@LastName", customer.LastName),
                Db.P("@Phone", customer.Phone),
                Db.P("@Email", EmptyToNull(customer.Email)),
                Db.P("@Address", EmptyToNull(customer.Address)),
                Db.P("@DateOfBirth", DateOrNull(customer.DateOfBirth)),
                Db.P("@IsActive", customer.IsActive));

            return Convert.ToInt32(newId);
        }

        /// <summary>Saves the changes of an existing customer. Returns the number of rows changed (0 or 1).</summary>
        public static int Update(Customer customer)
        {
            const string sql = @"
                UPDATE dbo.Customers
                SET FirstName   = @FirstName,
                    LastName    = @LastName,
                    Phone       = @Phone,
                    Email       = @Email,
                    Address     = @Address,
                    DateOfBirth = @DateOfBirth,
                    IsActive    = @IsActive
                WHERE CustomerID = @CustomerID";

            return Db.Execute(sql,
                Db.P("@FirstName", customer.FirstName),
                Db.P("@LastName", customer.LastName),
                Db.P("@Phone", customer.Phone),
                Db.P("@Email", EmptyToNull(customer.Email)),
                Db.P("@Address", EmptyToNull(customer.Address)),
                Db.P("@DateOfBirth", DateOrNull(customer.DateOfBirth)),
                Db.P("@IsActive", customer.IsActive),
                Db.P("@CustomerID", customer.CustomerID));
        }

        /// <summary>
        /// Deletes a customer. SQL Server refuses (error 547) when the customer
        /// still has sales or prescriptions; the form shows a friendly message.
        /// </summary>
        public static int Delete(int customerId)
        {
            return Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID",
                Db.P("@CustomerID", customerId));
        }

        /// <summary>
        /// Active customers for a ComboBox.
        /// Columns: CustomerID, FullName, Phone, DisplayText ("name (phone)").
        /// Use ValueMember = "CustomerID" and DisplayMember = "DisplayText" (or "FullName").
        /// </summary>
        public static DataTable GetLookup()
        {
            return GetLookup(0);
        }

        /// <summary>
        /// Same as GetLookup(), but the customer with the given id is always in the
        /// list, even when inactive. Needed to show an old record of a customer
        /// who was made inactive later.
        /// </summary>
        public static DataTable GetLookup(int includeCustomerId)
        {
            return Db.Query(@"
                SELECT CustomerID,
                       FirstName + ' ' + LastName AS FullName,
                       Phone,
                       FirstName + ' ' + LastName + ' (' + Phone + ')' AS DisplayText
                FROM dbo.Customers
                WHERE IsActive = 1 OR CustomerID = @IncludeCustomerID
                ORDER BY FirstName, LastName",
                Db.P("@IncludeCustomerID", includeCustomerId));
        }

        /// <summary>
        /// Everything a customer bought: one row per medicine on each sale.
        /// JOIN over Sales, SaleItems and Medicines, newest sale first.
        /// </summary>
        public static DataTable GetPurchaseHistory(int customerId)
        {
            return Db.Query(@"
                SELECT s.SaleID,
                       s.SaleDate                 AS [Sale Date],
                       m.MedicineName + ' ' + m.Strength AS Medicine,
                       si.Quantity,
                       si.UnitPrice               AS [Unit Price],
                       si.Quantity * si.UnitPrice AS [Line Total]
                FROM dbo.Sales s
                     INNER JOIN dbo.SaleItems si ON si.SaleID = s.SaleID
                     INNER JOIN dbo.Medicines m  ON m.MedicineID = si.MedicineID
                WHERE s.CustomerID = @CustomerID
                ORDER BY s.SaleDate DESC, s.SaleID DESC, m.MedicineName",
                Db.P("@CustomerID", customerId));
        }

        // Optional text columns store NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        // Only the date part is stored; no date stays NULL.
        private static object DateOrNull(DateTime? value)
        {
            return value.HasValue ? (object)value.Value.Date : null;
        }
    }
}
