using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>All SQL for the Prescriptions table.</summary>
    public static class PrescriptionRepository
    {
        // Columns shown in the grid. The customer name comes from a JOIN,
        // the last column counts the sales that used the prescription.
        private const string GridSelect = @"
            SELECT p.PrescriptionID,
                   c.FirstName + ' ' + c.LastName AS [Customer],
                   p.DoctorName       AS [Doctor],
                   p.PrescriptionDate AS [Date],
                   p.Notes,
                   (SELECT COUNT(*) FROM dbo.Sales s WHERE s.PrescriptionID = p.PrescriptionID) AS [Used in Sales]
            FROM dbo.Prescriptions p
                 INNER JOIN dbo.Customers c ON c.CustomerID = p.CustomerID";

        /// <summary>All prescriptions, newest first, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY p.PrescriptionDate DESC, p.PrescriptionID DESC");
        }

        /// <summary>
        /// Prescriptions filtered for the grid.
        /// text       : part of the customer name or doctor name ("" = no text filter)
        /// customerId : only this customer (null = all customers)
        /// fromDate   : prescription date on or after this day (null = no lower limit)
        /// toDate     : prescription date on or before this day (null = no upper limit)
        /// </summary>
        public static DataTable Search(string text, int? customerId, DateTime? fromDate, DateTime? toDate)
        {
            string sql = GridSelect + @"
            WHERE (@Text = '' OR c.FirstName + ' ' + c.LastName LIKE @Pattern
                              OR p.DoctorName LIKE @Pattern)
              AND (@CustomerID IS NULL OR p.CustomerID = @CustomerID)
              AND (@FromDate IS NULL OR p.PrescriptionDate >= @FromDate)
              AND (@ToDate IS NULL OR p.PrescriptionDate <= @ToDate)
            ORDER BY p.PrescriptionDate DESC, p.PrescriptionID DESC";

            // A parameter that is NULL needs an explicit type, otherwise SQL Server cannot compare it.
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
            customerParameter.Value = customerId.HasValue ? (object)customerId.Value : DBNull.Value;

            SqlParameter fromParameter = new SqlParameter("@FromDate", SqlDbType.Date);
            fromParameter.Value = fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value;

            SqlParameter toParameter = new SqlParameter("@ToDate", SqlDbType.Date);
            toParameter.Value = toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value;

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                customerParameter,
                fromParameter,
                toParameter);
        }

        /// <summary>
        /// One prescription (with the customer name from a JOIN), or null when
        /// the id does not exist. Uses a SqlDataReader.
        /// </summary>
        public static Prescription GetById(int prescriptionId)
        {
            const string sql = @"
                SELECT p.PrescriptionID, p.CustomerID, p.DoctorName, p.PrescriptionDate, p.Notes,
                       c.FirstName + ' ' + c.LastName AS CustomerName
                FROM dbo.Prescriptions p
                     INNER JOIN dbo.Customers c ON c.CustomerID = p.CustomerID
                WHERE p.PrescriptionID = @PrescriptionID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@PrescriptionID", prescriptionId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Prescription prescription = new Prescription();
                    prescription.PrescriptionID = reader.GetInt32(reader.GetOrdinal("PrescriptionID"));
                    prescription.CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID"));
                    prescription.DoctorName = reader.GetString(reader.GetOrdinal("DoctorName"));
                    prescription.PrescriptionDate = reader.GetDateTime(reader.GetOrdinal("PrescriptionDate"));
                    prescription.Notes = reader["Notes"] as string;     // "as string" gives null for a NULL column
                    prescription.CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"));
                    return prescription;
                }
            }
        }

        /// <summary>
        /// Adds a prescription and returns the new PrescriptionID.
        /// A CustomerID that does not exist raises SqlException 547 (foreign key).
        /// </summary>
        public static int Insert(Prescription prescription)
        {
            const string sql = @"
                INSERT INTO dbo.Prescriptions (CustomerID, DoctorName, PrescriptionDate, Notes)
                VALUES (@CustomerID, @DoctorName, @PrescriptionDate, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@CustomerID", prescription.CustomerID),
                Db.P("@DoctorName", prescription.DoctorName),
                Db.P("@PrescriptionDate", prescription.PrescriptionDate.Date),
                Db.P("@Notes", EmptyToNull(prescription.Notes)));

            return Convert.ToInt32(newId);
        }

        /// <summary>
        /// Saves the changes of an existing prescription. Returns the number of rows changed (0 or 1).
        /// Rule: a sale made with a prescription must be a sale to the customer of
        /// that prescription. So once a prescription was used in a sale its customer
        /// can no longer be changed (BusinessRuleException); doctor, date and notes can.
        /// </summary>
        public static int Update(Prescription prescription)
        {
            // The rule is part of the WHERE clause, so the check and the change
            // happen in one statement: the row is only updated when the customer
            // stays the same OR no sale uses the prescription.
            const string sql = @"
                UPDATE dbo.Prescriptions
                SET CustomerID       = @CustomerID,
                    DoctorName       = @DoctorName,
                    PrescriptionDate = @PrescriptionDate,
                    Notes            = @Notes
                WHERE PrescriptionID = @PrescriptionID
                  AND (CustomerID = @CustomerID
                       OR NOT EXISTS (SELECT 1 FROM dbo.Sales s WHERE s.PrescriptionID = @PrescriptionID))";

            int rows = Db.Execute(sql,
                Db.P("@CustomerID", prescription.CustomerID),
                Db.P("@DoctorName", prescription.DoctorName),
                Db.P("@PrescriptionDate", prescription.PrescriptionDate.Date),
                Db.P("@Notes", EmptyToNull(prescription.Notes)),
                Db.P("@PrescriptionID", prescription.PrescriptionID));

            // Nothing changed: either the prescription is gone (return 0) or the rule stopped it.
            if (rows == 0 && CountSales(prescription.PrescriptionID) > 0)
            {
                throw new BusinessRuleException(
                    "This prescription was already used in a sale, so its customer cannot be changed.");
            }
            return rows;
        }

        /// <summary>
        /// Deletes a prescription. SQL Server refuses (error 547) when a sale
        /// was made with it; the form shows a friendly message.
        /// </summary>
        public static int Delete(int prescriptionId)
        {
            return Db.Execute("DELETE FROM dbo.Prescriptions WHERE PrescriptionID = @PrescriptionID",
                Db.P("@PrescriptionID", prescriptionId));
        }

        /// <summary>Number of sales that were made with this prescription.</summary>
        public static int CountSales(int prescriptionId)
        {
            object count = Db.Scalar("SELECT COUNT(*) FROM dbo.Sales WHERE PrescriptionID = @PrescriptionID",
                Db.P("@PrescriptionID", prescriptionId));
            return Convert.ToInt32(count);
        }

        /// <summary>
        /// The prescriptions of one customer for a ComboBox (used when selling), newest first.
        /// Columns: PrescriptionID and DisplayText, e.g. "#4 - Dr. Karim Haddad - 2025-03-10" (with long dashes).
        /// Use ValueMember = "PrescriptionID" and DisplayMember = "DisplayText".
        /// </summary>
        public static DataTable GetLookupForCustomer(int customerId)
        {
            // Style 23 of CONVERT gives the date as yyyy-mm-dd. NCHAR(8212) is the long dash.
            return Db.Query(@"
                SELECT PrescriptionID,
                       N'#' + CAST(PrescriptionID AS NVARCHAR(10))
                            + N' ' + NCHAR(8212) + N' ' + DoctorName
                            + N' ' + NCHAR(8212) + N' ' + CONVERT(NVARCHAR(10), PrescriptionDate, 23) AS DisplayText
                FROM dbo.Prescriptions
                WHERE CustomerID = @CustomerID
                ORDER BY PrescriptionDate DESC, PrescriptionID DESC",
                Db.P("@CustomerID", customerId));
        }

        // Optional text columns store NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
