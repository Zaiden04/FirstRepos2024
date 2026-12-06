using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>Checks the database itself: tables, sample data and constraints.</summary>
    [Collection("Database")]
    public class SchemaTests
    {
        [Theory]
        [InlineData("Employees")]
        [InlineData("Users")]
        [InlineData("Customers")]
        [InlineData("Categories")]
        [InlineData("Suppliers")]
        [InlineData("Medicines")]
        [InlineData("Prescriptions")]
        [InlineData("Sales")]
        [InlineData("SaleItems")]
        public void Table_exists_with_a_primary_key(string tableName)
        {
            object tables = Db.Scalar(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = @Name",
                Db.P("@Name", tableName));
            object primaryKeys = Db.Scalar(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE TABLE_NAME = @Name AND CONSTRAINT_TYPE = 'PRIMARY KEY' AND CONSTRAINT_NAME = @Pk",
                Db.P("@Name", tableName), Db.P("@Pk", "PK_" + tableName));

            Assert.Equal(1, Convert.ToInt32(tables));
            Assert.Equal(1, Convert.ToInt32(primaryKeys));
        }

        [Theory]
        [InlineData("FK_Users_Employees")]
        [InlineData("FK_Medicines_Categories")]
        [InlineData("FK_Medicines_Suppliers")]
        [InlineData("FK_Prescriptions_Customers")]
        [InlineData("FK_Sales_Customers")]
        [InlineData("FK_Sales_Employees")]
        [InlineData("FK_Sales_Prescriptions")]
        [InlineData("FK_SaleItems_Sales")]
        [InlineData("FK_SaleItems_Medicines")]
        public void Foreign_key_exists(string constraintName)
        {
            object count = Db.Scalar("SELECT COUNT(*) FROM sys.foreign_keys WHERE name = @Name", Db.P("@Name", constraintName));

            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Only_SaleItems_to_Sales_cascades_on_delete()
        {
            DataTable cascading = Db.Query("SELECT name FROM sys.foreign_keys WHERE delete_referential_action <> 0");

            Assert.Single(cascading.Rows);
            Assert.Equal("FK_SaleItems_Sales", cascading.Rows[0]["name"]);
        }

        [Fact]
        public void Seed_data_has_enough_rows()
        {
            Assert.True(Count("Employees") >= 6);
            Assert.True(Count("Users") >= 2);
            Assert.True(Count("Customers") >= 12);
            Assert.True(Count("Categories") >= 6);
            Assert.True(Count("Suppliers") >= 5);
            Assert.True(Count("Medicines") >= 25);
            Assert.True(Count("Prescriptions") >= 8);
            Assert.True(Count("Sales") >= 15);
            Assert.True(Count("SaleItems") >= 35);
        }

        [Fact]
        public void Seeded_sales_totals_match_their_items()
        {
            // Only the seeded sales (ids 1 to 19), so sales created by other tests do not matter.
            DataTable wrong = Db.Query(@"
                SELECT s.SaleID
                FROM dbo.Sales s
                JOIN dbo.SaleItems i ON i.SaleID = s.SaleID
                WHERE s.SaleID <= 19
                GROUP BY s.SaleID, s.TotalAmount
                HAVING s.TotalAmount <> SUM(i.Quantity * i.UnitPrice)");

            Assert.Empty(wrong.Rows);
        }

        [Fact]
        public void Seed_data_has_low_stock_expiring_expired_and_prescription_medicines()
        {
            Assert.True(ScalarInt("SELECT COUNT(*) FROM dbo.Medicines WHERE MedicineID <= 30 AND QuantityInStock <= ReorderLevel") >= 3);
            Assert.True(ScalarInt("SELECT COUNT(*) FROM dbo.Medicines WHERE MedicineID <= 30 AND ExpiryDate < CAST(GETDATE() AS DATE)") >= 1);
            Assert.True(ScalarInt("SELECT COUNT(*) FROM dbo.Medicines WHERE MedicineID <= 30 AND ExpiryDate BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(DAY, 60, CAST(GETDATE() AS DATE))") >= 2);
            Assert.True(ScalarInt("SELECT COUNT(*) FROM dbo.Medicines WHERE MedicineID <= 30 AND RequiresPrescription = 1") >= 5);
        }

        // ------------------------------------------------------------------ CHECK constraints

        [Fact]
        public void Users_role_must_be_Admin_or_User()
        {
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                "INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES (@Username, 'x', 'Manager')",
                Db.P("@Username", TestDb.Unique("usr"))));

            Assert.Equal(547, ex.Number);
            Assert.Contains("CK_Users_Role", ex.Message);
        }

        [Fact]
        public void Sales_payment_method_must_be_Cash_Card_or_Insurance()
        {
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                "INSERT INTO dbo.Sales (EmployeeID, PaymentMethod) VALUES (1, 'Bitcoin')"));

            Assert.Equal(547, ex.Number);
            Assert.Contains("CK_Sales_PaymentMethod", ex.Message);
        }

        [Fact]
        public void Negative_price_is_rejected()
        {
            SqlException ex = Assert.Throws<SqlException>(() => InsertMedicine(TestDb.Unique("med"), -0.01m, 5));

            Assert.Equal(547, ex.Number);
            Assert.Contains("CK_Medicines_UnitPrice", ex.Message);
        }

        [Fact]
        public void Negative_stock_is_rejected()
        {
            SqlException onInsert = Assert.Throws<SqlException>(() => InsertMedicine(TestDb.Unique("med"), 1.00m, -1));
            Assert.Contains("CK_Medicines_QuantityInStock", onInsert.Message);

            // Selling more than there is in stock must also fail (seed medicine 1 has less than 100000).
            SqlException onUpdate = Assert.Throws<SqlException>(() => Db.Execute(
                "UPDATE dbo.Medicines SET QuantityInStock = QuantityInStock - 100000 WHERE MedicineID = 1"));
            Assert.Equal(547, onUpdate.Number);
        }

        [Fact]
        public void Sale_item_quantity_must_be_greater_than_zero()
        {
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                "INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice) VALUES (1, 30, 0, 1.00)"));

            Assert.Equal(547, ex.Number);
            Assert.Contains("CK_SaleItems_Quantity", ex.Message);
        }

        // ------------------------------------------------------------------ UNIQUE constraints

        [Fact]
        public void Category_name_is_unique()
        {
            string name = TestDb.Unique("cat");
            Db.Execute("INSERT INTO dbo.Categories (CategoryName) VALUES (@Name)", Db.P("@Name", name));
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                    "INSERT INTO dbo.Categories (CategoryName) VALUES (@Name)", Db.P("@Name", name)));

                Assert.True(Db.IsUniqueViolation(ex));
                Assert.Contains("UQ_Categories_CategoryName", ex.Message);
            }
            finally
            {
                Db.Execute("DELETE FROM dbo.Categories WHERE CategoryName = @Name", Db.P("@Name", name));
            }
        }

        [Fact]
        public void Same_medicine_twice_in_one_sale_is_rejected()
        {
            // Seed sale 1 already contains medicine 7.
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(
                "INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice) VALUES (1, 7, 1, 1.00)"));

            Assert.True(Db.IsUniqueViolation(ex));
        }

        // ------------------------------------------------------------------ foreign keys in action

        [Fact]
        public void Category_with_medicines_cannot_be_deleted()
        {
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute("DELETE FROM dbo.Categories WHERE CategoryID = 1"));

            Assert.True(Db.IsForeignKeyViolation(ex));
            Assert.Contains("FK_Medicines_Categories", ex.Message);
        }

        [Fact]
        public void Medicine_with_an_unknown_category_cannot_be_inserted()
        {
            SqlException ex = Assert.Throws<SqlException>(() => Db.Execute(@"
                INSERT INTO dbo.Medicines (MedicineName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice, ExpiryDate)
                VALUES (@Name, -1, 1, 'Tablet', '1 mg', 1.00, '2099-01-01')",
                Db.P("@Name", TestDb.Unique("med"))));

            Assert.True(Db.IsForeignKeyViolation(ex));
        }

        [Fact]
        public void Deleting_a_sale_also_deletes_its_items()
        {
            int saleId = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Sales (EmployeeID, PaymentMethod) VALUES (1, 'Card');
                SELECT CAST(SCOPE_IDENTITY() AS INT);"));
            Db.Execute("INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice) VALUES (@SaleID, 1, 1, 2.50)",
                Db.P("@SaleID", saleId));

            Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @SaleID", Db.P("@SaleID", saleId));

            Assert.Equal(0, ScalarInt("SELECT COUNT(*) FROM dbo.SaleItems WHERE SaleID = " + saleId));
        }

        // ------------------------------------------------------------------ Db helpers

        [Fact]
        public void Db_P_sends_null_as_database_null()
        {
            Assert.Equal(DBNull.Value, Db.P("@Value", null).Value);
            Assert.Null(Db.Scalar("SELECT @Value", Db.P("@Value", null)));
            Assert.Equal(5, Db.Scalar("SELECT @Value", Db.P("@Value", 5)));
        }

        [Fact]
        public void Db_LikePattern_escapes_the_wildcards()
        {
            Assert.Equal("%pan%", Db.LikePattern(" pan "));
            Assert.Equal("%%", Db.LikePattern(null));
            Assert.Equal("%50[%]%", Db.LikePattern("50%"));
            Assert.Equal("%a[_]b%", Db.LikePattern("a_b"));
            Assert.Equal("%[[]x]%", Db.LikePattern("[x]"));
        }

        [Fact]
        public void Db_TestConnection_reports_success_and_failure()
        {
            string error;
            Assert.True(Db.TestConnection(out error));
            Assert.Null(error);

            string good = Db.ConnectionString;
            try
            {
                Db.ConnectionString = "Server=127.0.0.1,1;Database=Nope;User Id=x;Password=y;Connect Timeout=1;TrustServerCertificate=True;Encrypt=False";
                Assert.False(Db.TestConnection(out error));
                Assert.False(string.IsNullOrEmpty(error));
            }
            finally
            {
                Db.ConnectionString = good;
            }
        }

        // ------------------------------------------------------------------ helpers

        private static int Count(string tableName)
        {
            // tableName comes from the constants in this file, never from user input.
            return ScalarInt("SELECT COUNT(*) FROM dbo." + tableName);
        }

        private static int ScalarInt(string sql)
        {
            return Convert.ToInt32(Db.Scalar(sql));
        }

        private static void InsertMedicine(string name, decimal price, int quantity)
        {
            Db.Execute(@"
                INSERT INTO dbo.Medicines (MedicineName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice, QuantityInStock, ExpiryDate)
                VALUES (@Name, 1, 1, 'Tablet', '1 mg', @Price, @Quantity, '2099-01-01')",
                Db.P("@Name", name), Db.P("@Price", price), Db.P("@Quantity", quantity));
        }
    }
}
