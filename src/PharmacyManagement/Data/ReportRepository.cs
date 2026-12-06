using System.Data;
using Microsoft.Data.SqlClient;

namespace PharmacyManagement.Data
{
    /// <summary>
    /// Read-only queries for the Reports form. Nothing here changes data.
    /// The reports show JOINs over several tables, GROUP BY with SUM / COUNT,
    /// filtering with WHERE and a UNION ALL search.
    ///
    /// Date ranges: "from" and "to" are whole days and both are included,
    /// so from = to = 5 March returns every sale made on 5 March.
    /// No report shows salaries, so every logged-in user may run them.
    /// </summary>
    public static class ReportRepository
    {
        // The date filter used by every sales report. SaleDate also holds the
        // time, so the end of the range is "before the day after @To".
        private const string SaleDateFilter =
            "s.SaleDate >= @From AND s.SaleDate < DATEADD(DAY, 1, @To)";

        // ------------------------------------------------------------------
        // Sales reports
        // ------------------------------------------------------------------

        /// <summary>
        /// One row per sale in the period, with customer and employee names.
        /// Columns: SaleID, Sale Date, Customer, Employee, Payment, Items, Total.
        /// </summary>
        public static DataTable SalesByDateRange(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            // LEFT JOIN on Customers: a sale without a customer is a walk-in sale.
            string sql = @"
                SELECT s.SaleID,
                       s.SaleDate AS [Sale Date],
                       ISNULL(c.FirstName + ' ' + c.LastName, 'Walk-in customer') AS Customer,
                       e.FirstName + ' ' + e.LastName AS Employee,
                       s.PaymentMethod AS Payment,
                       (SELECT COUNT(*) FROM dbo.SaleItems si WHERE si.SaleID = s.SaleID) AS Items,
                       s.TotalAmount AS Total
                FROM dbo.Sales s
                INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
                LEFT JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
                WHERE " + SaleDateFilter + @"
                ORDER BY s.SaleDate, s.SaleID";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>
        /// One row per day that had sales.
        /// Columns: Day, Sales, Revenue, Average Sale.
        /// </summary>
        public static DataTable SalesSummaryByDay(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            string sql = @"
                SELECT CAST(s.SaleDate AS DATE) AS [Day],
                       COUNT(*) AS Sales,
                       SUM(s.TotalAmount) AS Revenue,
                       CAST(AVG(s.TotalAmount) AS DECIMAL(12, 2)) AS [Average Sale]
                FROM dbo.Sales s
                WHERE " + SaleDateFilter + @"
                GROUP BY CAST(s.SaleDate AS DATE)
                ORDER BY [Day]";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>
        /// Sales per employee, best seller first.
        /// Columns: EmployeeID, Employee, Position, Sales, Revenue, Average Sale.
        /// </summary>
        public static DataTable SalesByEmployee(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            string sql = @"
                SELECT e.EmployeeID,
                       e.FirstName + ' ' + e.LastName AS Employee,
                       e.Position,
                       COUNT(*) AS Sales,
                       SUM(s.TotalAmount) AS Revenue,
                       CAST(AVG(s.TotalAmount) AS DECIMAL(12, 2)) AS [Average Sale]
                FROM dbo.Sales s
                INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
                WHERE " + SaleDateFilter + @"
                GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.Position
                ORDER BY Revenue DESC, Employee";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>
        /// Units sold and revenue per medicine category (Sales - SaleItems - Medicines - Categories).
        /// Columns: Category, Sales, Units Sold, Revenue.
        /// </summary>
        public static DataTable SalesByCategory(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            // Revenue uses the price stored on the sale item (the price at the
            // time of the sale), not the current price of the medicine.
            string sql = @"
                SELECT cat.CategoryName AS Category,
                       COUNT(DISTINCT s.SaleID) AS Sales,
                       SUM(si.Quantity) AS [Units Sold],
                       SUM(si.Quantity * si.UnitPrice) AS Revenue
                FROM dbo.Sales s
                INNER JOIN dbo.SaleItems si ON si.SaleID = s.SaleID
                INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                WHERE " + SaleDateFilter + @"
                GROUP BY cat.CategoryID, cat.CategoryName
                ORDER BY Revenue DESC, Category";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>
        /// The topN medicines with the most units sold in the period.
        /// Columns: MedicineID, Medicine, Strength, Category, Units Sold, Revenue.
        /// </summary>
        public static DataTable TopSellingMedicines(DateTime from, DateTime to, int topN)
        {
            CheckDateRange(from, to);
            if (topN < 1)
            {
                throw new BusinessRuleException("The number of medicines to show must be at least 1.");
            }

            string sql = @"
                SELECT TOP (@TopN)
                       m.MedicineID,
                       m.MedicineName AS Medicine,
                       m.Strength,
                       cat.CategoryName AS Category,
                       SUM(si.Quantity) AS [Units Sold],
                       SUM(si.Quantity * si.UnitPrice) AS Revenue
                FROM dbo.Sales s
                INNER JOIN dbo.SaleItems si ON si.SaleID = s.SaleID
                INNER JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                WHERE " + SaleDateFilter + @"
                GROUP BY m.MedicineID, m.MedicineName, m.Strength, cat.CategoryName
                ORDER BY [Units Sold] DESC, Revenue DESC, Medicine";

            return Db.Query(sql,
                Db.P("@From", from.Date),
                Db.P("@To", to.Date),
                Db.P("@TopN", topN));
        }

        /// <summary>
        /// Registered customers who bought something in the period, biggest spender first.
        /// Walk-in sales have no customer and are not included.
        /// Columns: CustomerID, Customer, Phone, Sales, Total Spent, Last Purchase.
        /// </summary>
        public static DataTable CustomerPurchases(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            string sql = @"
                SELECT c.CustomerID,
                       c.FirstName + ' ' + c.LastName AS Customer,
                       c.Phone,
                       COUNT(*) AS Sales,
                       SUM(s.TotalAmount) AS [Total Spent],
                       MAX(s.SaleDate) AS [Last Purchase]
                FROM dbo.Sales s
                INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
                WHERE " + SaleDateFilter + @"
                GROUP BY c.CustomerID, c.FirstName, c.LastName, c.Phone
                ORDER BY [Total Spent] DESC, Customer";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>
        /// Sales that were made on a prescription, with the patient and the doctor
        /// (Sales - Prescriptions - Customers - Employees, plus the number of items).
        /// Columns: SaleID, Sale Date, PrescriptionID, Patient, Doctor,
        ///          Prescription Date, Employee, Items, Total.
        /// </summary>
        public static DataTable PrescriptionSales(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            // The patient is the customer of the prescription.
            // SaleItems is joined to count the item lines of each sale.
            string sql = @"
                SELECT s.SaleID,
                       s.SaleDate AS [Sale Date],
                       p.PrescriptionID,
                       c.FirstName + ' ' + c.LastName AS Patient,
                       p.DoctorName AS Doctor,
                       p.PrescriptionDate AS [Prescription Date],
                       e.FirstName + ' ' + e.LastName AS Employee,
                       COUNT(si.SaleItemID) AS Items,
                       s.TotalAmount AS Total
                FROM dbo.Sales s
                INNER JOIN dbo.Prescriptions p ON p.PrescriptionID = s.PrescriptionID
                INNER JOIN dbo.Customers c ON c.CustomerID = p.CustomerID
                INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
                LEFT JOIN dbo.SaleItems si ON si.SaleID = s.SaleID
                WHERE " + SaleDateFilter + @"
                GROUP BY s.SaleID, s.SaleDate, p.PrescriptionID, c.FirstName, c.LastName,
                         p.DoctorName, p.PrescriptionDate, e.FirstName, e.LastName, s.TotalAmount
                ORDER BY s.SaleDate, s.SaleID";

            return Db.Query(sql, DateParameters(from, to));
        }

        /// <summary>Money taken in the period (0 when there were no sales).</summary>
        public static decimal TotalRevenue(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            string sql = "SELECT ISNULL(SUM(s.TotalAmount), 0) FROM dbo.Sales s WHERE " + SaleDateFilter;
            return Convert.ToDecimal(Db.Scalar(sql, DateParameters(from, to)));
        }

        /// <summary>Number of sales in the period.</summary>
        public static int SalesCount(DateTime from, DateTime to)
        {
            CheckDateRange(from, to);

            string sql = "SELECT COUNT(*) FROM dbo.Sales s WHERE " + SaleDateFilter;
            return Convert.ToInt32(Db.Scalar(sql, DateParameters(from, to)));
        }

        // ------------------------------------------------------------------
        // Stock reports (active medicines only)
        // ------------------------------------------------------------------

        /// <summary>
        /// Active medicines whose stock is at or below the reorder level, with
        /// the supplier to call. The emptiest shelves come first.
        /// Columns: MedicineID, Medicine, Strength, Category, In Stock,
        ///          Reorder Level, Supplier, Supplier Phone.
        /// </summary>
        public static DataTable LowStock()
        {
            return Db.Query(@"
                SELECT m.MedicineID,
                       m.MedicineName AS Medicine,
                       m.Strength,
                       cat.CategoryName AS Category,
                       m.QuantityInStock AS [In Stock],
                       m.ReorderLevel AS [Reorder Level],
                       sup.SupplierName AS Supplier,
                       sup.Phone AS [Supplier Phone]
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                INNER JOIN dbo.Suppliers sup ON sup.SupplierID = m.SupplierID
                WHERE m.IsActive = 1
                  AND m.QuantityInStock <= m.ReorderLevel
                ORDER BY m.QuantityInStock, m.MedicineName");
        }

        /// <summary>
        /// Active medicines that are still good today but expire within the given
        /// number of days (0 = expires today). Already expired ones are in Expired().
        /// Columns: MedicineID, Medicine, Strength, Category, Supplier, In Stock,
        ///          Expiry Date, Days Left.
        /// </summary>
        public static DataTable ExpiringMedicines(int withinDays)
        {
            if (withinDays < 0)
            {
                throw new BusinessRuleException("The number of days cannot be negative.");
            }

            return Db.Query(@"
                SELECT m.MedicineID,
                       m.MedicineName AS Medicine,
                       m.Strength,
                       cat.CategoryName AS Category,
                       sup.SupplierName AS Supplier,
                       m.QuantityInStock AS [In Stock],
                       m.ExpiryDate AS [Expiry Date],
                       DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.ExpiryDate) AS [Days Left]
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                INNER JOIN dbo.Suppliers sup ON sup.SupplierID = m.SupplierID
                WHERE m.IsActive = 1
                  AND m.ExpiryDate >= CAST(GETDATE() AS DATE)
                  AND m.ExpiryDate <= DATEADD(DAY, @WithinDays, CAST(GETDATE() AS DATE))
                ORDER BY m.ExpiryDate, m.MedicineName",
                Db.P("@WithinDays", withinDays));
        }

        /// <summary>
        /// Active medicines whose expiry date has passed. They must not be sold.
        /// Columns: MedicineID, Medicine, Strength, Category, Supplier, In Stock,
        ///          Expiry Date, Days Expired.
        /// </summary>
        public static DataTable Expired()
        {
            return Db.Query(@"
                SELECT m.MedicineID,
                       m.MedicineName AS Medicine,
                       m.Strength,
                       cat.CategoryName AS Category,
                       sup.SupplierName AS Supplier,
                       m.QuantityInStock AS [In Stock],
                       m.ExpiryDate AS [Expiry Date],
                       DATEDIFF(DAY, m.ExpiryDate, CAST(GETDATE() AS DATE)) AS [Days Expired]
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                INNER JOIN dbo.Suppliers sup ON sup.SupplierID = m.SupplierID
                WHERE m.IsActive = 1
                  AND m.ExpiryDate < CAST(GETDATE() AS DATE)
                ORDER BY m.ExpiryDate, m.MedicineName");
        }

        /// <summary>
        /// What the stock is worth at the selling price, per category.
        /// Columns: Category, Medicines, Units, Stock Value.
        /// </summary>
        public static DataTable InventoryValuation()
        {
            return Db.Query(@"
                SELECT cat.CategoryName AS Category,
                       COUNT(*) AS Medicines,
                       SUM(m.QuantityInStock) AS Units,
                       SUM(m.QuantityInStock * m.UnitPrice) AS [Stock Value]
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                WHERE m.IsActive = 1
                GROUP BY cat.CategoryID, cat.CategoryName
                ORDER BY [Stock Value] DESC, Category");
        }

        // ------------------------------------------------------------------
        // Search
        // ------------------------------------------------------------------

        /// <summary>
        /// Looks for the text in medicines, customers, suppliers and employees
        /// and returns everything in one table (UNION ALL).
        /// Columns: Type, ID, Name, Details. An empty text returns no rows.
        /// includeEmployees: pass Session.IsAdmin. Employee records are for
        /// administrators only, so with false the employees are left out.
        /// </summary>
        public static DataTable GlobalSearch(string text, bool includeEmployees)
        {
            // The text is passed as a parameter, and LikePattern escapes the
            // LIKE wildcards (% _ [), so whatever the user types is only ever
            // treated as text to look for.
            // WHERE @Text <> '' makes an empty search return an empty table
            // instead of the whole database.
            const string sql = @"
                SELECT 'Medicine' AS [Type],
                       m.MedicineID AS ID,
                       m.MedicineName + ' ' + m.Strength AS Name,
                       cat.CategoryName + ', ' + m.DosageForm
                           + ISNULL(', generic: ' + m.GenericName, '') AS Details
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories cat ON cat.CategoryID = m.CategoryID
                WHERE @Text <> ''
                  AND (m.MedicineName LIKE @Pattern OR m.GenericName LIKE @Pattern)

                UNION ALL

                SELECT 'Customer',
                       c.CustomerID,
                       c.FirstName + ' ' + c.LastName,
                       'Phone: ' + c.Phone + ISNULL(', e-mail: ' + c.Email, '')
                FROM dbo.Customers c
                WHERE @Text <> ''
                  AND (c.FirstName + ' ' + c.LastName LIKE @Pattern
                       OR c.Phone LIKE @Pattern
                       OR c.Email LIKE @Pattern)

                UNION ALL

                SELECT 'Supplier',
                       sup.SupplierID,
                       sup.SupplierName,
                       'Phone: ' + sup.Phone + ISNULL(', contact: ' + sup.ContactName, '')
                FROM dbo.Suppliers sup
                WHERE @Text <> ''
                  AND (sup.SupplierName LIKE @Pattern
                       OR sup.ContactName LIKE @Pattern
                       OR sup.Phone LIKE @Pattern)

                UNION ALL

                SELECT 'Employee',
                       e.EmployeeID,
                       e.FirstName + ' ' + e.LastName,
                       e.Position + ISNULL(', phone: ' + e.Phone, '')
                FROM dbo.Employees e
                WHERE @Text <> ''
                  AND @IncludeEmployees = 1
                  AND (e.FirstName + ' ' + e.LastName LIKE @Pattern
                       OR e.Position LIKE @Pattern)

                ORDER BY [Type], Name";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                Db.P("@IncludeEmployees", includeEmployees));
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        // The two parameters of SaleDateFilter. Only the date part is used.
        // A new array is built for every query because a SqlParameter object
        // can belong to only one command.
        private static SqlParameter[] DateParameters(DateTime from, DateTime to)
        {
            return new SqlParameter[]
            {
                Db.P("@From", from.Date),
                Db.P("@To", to.Date)
            };
        }

        private static void CheckDateRange(DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
            {
                throw new BusinessRuleException("The \"from\" date cannot be after the \"to\" date.");
            }
        }
    }
}
