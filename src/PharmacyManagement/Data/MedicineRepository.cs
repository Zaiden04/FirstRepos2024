using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>Stock filter of MedicineRepository.Search.</summary>
    public enum StockFilter
    {
        All = 0,
        LowStock = 1,       // quantity in stock at or below the reorder level (includes 0)
        OutOfStock = 2      // quantity in stock is 0
    }

    /// <summary>Expiry filter of MedicineRepository.Search.</summary>
    public enum ExpiryFilter
    {
        All = 0,
        Expired = 1,                // expiry date before today
        ExpiringWithinDays = 2      // not expired yet, but expires within the given number of days
    }

    /// <summary>All SQL for the Medicines table.</summary>
    public static class MedicineRepository
    {
        // Columns shown in the grid. The aliases become the column headers.
        // The two JOINs show the category and supplier NAMES instead of their ids.
        private const string GridSelect = @"
            SELECT m.MedicineID,
                   m.MedicineName         AS Medicine,
                   m.GenericName          AS [Generic Name],
                   c.CategoryName         AS Category,
                   s.SupplierName         AS Supplier,
                   m.DosageForm           AS Form,
                   m.Strength,
                   m.UnitPrice            AS Price,
                   m.QuantityInStock      AS Stock,
                   m.ReorderLevel         AS [Reorder Level],
                   m.ExpiryDate           AS [Expiry Date],
                   m.RequiresPrescription AS Prescription,
                   m.IsActive             AS Active
            FROM dbo.Medicines m
            INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
            INNER JOIN dbo.Suppliers  s ON s.SupplierID = m.SupplierID";

        /// <summary>All medicines, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY m.MedicineName, m.Strength");
        }

        /// <summary>
        /// Medicines filtered for the grid. Every filter is optional:
        /// text               : part of the medicine name or generic name ("" = no text filter)
        /// categoryId         : only this category (null = all categories)
        /// supplierId         : only this supplier (null = all suppliers)
        /// stockFilter        : All, LowStock or OutOfStock
        /// expiryFilter       : All, Expired or ExpiringWithinDays
        /// expiringWithinDays : number of days, only used with ExpiryFilter.ExpiringWithinDays
        /// activeOnly         : true = hide inactive medicines
        /// prescriptionOnly   : true = only medicines that need a prescription
        /// </summary>
        public static DataTable Search(string text, int? categoryId, int? supplierId,
            StockFilter stockFilter, ExpiryFilter expiryFilter, int expiringWithinDays,
            bool activeOnly, bool prescriptionOnly)
        {
            // Each line is "filter switched off OR the row matches the filter".
            // "Today" is the date of the SQL Server, so "expired" means the same on every PC.
            string sql = GridSelect + @"
            WHERE (@Text = '' OR m.MedicineName LIKE @Pattern OR m.GenericName LIKE @Pattern)
              AND (@CategoryID IS NULL OR m.CategoryID = @CategoryID)
              AND (@SupplierID IS NULL OR m.SupplierID = @SupplierID)
              AND (@StockFilter = 0
                   OR (@StockFilter = 1 AND m.QuantityInStock <= m.ReorderLevel)
                   OR (@StockFilter = 2 AND m.QuantityInStock = 0))
              AND (@ExpiryFilter = 0
                   OR (@ExpiryFilter = 1 AND m.ExpiryDate < CAST(GETDATE() AS DATE))
                   OR (@ExpiryFilter = 2 AND m.ExpiryDate >= CAST(GETDATE() AS DATE)
                                         AND m.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE))))
              AND (@ActiveOnly = 0 OR m.IsActive = 1)
              AND (@PrescriptionOnly = 0 OR m.RequiresPrescription = 1)
            ORDER BY m.MedicineName, m.Strength";

            // The two id parameters get an explicit INT type because their value may be NULL.
            SqlParameter categoryParameter = new SqlParameter("@CategoryID", SqlDbType.Int);
            categoryParameter.Value = categoryId.HasValue ? (object)categoryId.Value : DBNull.Value;

            SqlParameter supplierParameter = new SqlParameter("@SupplierID", SqlDbType.Int);
            supplierParameter.Value = supplierId.HasValue ? (object)supplierId.Value : DBNull.Value;

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                categoryParameter,
                supplierParameter,
                Db.P("@StockFilter", (int)stockFilter),
                Db.P("@ExpiryFilter", (int)expiryFilter),
                Db.P("@Days", Math.Max(0, expiringWithinDays)),
                Db.P("@ActiveOnly", activeOnly),
                Db.P("@PrescriptionOnly", prescriptionOnly));
        }

        /// <summary>The medicines of one category (used by the Categories form).</summary>
        public static DataTable GetByCategory(int categoryId)
        {
            const string sql = @"
                SELECT m.MedicineID,
                       m.MedicineName    AS Medicine,
                       m.Strength,
                       m.DosageForm      AS Form,
                       s.SupplierName    AS Supplier,
                       m.UnitPrice       AS Price,
                       m.QuantityInStock AS Stock,
                       m.ExpiryDate      AS [Expiry Date],
                       m.IsActive        AS Active
                FROM dbo.Medicines m
                INNER JOIN dbo.Suppliers s ON s.SupplierID = m.SupplierID
                WHERE m.CategoryID = @CategoryID
                ORDER BY m.MedicineName, m.Strength";

            return Db.Query(sql, Db.P("@CategoryID", categoryId));
        }

        /// <summary>
        /// One medicine with its category and supplier name, or null when the id
        /// does not exist. Uses a SqlDataReader.
        /// </summary>
        public static Medicine GetById(int medicineId)
        {
            const string sql = @"
                SELECT m.MedicineID, m.MedicineName, m.GenericName, m.CategoryID, m.SupplierID,
                       m.DosageForm, m.Strength, m.UnitPrice, m.QuantityInStock, m.ReorderLevel,
                       m.ExpiryDate, m.RequiresPrescription, m.ImagePath, m.IsActive,
                       c.CategoryName, s.SupplierName
                FROM dbo.Medicines m
                INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
                INNER JOIN dbo.Suppliers  s ON s.SupplierID = m.SupplierID
                WHERE m.MedicineID = @MedicineID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@MedicineID", medicineId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Medicine medicine = new Medicine();
                    medicine.MedicineID = reader.GetInt32(reader.GetOrdinal("MedicineID"));
                    medicine.MedicineName = reader.GetString(reader.GetOrdinal("MedicineName"));
                    medicine.GenericName = reader["GenericName"] as string;     // null for a NULL column
                    medicine.CategoryID = reader.GetInt32(reader.GetOrdinal("CategoryID"));
                    medicine.SupplierID = reader.GetInt32(reader.GetOrdinal("SupplierID"));
                    medicine.DosageForm = reader.GetString(reader.GetOrdinal("DosageForm"));
                    medicine.Strength = reader.GetString(reader.GetOrdinal("Strength"));
                    medicine.UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"));
                    medicine.QuantityInStock = reader.GetInt32(reader.GetOrdinal("QuantityInStock"));
                    medicine.ReorderLevel = reader.GetInt32(reader.GetOrdinal("ReorderLevel"));
                    medicine.ExpiryDate = reader.GetDateTime(reader.GetOrdinal("ExpiryDate"));
                    medicine.RequiresPrescription = reader.GetBoolean(reader.GetOrdinal("RequiresPrescription"));
                    medicine.ImagePath = reader["ImagePath"] as string;
                    medicine.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                    medicine.CategoryName = reader.GetString(reader.GetOrdinal("CategoryName"));
                    medicine.SupplierName = reader.GetString(reader.GetOrdinal("SupplierName"));
                    return medicine;
                }
            }
        }

        /// <summary>
        /// Adds a medicine and returns the new MedicineID.
        /// SQL Server refuses a duplicate name + strength + dosage form (error 2627)
        /// and a negative price or quantity (CHECK constraint, error 547).
        /// </summary>
        public static int Insert(Medicine medicine)
        {
            const string sql = @"
                INSERT INTO dbo.Medicines
                    (MedicineName, GenericName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice,
                     QuantityInStock, ReorderLevel, ExpiryDate, RequiresPrescription, ImagePath, IsActive)
                VALUES
                    (@MedicineName, @GenericName, @CategoryID, @SupplierID, @DosageForm, @Strength, @UnitPrice,
                     @QuantityInStock, @ReorderLevel, @ExpiryDate, @RequiresPrescription, @ImagePath, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql, ValueParameters(medicine));
            return Convert.ToInt32(newId);
        }

        /// <summary>Saves the changes of an existing medicine. Returns the number of rows changed (0 or 1).</summary>
        public static int Update(Medicine medicine)
        {
            return Update(medicine, null);
        }

        /// <summary>
        /// Saves the changes of an existing medicine, but only when the stock in the
        /// database is still originalStock, the quantity that was shown when the
        /// record was loaded into the form.
        ///
        /// Why: the form writes back the quantity it has on screen. If a sale was
        /// made on another computer in the meantime, that old number would overwrite
        /// the new stock and the sold units would "come back". With this check the
        /// update is refused instead (BusinessRuleException) and the user reloads the record.
        /// Pass null for originalStock to save without the check.
        /// Returns the number of rows changed (0 = the medicine no longer exists).
        /// </summary>
        public static int Update(Medicine medicine, int? originalStock)
        {
            const string sql = @"
                UPDATE dbo.Medicines
                SET MedicineName         = @MedicineName,
                    GenericName          = @GenericName,
                    CategoryID           = @CategoryID,
                    SupplierID           = @SupplierID,
                    DosageForm           = @DosageForm,
                    Strength             = @Strength,
                    UnitPrice            = @UnitPrice,
                    QuantityInStock      = @QuantityInStock,
                    ReorderLevel         = @ReorderLevel,
                    ExpiryDate           = @ExpiryDate,
                    RequiresPrescription = @RequiresPrescription,
                    ImagePath            = @ImagePath,
                    IsActive             = @IsActive
                WHERE MedicineID = @MedicineID
                  AND (@OriginalStock IS NULL OR QuantityInStock = @OriginalStock)";

            // The same parameters as Insert, plus the id and the stock check for the WHERE.
            List<SqlParameter> parameters = new List<SqlParameter>(ValueParameters(medicine));
            parameters.Add(Db.P("@MedicineID", medicine.MedicineID));
            parameters.Add(new SqlParameter("@OriginalStock", SqlDbType.Int) { Value = (object)originalStock ?? DBNull.Value });

            int rows = Db.Execute(sql, parameters.ToArray());

            // Nothing changed although the medicine exists: the stock is different now.
            if (rows == 0 && originalStock != null)
            {
                object currentStock = Db.Scalar(
                    "SELECT QuantityInStock FROM dbo.Medicines WHERE MedicineID = @MedicineID",
                    Db.P("@MedicineID", medicine.MedicineID));

                if (currentStock != null)
                {
                    throw new BusinessRuleException(
                        "The stock of this medicine was changed in the meantime (for example by a sale): it is now "
                        + Convert.ToInt32(currentStock) + " instead of " + originalStock + ".\n\n"
                        + "Nothing was saved. Select the medicine again to load the current values, then repeat your change.");
                }
            }
            return rows;
        }

        /// <summary>
        /// Deletes a medicine. SQL Server refuses (error 547) when the medicine
        /// appears in a sale; the form then suggests making it inactive instead.
        /// </summary>
        public static int Delete(int medicineId)
        {
            return Db.Execute("DELETE FROM dbo.Medicines WHERE MedicineID = @MedicineID",
                Db.P("@MedicineID", medicineId));
        }

        /// <summary>
        /// Medicines that can be sold right now: active, in stock and not expired.
        /// Columns: MedicineID, DisplayName ("Panadol 500 mg (Tablet)"), UnitPrice,
        /// QuantityInStock, RequiresPrescription. Used by the Sales form.
        /// </summary>
        public static DataTable GetSellableLookup()
        {
            return Db.Query(@"
                SELECT MedicineID,
                       MedicineName + ' ' + Strength + ' (' + DosageForm + ')' AS DisplayName,
                       UnitPrice,
                       QuantityInStock,
                       RequiresPrescription
                FROM dbo.Medicines
                WHERE IsActive = 1
                  AND QuantityInStock > 0
                  AND ExpiryDate >= CAST(GETDATE() AS DATE)
                ORDER BY MedicineName, Strength");
        }

        // The parameters shared by Insert and Update (every column except the id).
        private static SqlParameter[] ValueParameters(Medicine medicine)
        {
            return new SqlParameter[]
            {
                Db.P("@MedicineName", (medicine.MedicineName ?? "").Trim()),
                Db.P("@GenericName", EmptyToNull(medicine.GenericName)),
                Db.P("@CategoryID", medicine.CategoryID),
                Db.P("@SupplierID", medicine.SupplierID),
                Db.P("@DosageForm", (medicine.DosageForm ?? "").Trim()),
                Db.P("@Strength", (medicine.Strength ?? "").Trim()),
                Db.P("@UnitPrice", medicine.UnitPrice),
                Db.P("@QuantityInStock", medicine.QuantityInStock),
                Db.P("@ReorderLevel", medicine.ReorderLevel),
                Db.P("@ExpiryDate", medicine.ExpiryDate.Date),
                Db.P("@RequiresPrescription", medicine.RequiresPrescription),
                Db.P("@ImagePath", EmptyToNull(medicine.ImagePath)),
                Db.P("@IsActive", medicine.IsActive)
            };
        }

        // Optional text columns store NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
