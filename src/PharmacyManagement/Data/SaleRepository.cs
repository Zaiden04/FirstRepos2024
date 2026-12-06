using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>
    /// All SQL for the Sales and SaleItems tables.
    ///
    /// A sale touches three tables at once (Sales, SaleItems, Medicines), so
    /// Create, UpdateHeader and Delete each run inside ONE transaction:
    /// either every statement succeeds (Commit) or nothing is changed (Rollback).
    ///
    /// Rule violations (not enough stock, missing prescription, ...) are thrown
    /// as BusinessRuleException with a message written for the end user.
    /// </summary>
    public static class SaleRepository
    {
        /// <summary>The values allowed in the PaymentMethod column.</summary>
        public static readonly string[] PaymentMethods =
        {
            Sale.PaymentCash, Sale.PaymentCard, Sale.PaymentInsurance
        };

        // ------------------------------------------------------------------
        // Reading
        // ------------------------------------------------------------------

        // The SELECT used for the sales grid: Sales joined with Customers and
        // Employees. LEFT JOIN on Customers because a walk-in sale has no customer.
        private const string SelectForGrid = @"
            SELECT s.SaleID,
                   s.SaleDate AS [Date],
                   COALESCE(c.FirstName + ' ' + c.LastName, 'Walk-in customer') AS Customer,
                   e.FirstName + ' ' + e.LastName AS Employee,
                   s.PaymentMethod AS Payment,
                   CASE WHEN s.PrescriptionID IS NULL THEN ''
                        ELSE '#' + CAST(s.PrescriptionID AS VARCHAR(10)) END AS Prescription,
                   (SELECT COUNT(*) FROM dbo.SaleItems si WHERE si.SaleID = s.SaleID) AS Items,
                   s.TotalAmount AS Total
            FROM dbo.Sales s
                 LEFT JOIN dbo.Customers c  ON c.CustomerID = s.CustomerID
                 INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID";

        /// <summary>All sales for the grid, newest first.</summary>
        public static DataTable GetAll()
        {
            return Search(null, null, null, null, null, null);
        }

        /// <summary>
        /// Sales for the grid, filtered. Every filter is optional (null = not used).
        /// from / to : first and last day (both included).
        /// text      : part of the customer name (or "Walk-in customer"), employee
        ///             name, a medicine name on the sale, or the sale number.
        /// </summary>
        public static DataTable Search(DateTime? from, DateTime? to, int? customerId, int? employeeId,
            string paymentMethod, string text)
        {
            // "to" is a day; the sale date also has a time, so the upper limit
            // is "before the start of the next day".
            object fromDate = from.HasValue ? (object)from.Value.Date : null;
            object toExclusive = to.HasValue ? (object)to.Value.Date.AddDays(1) : null;

            bool hasText = !string.IsNullOrWhiteSpace(text);
            bool hasPayment = !string.IsNullOrWhiteSpace(paymentMethod);

            // Typed parameters, so a NULL filter still has a clear data type.
            SqlParameter fromParameter = new SqlParameter("@From", SqlDbType.DateTime2) { Value = fromDate ?? DBNull.Value };
            SqlParameter toParameter = new SqlParameter("@ToExclusive", SqlDbType.DateTime2) { Value = toExclusive ?? DBNull.Value };
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int) { Value = (object)customerId ?? DBNull.Value };
            SqlParameter employeeParameter = new SqlParameter("@EmployeeID", SqlDbType.Int) { Value = (object)employeeId ?? DBNull.Value };
            SqlParameter paymentParameter = new SqlParameter("@Payment", SqlDbType.NVarChar, 10) { Value = hasPayment ? (object)paymentMethod.Trim() : DBNull.Value };
            SqlParameter hasTextParameter = new SqlParameter("@HasText", SqlDbType.Bit) { Value = hasText };
            SqlParameter textParameter = new SqlParameter("@Text", SqlDbType.NVarChar, 200) { Value = Db.LikePattern(text) };

            return Db.Query(SelectForGrid + @"
                WHERE (@From IS NULL        OR s.SaleDate >= @From)
                  AND (@ToExclusive IS NULL OR s.SaleDate <  @ToExclusive)
                  AND (@CustomerID IS NULL  OR s.CustomerID = @CustomerID)
                  AND (@EmployeeID IS NULL  OR s.EmployeeID = @EmployeeID)
                  AND (@Payment IS NULL     OR s.PaymentMethod = @Payment)
                  AND (@HasText = 0
                       OR COALESCE(c.FirstName + ' ' + c.LastName, 'Walk-in customer') LIKE @Text
                       OR e.FirstName + ' ' + e.LastName LIKE @Text
                       OR CAST(s.SaleID AS NVARCHAR(10)) LIKE @Text
                       OR EXISTS (SELECT 1
                                  FROM dbo.SaleItems si
                                       INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                                  WHERE si.SaleID = s.SaleID AND m.MedicineName LIKE @Text))
                ORDER BY s.SaleDate DESC, s.SaleID DESC",
                fromParameter, toParameter, customerParameter, employeeParameter,
                paymentParameter, hasTextParameter, textParameter);
        }

        /// <summary>
        /// The lines of one sale for a grid: SaleItems joined with Medicines.
        /// Columns: SaleItemID, MedicineID, Medicine, Quantity, [Unit Price], [Line Total].
        /// </summary>
        public static DataTable GetItems(int saleId)
        {
            return Db.Query(@"
                SELECT si.SaleItemID,
                       si.MedicineID,
                       m.MedicineName + ' ' + m.Strength + ' (' + m.DosageForm + ')' AS Medicine,
                       si.Quantity,
                       si.UnitPrice               AS [Unit Price],
                       si.Quantity * si.UnitPrice AS [Line Total]
                FROM dbo.SaleItems si
                     INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                WHERE si.SaleID = @SaleID
                ORDER BY m.MedicineName, m.Strength",
                Db.P("@SaleID", saleId));
        }

        /// <summary>
        /// Reads one sale with its lines (SqlDataReader). Returns null when it does not exist.
        /// </summary>
        public static Sale GetById(int saleId)
        {
            using (SqlConnection connection = Db.Open())
            {
                Sale sale = null;

                // 1. The header.
                using (SqlCommand command = new SqlCommand(@"
                    SELECT s.SaleID, s.SaleDate, s.CustomerID, s.EmployeeID, s.PrescriptionID,
                           s.PaymentMethod, s.TotalAmount,
                           COALESCE(c.FirstName + ' ' + c.LastName, 'Walk-in customer') AS CustomerName,
                           e.FirstName + ' ' + e.LastName AS EmployeeName
                    FROM dbo.Sales s
                         LEFT JOIN dbo.Customers c  ON c.CustomerID = s.CustomerID
                         INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
                    WHERE s.SaleID = @SaleID", connection))
                {
                    command.Parameters.Add(Db.P("@SaleID", saleId));
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            sale = new Sale();
                            sale.SaleID = (int)reader["SaleID"];
                            sale.SaleDate = (DateTime)reader["SaleDate"];
                            sale.CustomerID = reader["CustomerID"] == DBNull.Value ? (int?)null : (int)reader["CustomerID"];
                            sale.EmployeeID = (int)reader["EmployeeID"];
                            sale.PrescriptionID = reader["PrescriptionID"] == DBNull.Value ? (int?)null : (int)reader["PrescriptionID"];
                            sale.PaymentMethod = (string)reader["PaymentMethod"];
                            sale.TotalAmount = (decimal)reader["TotalAmount"];
                            sale.CustomerName = (string)reader["CustomerName"];
                            sale.EmployeeName = (string)reader["EmployeeName"];
                        }
                    }
                }

                if (sale == null)
                {
                    return null;
                }

                // 2. The lines.
                using (SqlCommand command = new SqlCommand(@"
                    SELECT si.SaleItemID, si.SaleID, si.MedicineID, si.Quantity, si.UnitPrice,
                           m.MedicineName + ' ' + m.Strength AS MedicineName
                    FROM dbo.SaleItems si
                         INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                    WHERE si.SaleID = @SaleID
                    ORDER BY si.SaleItemID", connection))
                {
                    command.Parameters.Add(Db.P("@SaleID", saleId));
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SaleItem item = new SaleItem();
                            item.SaleItemID = (int)reader["SaleItemID"];
                            item.SaleID = (int)reader["SaleID"];
                            item.MedicineID = (int)reader["MedicineID"];
                            item.Quantity = (int)reader["Quantity"];
                            item.UnitPrice = (decimal)reader["UnitPrice"];
                            item.MedicineName = (string)reader["MedicineName"];
                            sale.Items.Add(item);
                        }
                    }
                }

                return sale;
            }
        }

        // ------------------------------------------------------------------
        // Create
        // ------------------------------------------------------------------

        /// <summary>
        /// Saves a complete sale in ONE transaction:
        ///   1. checks the header (employee, customer, payment method);
        ///   2. locks and checks every medicine (active, not expired, enough stock)
        ///      and takes its CURRENT price from the database - the UnitPrice in
        ///      the items passed in is ignored on purpose;
        ///   3. checks the prescription rule;
        ///   4. inserts the Sales row, the SaleItems rows and lowers the stock.
        /// If anything fails, everything is rolled back and nothing is changed.
        /// Returns the new SaleID. sale and items are updated with the saved values.
        /// </summary>
        public static int Create(Sale sale, List<SaleItem> items)
        {
            // Checks that do not need the database.
            if (sale == null)
            {
                throw new ArgumentNullException(nameof(sale));
            }
            if (items == null || items.Count == 0)
            {
                throw new BusinessRuleException("The sale has no items. Add at least one medicine.");
            }
            CheckPaymentMethod(sale.PaymentMethod, sale.CustomerID);

            HashSet<int> seenMedicines = new HashSet<int>();
            foreach (SaleItem item in items)
            {
                if (item.Quantity <= 0)
                {
                    throw new BusinessRuleException("The quantity of every item must be greater than zero.");
                }
                if (!seenMedicines.Add(item.MedicineID))
                {
                    throw new BusinessRuleException(
                        "The same medicine is on the sale twice. Put it on one line with the total quantity.");
                }
            }

            // The medicine rows are always locked in the same order (by id). Two
            // sales running at the same moment can then never block each other forever.
            List<SaleItem> orderedItems = new List<SaleItem>(items);
            orderedItems.Sort((a, b) => a.MedicineID.CompareTo(b.MedicineID));

            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    CheckEmployee(connection, transaction, sale.EmployeeID);
                    if (sale.CustomerID.HasValue)
                    {
                        CheckCustomer(connection, transaction, sale.CustomerID.Value, true);
                    }

                    // Lock + check each medicine, and collect the real prices.
                    decimal total = 0;
                    bool needsPrescription = false;
                    foreach (SaleItem item in orderedItems)
                    {
                        bool requiresPrescription;
                        string medicineName;
                        item.UnitPrice = LockAndCheckMedicine(connection, transaction, item.MedicineID,
                            item.Quantity, out requiresPrescription, out medicineName);
                        item.MedicineName = medicineName;

                        total += item.Quantity * item.UnitPrice;
                        needsPrescription = needsPrescription || requiresPrescription;
                    }

                    CheckPrescription(connection, transaction, sale.CustomerID, sale.PrescriptionID, needsPrescription);

                    // Insert the header. SaleDate is the clock of the server.
                    int saleId;
                    using (SqlCommand command = new SqlCommand(@"
                        INSERT INTO dbo.Sales (SaleDate, CustomerID, EmployeeID, PrescriptionID, PaymentMethod, TotalAmount)
                        VALUES (SYSDATETIME(), @CustomerID, @EmployeeID, @PrescriptionID, @PaymentMethod, @TotalAmount);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@CustomerID", sale.CustomerID));
                        command.Parameters.Add(Db.P("@EmployeeID", sale.EmployeeID));
                        command.Parameters.Add(Db.P("@PrescriptionID", sale.PrescriptionID));
                        command.Parameters.Add(Db.P("@PaymentMethod", sale.PaymentMethod));
                        command.Parameters.Add(Db.P("@TotalAmount", total));
                        saleId = (int)command.ExecuteScalar();
                    }

                    // Insert the lines and lower the stock.
                    foreach (SaleItem item in orderedItems)
                    {
                        using (SqlCommand command = new SqlCommand(@"
                            INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
                            VALUES (@SaleID, @MedicineID, @Quantity, @UnitPrice);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);", connection, transaction))
                        {
                            command.Parameters.Add(Db.P("@SaleID", saleId));
                            command.Parameters.Add(Db.P("@MedicineID", item.MedicineID));
                            command.Parameters.Add(Db.P("@Quantity", item.Quantity));
                            command.Parameters.Add(Db.P("@UnitPrice", item.UnitPrice));
                            item.SaleItemID = (int)command.ExecuteScalar();
                            item.SaleID = saleId;
                        }

                        using (SqlCommand command = new SqlCommand(@"
                            UPDATE dbo.Medicines
                            SET QuantityInStock = QuantityInStock - @Quantity
                            WHERE MedicineID = @MedicineID", connection, transaction))
                        {
                            command.Parameters.Add(Db.P("@Quantity", item.Quantity));
                            command.Parameters.Add(Db.P("@MedicineID", item.MedicineID));
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    sale.SaleID = saleId;
                    sale.TotalAmount = total;
                    return saleId;
                }
                catch
                {
                    // Undo everything that was done in this transaction, then
                    // pass the original error on to the caller.
                    TryRollback(transaction);
                    throw;
                }
            }
        }

        // ------------------------------------------------------------------
        // Update (header only)
        // ------------------------------------------------------------------

        /// <summary>
        /// Changes the customer, prescription and payment method of an existing sale.
        /// The lines of a completed sale cannot be edited (delete the sale and
        /// enter it again instead). The prescription rule stays valid: a sale that
        /// contains a prescription-only medicine must keep a prescription of its customer.
        /// </summary>
        public static void UpdateHeader(int saleId, int? customerId, int? prescriptionId, string paymentMethod)
        {
            CheckPaymentMethod(paymentMethod, customerId);

            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // Lock the sale row while it is checked and changed.
                    using (SqlCommand command = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Sales WITH (UPDLOCK, ROWLOCK) WHERE SaleID = @SaleID",
                        connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@SaleID", saleId));
                        if ((int)command.ExecuteScalar() == 0)
                        {
                            throw new BusinessRuleException("Sale #" + saleId + " no longer exists.");
                        }
                    }

                    if (customerId.HasValue)
                    {
                        // An old sale may belong to a customer who is inactive now, so
                        // the customer only has to exist here.
                        CheckCustomer(connection, transaction, customerId.Value, false);
                    }

                    // Does this sale contain a medicine that needs a prescription?
                    bool needsPrescription;
                    using (SqlCommand command = new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM dbo.SaleItems si
                             INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                        WHERE si.SaleID = @SaleID AND m.RequiresPrescription = 1", connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@SaleID", saleId));
                        needsPrescription = (int)command.ExecuteScalar() > 0;
                    }

                    CheckPrescription(connection, transaction, customerId, prescriptionId, needsPrescription);

                    using (SqlCommand command = new SqlCommand(@"
                        UPDATE dbo.Sales
                        SET CustomerID = @CustomerID,
                            PrescriptionID = @PrescriptionID,
                            PaymentMethod = @PaymentMethod
                        WHERE SaleID = @SaleID", connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@CustomerID", customerId));
                        command.Parameters.Add(Db.P("@PrescriptionID", prescriptionId));
                        command.Parameters.Add(Db.P("@PaymentMethod", paymentMethod));
                        command.Parameters.Add(Db.P("@SaleID", saleId));
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    TryRollback(transaction);
                    throw;
                }
            }
        }

        // ------------------------------------------------------------------
        // Delete
        // ------------------------------------------------------------------

        /// <summary>
        /// Cancels a sale in one transaction: first the quantity of every line goes
        /// back into the stock, then the sale is deleted (its lines are deleted
        /// with it by ON DELETE CASCADE). Only administrators may do this - the
        /// form checks the role with Session.RequireAdmin() before calling.
        /// </summary>
        public static void Delete(int saleId)
        {
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // 1. Put the sold quantities back.
                    using (SqlCommand command = new SqlCommand(@"
                        UPDATE m
                        SET m.QuantityInStock = m.QuantityInStock + si.Quantity
                        FROM dbo.Medicines m
                             INNER JOIN dbo.SaleItems si ON si.MedicineID = m.MedicineID
                        WHERE si.SaleID = @SaleID", connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@SaleID", saleId));
                        command.ExecuteNonQuery();
                    }

                    // 2. Delete the sale.
                    int deleted;
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM dbo.Sales WHERE SaleID = @SaleID", connection, transaction))
                    {
                        command.Parameters.Add(Db.P("@SaleID", saleId));
                        deleted = command.ExecuteNonQuery();
                    }

                    if (deleted == 0)
                    {
                        throw new BusinessRuleException("Sale #" + saleId + " no longer exists.");
                    }

                    transaction.Commit();
                }
                catch
                {
                    TryRollback(transaction);
                    throw;
                }
            }
        }

        // ------------------------------------------------------------------
        // Rule checks (all run inside the caller's transaction)
        // ------------------------------------------------------------------

        // The payment method must be one of the three allowed values, and an
        // insurance payment needs a registered customer (the insurer pays for a person).
        private static void CheckPaymentMethod(string paymentMethod, int? customerId)
        {
            if (Array.IndexOf(PaymentMethods, paymentMethod) < 0)
            {
                throw new BusinessRuleException("Please choose a payment method: Cash, Card or Insurance.");
            }
            if (paymentMethod == Sale.PaymentInsurance && !customerId.HasValue)
            {
                throw new BusinessRuleException(
                    "Payment by insurance needs a registered customer. Choose a customer or another payment method.");
            }
        }

        private static void CheckEmployee(SqlConnection connection, SqlTransaction transaction, int employeeId)
        {
            using (SqlCommand command = new SqlCommand(
                "SELECT IsActive FROM dbo.Employees WHERE EmployeeID = @EmployeeID", connection, transaction))
            {
                command.Parameters.Add(Db.P("@EmployeeID", employeeId));
                object isActive = command.ExecuteScalar();
                if (isActive == null)
                {
                    throw new BusinessRuleException("Please choose the employee who makes the sale.");
                }
                if (!(bool)isActive)
                {
                    throw new BusinessRuleException("The chosen employee is not active and cannot make a sale.");
                }
            }
        }

        private static void CheckCustomer(SqlConnection connection, SqlTransaction transaction,
            int customerId, bool mustBeActive)
        {
            using (SqlCommand command = new SqlCommand(
                "SELECT IsActive FROM dbo.Customers WHERE CustomerID = @CustomerID", connection, transaction))
            {
                command.Parameters.Add(Db.P("@CustomerID", customerId));
                object isActive = command.ExecuteScalar();
                if (isActive == null)
                {
                    throw new BusinessRuleException("The chosen customer no longer exists.");
                }
                if (mustBeActive && !(bool)isActive)
                {
                    throw new BusinessRuleException("The chosen customer is not active. Choose an active customer.");
                }
            }
        }

        // Reads one medicine inside the transaction and keeps its row locked
        // (UPDLOCK) until the transaction ends, so nobody else can sell the
        // same stock in the meantime. Returns the current price.
        private static decimal LockAndCheckMedicine(SqlConnection connection, SqlTransaction transaction,
            int medicineId, int quantity, out bool requiresPrescription, out string medicineName)
        {
            using (SqlCommand command = new SqlCommand(@"
                SELECT MedicineName + ' ' + Strength AS MedicineName,
                       UnitPrice, QuantityInStock, RequiresPrescription, IsActive,
                       CASE WHEN ExpiryDate < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS IsExpired
                FROM dbo.Medicines WITH (UPDLOCK, ROWLOCK)
                WHERE MedicineID = @MedicineID", connection, transaction))
            {
                command.Parameters.Add(Db.P("@MedicineID", medicineId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new BusinessRuleException("One of the medicines on the sale no longer exists.");
                    }

                    medicineName = (string)reader["MedicineName"];
                    decimal unitPrice = (decimal)reader["UnitPrice"];
                    int inStock = (int)reader["QuantityInStock"];
                    requiresPrescription = (bool)reader["RequiresPrescription"];

                    if (!(bool)reader["IsActive"])
                    {
                        throw new BusinessRuleException(medicineName + " is not active and cannot be sold.");
                    }
                    if ((int)reader["IsExpired"] == 1)
                    {
                        throw new BusinessRuleException(medicineName + " is expired and cannot be sold.");
                    }
                    if (inStock < quantity)
                    {
                        throw new BusinessRuleException("Not enough stock for " + medicineName
                            + ": " + quantity + " requested, " + inStock + " available.");
                    }

                    return unitPrice;
                }
            }
        }

        // The prescription rule:
        //  - a prescription-only medicine needs a prescription on the sale;
        //  - a prescription can only be used for a registered customer,
        //    and it must be a prescription of that same customer.
        private static void CheckPrescription(SqlConnection connection, SqlTransaction transaction,
            int? customerId, int? prescriptionId, bool needsPrescription)
        {
            if (!prescriptionId.HasValue)
            {
                if (needsPrescription)
                {
                    throw new BusinessRuleException(
                        "This sale contains a prescription-only medicine. Choose the customer and the prescription.");
                }
                return;
            }

            if (!customerId.HasValue)
            {
                throw new BusinessRuleException(
                    "A prescription can only be used for a registered customer, not for a walk-in customer.");
            }

            using (SqlCommand command = new SqlCommand(
                "SELECT CustomerID FROM dbo.Prescriptions WHERE PrescriptionID = @PrescriptionID",
                connection, transaction))
            {
                command.Parameters.Add(Db.P("@PrescriptionID", prescriptionId.Value));
                object owner = command.ExecuteScalar();
                if (owner == null)
                {
                    throw new BusinessRuleException("The chosen prescription no longer exists.");
                }
                if ((int)owner != customerId.Value)
                {
                    throw new BusinessRuleException("The chosen prescription belongs to another customer.");
                }
            }
        }

        // A rollback can fail itself (for example when the connection was lost).
        // That second error is ignored so the ORIGINAL error reaches the caller.
        private static void TryRollback(SqlTransaction transaction)
        {
            try
            {
                transaction.Rollback();
            }
            catch (Exception)
            {
                // Nothing to do: SQL Server rolls back automatically when the connection closes.
            }
        }
    }
}
