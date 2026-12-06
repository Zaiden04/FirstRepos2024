using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>All SQL for the Suppliers table.</summary>
    public static class SupplierRepository
    {
        // Columns shown in the grid. The aliases become the column headers.
        // The sub-query counts the medicines of each supplier.
        private const string GridSelect = @"
            SELECT s.SupplierID,
                   s.SupplierName AS [Supplier],
                   s.ContactName  AS [Contact],
                   s.Phone,
                   s.Email,
                   s.Address,
                   (SELECT COUNT(*) FROM dbo.Medicines m WHERE m.SupplierID = s.SupplierID) AS [Medicines],
                   s.IsActive     AS Active
            FROM dbo.Suppliers s";

        /// <summary>All suppliers, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY s.SupplierName");
        }

        /// <summary>
        /// Suppliers filtered for the grid.
        /// text       : part of the supplier name, contact name, phone or e-mail ("" = no text filter)
        /// activeOnly : true = hide inactive suppliers
        /// </summary>
        public static DataTable Search(string text, bool activeOnly)
        {
            return Search(text, activeOnly, null);
        }

        /// <summary>
        /// The same search with one more filter:
        /// hasMedicines : true  = only suppliers that deliver at least one medicine,
        ///                false = only suppliers without medicines,
        ///                null  = all suppliers.
        /// </summary>
        public static DataTable Search(string text, bool activeOnly, bool? hasMedicines)
        {
            // @HasMedicines is -1 (all), 1 (with) or 0 (without). The CASE gives 1
            // when a medicine exists for the supplier and 0 when not.
            string sql = GridSelect + @"
            WHERE (@Text = '' OR s.SupplierName LIKE @Pattern
                              OR s.ContactName LIKE @Pattern
                              OR s.Phone LIKE @Pattern
                              OR s.Email LIKE @Pattern)
              AND (@ActiveOnly = 0 OR s.IsActive = 1)
              AND (@HasMedicines = -1
                   OR @HasMedicines = CASE WHEN EXISTS (SELECT 1 FROM dbo.Medicines m WHERE m.SupplierID = s.SupplierID)
                                           THEN 1 ELSE 0 END)
            ORDER BY s.SupplierName";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                Db.P("@ActiveOnly", activeOnly),
                Db.P("@HasMedicines", hasMedicines == null ? -1 : (hasMedicines.Value ? 1 : 0)));
        }

        /// <summary>One supplier, or null when the id does not exist. Uses a SqlDataReader.</summary>
        public static Supplier GetById(int supplierId)
        {
            const string sql = @"
                SELECT SupplierID, SupplierName, ContactName, Phone, Email, Address, IsActive
                FROM dbo.Suppliers
                WHERE SupplierID = @SupplierID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@SupplierID", supplierId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Supplier supplier = new Supplier();
                    supplier.SupplierID = reader.GetInt32(reader.GetOrdinal("SupplierID"));
                    supplier.SupplierName = reader.GetString(reader.GetOrdinal("SupplierName"));
                    supplier.ContactName = reader["ContactName"] as string;   // "as string" gives null for a NULL column
                    supplier.Phone = reader.GetString(reader.GetOrdinal("Phone"));
                    supplier.Email = reader["Email"] as string;
                    supplier.Address = reader["Address"] as string;
                    supplier.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                    return supplier;
                }
            }
        }

        /// <summary>
        /// Adds a supplier and returns the new SupplierID.
        /// The supplier name is UNIQUE: a duplicate raises SqlException 2627.
        /// </summary>
        public static int Insert(Supplier supplier)
        {
            const string sql = @"
                INSERT INTO dbo.Suppliers (SupplierName, ContactName, Phone, Email, Address, IsActive)
                VALUES (@SupplierName, @ContactName, @Phone, @Email, @Address, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@SupplierName", supplier.SupplierName),
                Db.P("@ContactName", EmptyToNull(supplier.ContactName)),
                Db.P("@Phone", supplier.Phone),
                Db.P("@Email", EmptyToNull(supplier.Email)),
                Db.P("@Address", EmptyToNull(supplier.Address)),
                Db.P("@IsActive", supplier.IsActive));

            return Convert.ToInt32(newId);
        }

        /// <summary>Saves the changes of an existing supplier. Returns the number of rows changed (0 or 1).</summary>
        public static int Update(Supplier supplier)
        {
            const string sql = @"
                UPDATE dbo.Suppliers
                SET SupplierName = @SupplierName,
                    ContactName  = @ContactName,
                    Phone        = @Phone,
                    Email        = @Email,
                    Address      = @Address,
                    IsActive     = @IsActive
                WHERE SupplierID = @SupplierID";

            return Db.Execute(sql,
                Db.P("@SupplierName", supplier.SupplierName),
                Db.P("@ContactName", EmptyToNull(supplier.ContactName)),
                Db.P("@Phone", supplier.Phone),
                Db.P("@Email", EmptyToNull(supplier.Email)),
                Db.P("@Address", EmptyToNull(supplier.Address)),
                Db.P("@IsActive", supplier.IsActive),
                Db.P("@SupplierID", supplier.SupplierID));
        }

        /// <summary>
        /// Deletes a supplier. SQL Server refuses (error 547) when medicines
        /// still belong to the supplier; the form shows a friendly message.
        /// </summary>
        public static int Delete(int supplierId)
        {
            return Db.Execute("DELETE FROM dbo.Suppliers WHERE SupplierID = @SupplierID",
                Db.P("@SupplierID", supplierId));
        }

        /// <summary>True when another supplier already uses this name. excludeSupplierId = the supplier being edited (0 for a new one).</summary>
        public static bool NameExists(string supplierName, int excludeSupplierId)
        {
            object count = Db.Scalar(@"
                SELECT COUNT(*) FROM dbo.Suppliers
                WHERE SupplierName = @SupplierName AND SupplierID <> @ExcludeSupplierID",
                Db.P("@SupplierName", (supplierName ?? "").Trim()),
                Db.P("@ExcludeSupplierID", excludeSupplierId));

            return Convert.ToInt32(count) > 0;
        }

        /// <summary>
        /// Active suppliers for a ComboBox: columns SupplierID and SupplierName.
        /// Use DisplayMember = "SupplierName" and ValueMember = "SupplierID".
        /// </summary>
        public static DataTable GetLookup()
        {
            return Db.Query(@"
                SELECT SupplierID, SupplierName
                FROM dbo.Suppliers
                WHERE IsActive = 1
                ORDER BY SupplierName");
        }

        /// <summary>
        /// All suppliers for the ComboBox of the Medicines form: columns SupplierID and SupplierName.
        /// Inactive suppliers are listed last and marked "(inactive)", so a medicine
        /// that still points to one can be shown and saved.
        /// </summary>
        public static DataTable GetLookupWithInactive()
        {
            return Db.Query(@"
                SELECT SupplierID,
                       SupplierName + CASE WHEN IsActive = 1 THEN '' ELSE ' (inactive)' END AS SupplierName
                FROM dbo.Suppliers
                ORDER BY IsActive DESC, SupplierName");
        }

        /// <summary>
        /// The medicines delivered by one supplier, with the category name
        /// (JOIN over Medicines and Categories).
        /// </summary>
        public static DataTable GetMedicines(int supplierId)
        {
            return Db.Query(@"
                SELECT m.MedicineID,
                       m.MedicineName    AS [Medicine],
                       m.Strength,
                       m.DosageForm      AS [Dosage Form],
                       c.CategoryName    AS [Category],
                       m.QuantityInStock AS [In Stock],
                       m.UnitPrice       AS [Unit Price],
                       m.IsActive        AS Active
                FROM dbo.Medicines m
                     INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
                WHERE m.SupplierID = @SupplierID
                ORDER BY m.MedicineName, m.Strength",
                Db.P("@SupplierID", supplierId));
        }

        // Optional text columns store NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
