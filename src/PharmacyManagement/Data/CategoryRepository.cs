using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;

namespace PharmacyManagement.Data
{
    /// <summary>All SQL for the Categories table.</summary>
    public static class CategoryRepository
    {
        /// <summary>All categories with their number of medicines, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Search("");
        }

        /// <summary>
        /// Categories filtered for the grid ("" = all categories).
        /// The text is searched in the name and in the description.
        /// The Medicines column counts the medicines of each category: LEFT JOIN + GROUP BY,
        /// so a category without medicines is still listed, with 0.
        /// </summary>
        public static DataTable Search(string text)
        {
            const string sql = @"
                SELECT c.CategoryID,
                       c.CategoryName      AS Category,
                       c.Description,
                       COUNT(m.MedicineID) AS Medicines
                FROM dbo.Categories c
                LEFT JOIN dbo.Medicines m ON m.CategoryID = c.CategoryID
                WHERE (@Text = '' OR c.CategoryName LIKE @Pattern OR c.Description LIKE @Pattern)
                GROUP BY c.CategoryID, c.CategoryName, c.Description
                ORDER BY c.CategoryName";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)));
        }

        /// <summary>One category, or null when the id does not exist. Uses a SqlDataReader.</summary>
        public static Category GetById(int categoryId)
        {
            const string sql = @"
                SELECT CategoryID, CategoryName, Description
                FROM dbo.Categories
                WHERE CategoryID = @CategoryID";

            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(Db.P("@CategoryID", categoryId));
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    Category category = new Category();
                    category.CategoryID = reader.GetInt32(reader.GetOrdinal("CategoryID"));
                    category.CategoryName = reader.GetString(reader.GetOrdinal("CategoryName"));
                    category.Description = reader["Description"] as string;    // null for a NULL column
                    return category;
                }
            }
        }

        /// <summary>
        /// Adds a category and returns the new CategoryID.
        /// A duplicate name is refused by SQL Server (unique constraint, error 2627).
        /// </summary>
        public static int Insert(Category category)
        {
            const string sql = @"
                INSERT INTO dbo.Categories (CategoryName, Description)
                VALUES (@CategoryName, @Description);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@CategoryName", category.CategoryName.Trim()),
                Db.P("@Description", EmptyToNull(category.Description)));

            return Convert.ToInt32(newId);
        }

        /// <summary>Saves the changes of an existing category. Returns the number of rows changed (0 or 1).</summary>
        public static int Update(Category category)
        {
            const string sql = @"
                UPDATE dbo.Categories
                SET CategoryName = @CategoryName,
                    Description  = @Description
                WHERE CategoryID = @CategoryID";

            return Db.Execute(sql,
                Db.P("@CategoryName", category.CategoryName.Trim()),
                Db.P("@Description", EmptyToNull(category.Description)),
                Db.P("@CategoryID", category.CategoryID));
        }

        /// <summary>
        /// Deletes a category. SQL Server refuses (error 547) while medicines still
        /// belong to the category; the form shows a friendly message.
        /// </summary>
        public static int Delete(int categoryId)
        {
            return Db.Execute("DELETE FROM dbo.Categories WHERE CategoryID = @CategoryID",
                Db.P("@CategoryID", categoryId));
        }

        /// <summary>
        /// All categories for a ComboBox or ListBox: columns CategoryID and CategoryName.
        /// Use DisplayMember = "CategoryName" and ValueMember = "CategoryID".
        /// </summary>
        public static DataTable GetLookup()
        {
            return Db.Query(@"
                SELECT CategoryID, CategoryName
                FROM dbo.Categories
                ORDER BY CategoryName");
        }

        /// <summary>How many medicines belong to the category.</summary>
        public static int CountMedicines(int categoryId)
        {
            return Convert.ToInt32(Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Medicines WHERE CategoryID = @CategoryID",
                Db.P("@CategoryID", categoryId)));
        }

        // The optional description stores NULL instead of an empty string.
        private static string EmptyToNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
