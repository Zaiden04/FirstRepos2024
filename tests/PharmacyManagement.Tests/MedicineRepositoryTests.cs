using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>Creates the rows the medicine and category tests need.</summary>
    internal static class MedicineTestData
    {
        /// <summary>Saves a new category and returns its id.</summary>
        public static int InsertCategory()
        {
            return CategoryRepository.Insert(new Category { CategoryName = TestDb.Unique("cat") });
        }

        /// <summary>Saves a new supplier (plain SQL: the supplier module is tested elsewhere) and returns its id.</summary>
        public static int InsertSupplier(bool isActive = true)
        {
            return Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Suppliers (SupplierName, Phone, IsActive)
                VALUES (@SupplierName, '+961 1 555 000', @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@SupplierName", TestDb.Unique("sup")),
                Db.P("@IsActive", isActive)));
        }

        public static void RemoveSupplier(int supplierId)
        {
            Db.Execute("DELETE FROM dbo.Suppliers WHERE SupplierID = @SupplierID", Db.P("@SupplierID", supplierId));
        }

        /// <summary>Builds (does not save) a valid, sellable medicine with a unique name.</summary>
        public static Medicine NewMedicine(int categoryId, int supplierId)
        {
            return new Medicine
            {
                MedicineName = TestDb.Unique("med"),
                GenericName = "Testamol",
                CategoryID = categoryId,
                SupplierID = supplierId,
                DosageForm = "Tablet",
                Strength = "500 mg",
                UnitPrice = 12.75m,
                QuantityInStock = 100,
                ReorderLevel = 10,
                ExpiryDate = DateTime.Today.AddYears(2),
                RequiresPrescription = false,
                ImagePath = null,
                IsActive = true
            };
        }

        /// <summary>Saves a new medicine and returns it with its MedicineID.</summary>
        public static Medicine InsertMedicine(int categoryId, int supplierId)
        {
            Medicine medicine = NewMedicine(categoryId, supplierId);
            medicine.MedicineID = MedicineRepository.Insert(medicine);
            return medicine;
        }
    }

    /// <summary>
    /// Every test gets its own category and supplier (created in the constructor,
    /// removed in Dispose), so the search filters can be checked on exactly the
    /// medicines of the test, whatever else is in the database.
    /// </summary>
    [Collection("Database")]
    public class MedicineRepositoryTests : IDisposable
    {
        private readonly int categoryId;
        private readonly int supplierId;
        private readonly List<int> medicineIds = new List<int>();

        public MedicineRepositoryTests(DatabaseFixture fixture)
        {
            categoryId = MedicineTestData.InsertCategory();
            supplierId = MedicineTestData.InsertSupplier();
        }

        public void Dispose()
        {
            foreach (int id in medicineIds)
            {
                MedicineRepository.Delete(id);
            }
            CategoryRepository.Delete(categoryId);
            MedicineTestData.RemoveSupplier(supplierId);
        }

        // A valid medicine in the category and supplier of this test (not saved yet).
        private Medicine NewMedicine()
        {
            return MedicineTestData.NewMedicine(categoryId, supplierId);
        }

        // Saves the medicine and remembers it for the clean-up.
        private Medicine Save(Medicine medicine)
        {
            medicine.MedicineID = MedicineRepository.Insert(medicine);
            medicineIds.Add(medicine.MedicineID);
            return medicine;
        }

        // Search limited to the category of this test.
        private List<int> SearchIds(string text = "", StockFilter stock = StockFilter.All,
            ExpiryFilter expiry = ExpiryFilter.All, int days = 0, bool activeOnly = false, bool prescriptionOnly = false)
        {
            DataTable table = MedicineRepository.Search(text, categoryId, null, stock, expiry, days, activeOnly, prescriptionOnly);
            return Ids(table);
        }

        private static List<int> Ids(DataTable table)
        {
            return table.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["MedicineID"])).ToList();
        }

        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Medicine medicine = NewMedicine();
            medicine.RequiresPrescription = true;
            medicine.ImagePath = "abc.png";
            medicine.ExpiryDate = new DateTime(2031, 3, 15);
            Save(medicine);

            Assert.True(medicine.MedicineID > 0);

            Medicine loaded = MedicineRepository.GetById(medicine.MedicineID);
            Assert.NotNull(loaded);
            Assert.Equal(medicine.MedicineName, loaded.MedicineName);
            Assert.Equal("Testamol", loaded.GenericName);
            Assert.Equal(categoryId, loaded.CategoryID);
            Assert.Equal(supplierId, loaded.SupplierID);
            Assert.Equal("Tablet", loaded.DosageForm);
            Assert.Equal("500 mg", loaded.Strength);
            Assert.Equal(12.75m, loaded.UnitPrice);
            Assert.Equal(100, loaded.QuantityInStock);
            Assert.Equal(10, loaded.ReorderLevel);
            Assert.Equal(new DateTime(2031, 3, 15), loaded.ExpiryDate);
            Assert.True(loaded.RequiresPrescription);
            Assert.Equal("abc.png", loaded.ImagePath);
            Assert.True(loaded.IsActive);

            // Names come from the JOINs.
            Assert.Equal(CategoryRepository.GetById(categoryId).CategoryName, loaded.CategoryName);
            Assert.StartsWith("sup_", loaded.SupplierName);
            Assert.Equal(medicine.MedicineName + " 500 mg (Tablet)", loaded.DisplayName);
        }

        [Fact]
        public void Empty_optional_texts_are_stored_as_null()
        {
            Medicine medicine = NewMedicine();
            medicine.GenericName = "  ";
            medicine.ImagePath = "";
            Save(medicine);

            Medicine loaded = MedicineRepository.GetById(medicine.MedicineID);
            Assert.Null(loaded.GenericName);
            Assert.Null(loaded.ImagePath);
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(MedicineRepository.GetById(-1));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Medicine medicine = Save(NewMedicine());
            int otherCategoryId = MedicineTestData.InsertCategory();
            int otherSupplierId = MedicineTestData.InsertSupplier();
            try
            {
                medicine.MedicineName = TestDb.Unique("changed");
                medicine.GenericName = "Otherol";
                medicine.CategoryID = otherCategoryId;
                medicine.SupplierID = otherSupplierId;
                medicine.DosageForm = "Syrup";
                medicine.Strength = "5 mg/ml";
                medicine.UnitPrice = 99.99m;
                medicine.QuantityInStock = 3;
                medicine.ReorderLevel = 25;
                medicine.ExpiryDate = new DateTime(2030, 12, 31);
                medicine.RequiresPrescription = true;
                medicine.ImagePath = "new.jpg";
                medicine.IsActive = false;

                Assert.Equal(1, MedicineRepository.Update(medicine));

                Medicine loaded = MedicineRepository.GetById(medicine.MedicineID);
                Assert.Equal(medicine.MedicineName, loaded.MedicineName);
                Assert.Equal("Otherol", loaded.GenericName);
                Assert.Equal(otherCategoryId, loaded.CategoryID);
                Assert.Equal(otherSupplierId, loaded.SupplierID);
                Assert.Equal("Syrup", loaded.DosageForm);
                Assert.Equal("5 mg/ml", loaded.Strength);
                Assert.Equal(99.99m, loaded.UnitPrice);
                Assert.Equal(3, loaded.QuantityInStock);
                Assert.Equal(25, loaded.ReorderLevel);
                Assert.Equal(new DateTime(2030, 12, 31), loaded.ExpiryDate);
                Assert.True(loaded.RequiresPrescription);
                Assert.Equal("new.jpg", loaded.ImagePath);
                Assert.False(loaded.IsActive);
            }
            finally
            {
                MedicineRepository.Delete(medicine.MedicineID);
                CategoryRepository.Delete(otherCategoryId);
                MedicineTestData.RemoveSupplier(otherSupplierId);
            }
        }

        [Fact]
        public void Update_of_a_missing_medicine_returns_zero()
        {
            Medicine ghost = NewMedicine();
            ghost.MedicineID = -1;

            Assert.Equal(0, MedicineRepository.Update(ghost));
        }

        [Fact]
        public void Update_with_the_loaded_stock_is_refused_when_a_sale_changed_the_stock_in_the_meantime()
        {
            // The form loads the medicine (stock 40) ...
            Medicine medicine = NewMedicine();
            medicine.QuantityInStock = 40;
            medicine.UnitPrice = 3.00m;
            Save(medicine);
            Medicine onScreen = MedicineRepository.GetById(medicine.MedicineID);

            // ... meanwhile 5 units are sold on another computer ...
            Db.Execute("UPDATE dbo.Medicines SET QuantityInStock = QuantityInStock - 5 WHERE MedicineID = @Id",
                Db.P("@Id", medicine.MedicineID));

            // ... and then the form saves a new price with the OLD quantity still on screen.
            onScreen.UnitPrice = 3.50m;
            BusinessRuleException error = Assert.Throws<BusinessRuleException>(
                () => MedicineRepository.Update(onScreen, 40));
            Assert.Contains("35", error.Message);

            // Nothing was saved: the sold units did not come back and the price is the old one.
            Medicine inDatabase = MedicineRepository.GetById(medicine.MedicineID);
            Assert.Equal(35, inDatabase.QuantityInStock);
            Assert.Equal(3.00m, inDatabase.UnitPrice);

            // After reloading (stock 35) the same change is accepted, also a stock correction.
            inDatabase.UnitPrice = 3.50m;
            inDatabase.QuantityInStock = 60;
            Assert.Equal(1, MedicineRepository.Update(inDatabase, 35));
            Medicine saved = MedicineRepository.GetById(medicine.MedicineID);
            Assert.Equal(3.50m, saved.UnitPrice);
            Assert.Equal(60, saved.QuantityInStock);
        }

        [Fact]
        public void Update_with_the_loaded_stock_returns_zero_for_a_missing_medicine()
        {
            Medicine medicine = NewMedicine();
            medicine.MedicineID = -1;
            Assert.Equal(0, MedicineRepository.Update(medicine, 10));
        }

        [Fact]
        public void Dosage_form_list_offers_every_form_used_in_the_database()
        {
            DataTable forms = Db.Query("SELECT DISTINCT DosageForm FROM dbo.Medicines");
            foreach (DataRow row in forms.Rows)
            {
                Assert.Contains((string)row["DosageForm"], Medicine.DosageForms);
            }
            Assert.Contains("Gel", Medicine.DosageForms);
            Assert.Contains("Nasal Spray", Medicine.DosageForms);
        }

        [Fact]
        public void Delete_removes_the_medicine()
        {
            Medicine medicine = Save(NewMedicine());

            Assert.Equal(1, MedicineRepository.Delete(medicine.MedicineID));
            Assert.Null(MedicineRepository.GetById(medicine.MedicineID));
            Assert.Equal(0, MedicineRepository.Delete(medicine.MedicineID));
        }

        // ------------------------------------------------------------------ constraints

        [Fact]
        public void Duplicate_name_strength_and_form_is_rejected()
        {
            Medicine first = Save(NewMedicine());

            Medicine copy = NewMedicine();
            copy.MedicineName = first.MedicineName;
            SqlException ex = Assert.Throws<SqlException>(() => MedicineRepository.Insert(copy));
            Assert.True(Db.IsUniqueViolation(ex));

            // The same name with another strength or another form is a different medicine.
            copy.Strength = "250 mg";
            Save(copy);
            Medicine syrup = NewMedicine();
            syrup.MedicineName = first.MedicineName;
            syrup.DosageForm = "Syrup";
            Save(syrup);

            // Changing it back into a duplicate is refused too.
            copy.Strength = first.Strength;
            SqlException updateError = Assert.Throws<SqlException>(() => MedicineRepository.Update(copy));
            Assert.True(Db.IsUniqueViolation(updateError));
        }

        [Fact]
        public void Negative_price_is_rejected_by_the_check_constraint()
        {
            Medicine medicine = NewMedicine();
            medicine.UnitPrice = -0.01m;

            SqlException ex = Assert.Throws<SqlException>(() => MedicineRepository.Insert(medicine));

            Assert.Equal(547, ex.Number);
            Assert.Contains("CHECK constraint", ex.Message);
            Assert.Contains("CK_Medicines_UnitPrice", ex.Message);
        }

        [Fact]
        public void Negative_stock_and_reorder_level_are_rejected_by_the_check_constraints()
        {
            Medicine negativeStock = NewMedicine();
            negativeStock.QuantityInStock = -1;
            SqlException stockError = Assert.Throws<SqlException>(() => MedicineRepository.Insert(negativeStock));
            Assert.Equal(547, stockError.Number);
            Assert.Contains("CK_Medicines_QuantityInStock", stockError.Message);

            Medicine negativeReorder = NewMedicine();
            negativeReorder.ReorderLevel = -1;
            SqlException reorderError = Assert.Throws<SqlException>(() => MedicineRepository.Insert(negativeReorder));
            Assert.Equal(547, reorderError.Number);
            Assert.Contains("CK_Medicines_ReorderLevel", reorderError.Message);

            // The same rule applies to an update, and the old value is kept.
            Medicine saved = Save(NewMedicine());
            saved.QuantityInStock = -5;
            Assert.Throws<SqlException>(() => MedicineRepository.Update(saved));
            Assert.Equal(100, MedicineRepository.GetById(saved.MedicineID).QuantityInStock);
        }

        [Fact]
        public void Unknown_category_or_supplier_is_rejected_by_the_foreign_keys()
        {
            Medicine noCategory = NewMedicine();
            noCategory.CategoryID = -1;
            SqlException categoryError = Assert.Throws<SqlException>(() => MedicineRepository.Insert(noCategory));
            Assert.True(Db.IsForeignKeyViolation(categoryError));
            Assert.Contains("FK_Medicines_Categories", categoryError.Message);

            Medicine noSupplier = NewMedicine();
            noSupplier.SupplierID = -1;
            SqlException supplierError = Assert.Throws<SqlException>(() => MedicineRepository.Insert(noSupplier));
            Assert.True(Db.IsForeignKeyViolation(supplierError));
            Assert.Contains("FK_Medicines_Suppliers", supplierError.Message);
        }

        [Fact]
        public void Delete_is_blocked_by_the_foreign_key_when_the_medicine_was_sold()
        {
            Medicine medicine = Save(NewMedicine());
            Employee employee = TestDb.InsertEmployee();
            int saleId = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Sales (EmployeeID, PaymentMethod, TotalAmount) VALUES (@EmployeeID, 'Cash', 12.75);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@EmployeeID", employee.EmployeeID)));
            try
            {
                Db.Execute("INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice) VALUES (@SaleID, @MedicineID, 1, 12.75)",
                    Db.P("@SaleID", saleId), Db.P("@MedicineID", medicine.MedicineID));

                SqlException ex = Assert.Throws<SqlException>(() => MedicineRepository.Delete(medicine.MedicineID));

                Assert.Equal(547, ex.Number);
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.Contains("DELETE statement", ex.Message);
                Assert.NotNull(MedicineRepository.GetById(medicine.MedicineID));    // still there
            }
            finally
            {
                // Deleting the sale also deletes its line (ON DELETE CASCADE).
                Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @SaleID", Db.P("@SaleID", saleId));
                TestDb.RemoveEmployee(employee.EmployeeID);
            }

            // Without the sale the medicine can be deleted.
            Assert.Equal(1, MedicineRepository.Delete(medicine.MedicineID));
        }

        [Fact]
        public void A_seeded_medicine_that_was_sold_cannot_be_deleted()
        {
            // Seed data: sale 1 contains medicine 7.
            SqlException ex = Assert.Throws<SqlException>(() => MedicineRepository.Delete(7));

            Assert.True(Db.IsForeignKeyViolation(ex));
            Assert.NotNull(MedicineRepository.GetById(7));
        }

        // ------------------------------------------------------------------ grid

        [Fact]
        public void GetAll_shows_category_and_supplier_names_through_joins()
        {
            Medicine medicine = Save(NewMedicine());

            DataTable all = MedicineRepository.GetAll();

            Assert.Equal(new[] { "MedicineID", "Medicine", "Generic Name", "Category", "Supplier", "Form", "Strength",
                    "Price", "Stock", "Reorder Level", "Expiry Date", "Prescription", "Active" },
                all.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());

            DataRow row = all.Rows.Cast<DataRow>().Single(r => Convert.ToInt32(r["MedicineID"]) == medicine.MedicineID);
            Assert.Equal(medicine.MedicineName, row["Medicine"]);
            Assert.Equal(CategoryRepository.GetById(categoryId).CategoryName, row["Category"]);
            Assert.StartsWith("sup_", (string)row["Supplier"]);
            Assert.Equal(12.75m, row["Price"]);
            Assert.Equal(100, row["Stock"]);

            // Search without any filter returns the same rows as GetAll.
            DataTable unfiltered = MedicineRepository.Search("", null, null, StockFilter.All, ExpiryFilter.All, 0, false, false);
            Assert.Equal(all.Rows.Count, unfiltered.Rows.Count);
        }

        // ------------------------------------------------------------------ search filters

        [Fact]
        public void Search_by_text_matches_name_or_generic_name()
        {
            string marker = TestDb.Unique("gen");
            Medicine byName = Save(NewMedicine());
            Medicine byGeneric = NewMedicine();
            byGeneric.GenericName = "Some " + marker + " acid";
            Save(byGeneric);

            Assert.Equal(new[] { byName.MedicineID }, SearchIds(byName.MedicineName.Substring(3).ToUpper()));
            Assert.Equal(new[] { byGeneric.MedicineID }, SearchIds("  " + marker + " "));
            Assert.Empty(SearchIds(TestDb.Unique("nothing")));
            Assert.Equal(2, SearchIds("").Count);
            Assert.Equal(2, SearchIds(null).Count);

            // Wildcards typed by the user are ordinary characters.
            Assert.Empty(SearchIds("%" + marker.Substring(0, 3) + "%zzz"));
            Assert.Empty(SearchIds("m_d"));
        }

        [Fact]
        public void Search_by_category()
        {
            Medicine mine = Save(NewMedicine());
            int otherCategoryId = MedicineTestData.InsertCategory();
            Medicine other = MedicineTestData.InsertMedicine(otherCategoryId, supplierId);
            try
            {
                List<int> result = Ids(MedicineRepository.Search("", categoryId, null, StockFilter.All, ExpiryFilter.All, 0, false, false));
                Assert.Equal(new[] { mine.MedicineID }, result);

                List<int> otherResult = Ids(MedicineRepository.Search("", otherCategoryId, null, StockFilter.All, ExpiryFilter.All, 0, false, false));
                Assert.Equal(new[] { other.MedicineID }, otherResult);

                Assert.Empty(MedicineRepository.Search("", -1, null, StockFilter.All, ExpiryFilter.All, 0, false, false).Rows);
            }
            finally
            {
                MedicineRepository.Delete(other.MedicineID);
                CategoryRepository.Delete(otherCategoryId);
            }
        }

        [Fact]
        public void Search_by_supplier()
        {
            Medicine mine = Save(NewMedicine());
            int otherSupplierId = MedicineTestData.InsertSupplier();
            Medicine other = MedicineTestData.InsertMedicine(categoryId, otherSupplierId);
            try
            {
                Assert.Equal(new[] { mine.MedicineID },
                    Ids(MedicineRepository.Search("", null, supplierId, StockFilter.All, ExpiryFilter.All, 0, false, false)));
                Assert.Equal(new[] { other.MedicineID },
                    Ids(MedicineRepository.Search("", categoryId, otherSupplierId, StockFilter.All, ExpiryFilter.All, 0, false, false)));
                Assert.Equal(2, SearchIds().Count);
            }
            finally
            {
                MedicineRepository.Delete(other.MedicineID);
                MedicineTestData.RemoveSupplier(otherSupplierId);
            }
        }

        [Fact]
        public void Search_by_stock_filter()
        {
            Medicine plenty = NewMedicine();        // 100 in stock, reorder level 10
            Save(plenty);
            Medicine atLevel = NewMedicine();
            atLevel.QuantityInStock = 10;           // exactly at the reorder level = low
            Save(atLevel);
            Medicine low = NewMedicine();
            low.QuantityInStock = 4;
            Save(low);
            Medicine none = NewMedicine();
            none.QuantityInStock = 0;
            Save(none);

            Assert.Equal(4, SearchIds(stock: StockFilter.All).Count);

            List<int> lowStock = SearchIds(stock: StockFilter.LowStock);
            Assert.Equal(new[] { atLevel.MedicineID, low.MedicineID, none.MedicineID }.OrderBy(i => i), lowStock.OrderBy(i => i));

            Assert.Equal(new[] { none.MedicineID }, SearchIds(stock: StockFilter.OutOfStock));
        }

        [Fact]
        public void Search_by_expiry_filter()
        {
            Medicine expired = NewMedicine();
            expired.ExpiryDate = DateTime.Today.AddDays(-10);
            Save(expired);
            Medicine soon = NewMedicine();
            soon.ExpiryDate = DateTime.Today.AddDays(30);
            Save(soon);
            Medicine later = NewMedicine();
            later.ExpiryDate = DateTime.Today.AddDays(200);
            Save(later);

            Assert.Equal(3, SearchIds(expiry: ExpiryFilter.All).Count);
            Assert.Equal(new[] { expired.MedicineID }, SearchIds(expiry: ExpiryFilter.Expired));

            // "Expiring within" means not expired yet.
            Assert.Equal(new[] { soon.MedicineID }, SearchIds(expiry: ExpiryFilter.ExpiringWithinDays, days: 60));
            Assert.Empty(SearchIds(expiry: ExpiryFilter.ExpiringWithinDays, days: 20));
            Assert.Equal(new[] { soon.MedicineID, later.MedicineID }.OrderBy(i => i),
                SearchIds(expiry: ExpiryFilter.ExpiringWithinDays, days: 365).OrderBy(i => i));

            // The number of days is ignored by the other filters.
            Assert.Equal(3, SearchIds(expiry: ExpiryFilter.All, days: 5).Count);
        }

        [Fact]
        public void Search_active_only_and_prescription_only()
        {
            Medicine normal = Save(NewMedicine());
            Medicine inactive = NewMedicine();
            inactive.IsActive = false;
            Save(inactive);
            Medicine prescription = NewMedicine();
            prescription.RequiresPrescription = true;
            Save(prescription);

            Assert.Equal(3, SearchIds().Count);
            Assert.Equal(new[] { normal.MedicineID, prescription.MedicineID }.OrderBy(i => i),
                SearchIds(activeOnly: true).OrderBy(i => i));
            Assert.Equal(new[] { prescription.MedicineID }, SearchIds(prescriptionOnly: true));
        }

        [Fact]
        public void Search_filters_can_be_combined()
        {
            Medicine match = NewMedicine();
            match.QuantityInStock = 2;
            match.ExpiryDate = DateTime.Today.AddDays(15);
            match.RequiresPrescription = true;
            Save(match);
            Medicine wrongStock = NewMedicine();
            wrongStock.ExpiryDate = DateTime.Today.AddDays(15);
            wrongStock.RequiresPrescription = true;
            Save(wrongStock);
            Medicine inactive = NewMedicine();
            inactive.QuantityInStock = 2;
            inactive.ExpiryDate = DateTime.Today.AddDays(15);
            inactive.RequiresPrescription = true;
            inactive.IsActive = false;
            Save(inactive);

            List<int> result = SearchIds("med_", StockFilter.LowStock, ExpiryFilter.ExpiringWithinDays, 60, true, true);

            Assert.Equal(new[] { match.MedicineID }, result);
        }

        [Fact]
        public void A_sql_injection_attempt_in_the_search_text_is_just_text()
        {
            Medicine medicine = Save(NewMedicine());

            Assert.Empty(SearchIds("' OR 1=1; DELETE FROM dbo.SaleItems; --"));
            Assert.NotNull(MedicineRepository.GetById(medicine.MedicineID));
            Assert.True(Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.SaleItems")) > 0);
        }

        [Fact]
        public void GetByCategory_lists_only_the_medicines_of_that_category()
        {
            Medicine first = Save(NewMedicine());
            Medicine second = Save(NewMedicine());

            DataTable table = MedicineRepository.GetByCategory(categoryId);

            Assert.Equal(new[] { first.MedicineID, second.MedicineID }.OrderBy(i => i), Ids(table).OrderBy(i => i));
            Assert.Contains("Supplier", table.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            Assert.StartsWith("sup_", (string)table.Rows[0]["Supplier"]);
            Assert.Empty(MedicineRepository.GetByCategory(-1).Rows);
        }

        // ------------------------------------------------------------------ lookups

        [Fact]
        public void GetSellableLookup_excludes_expired_inactive_and_out_of_stock_medicines()
        {
            Medicine sellable = NewMedicine();
            sellable.RequiresPrescription = true;
            Save(sellable);
            Medicine expiresToday = NewMedicine();          // the last day it may still be sold
            expiresToday.ExpiryDate = DateTime.Today;
            Save(expiresToday);
            Medicine expired = NewMedicine();
            expired.ExpiryDate = DateTime.Today.AddDays(-2);
            Save(expired);
            Medicine inactive = NewMedicine();
            inactive.IsActive = false;
            Save(inactive);
            Medicine outOfStock = NewMedicine();
            outOfStock.QuantityInStock = 0;
            Save(outOfStock);

            DataTable lookup = MedicineRepository.GetSellableLookup();
            List<int> ids = Ids(lookup);

            Assert.Equal(new[] { "MedicineID", "DisplayName", "UnitPrice", "QuantityInStock", "RequiresPrescription" },
                lookup.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());

            Assert.Contains(sellable.MedicineID, ids);
            Assert.Contains(expiresToday.MedicineID, ids);
            Assert.DoesNotContain(expired.MedicineID, ids);
            Assert.DoesNotContain(inactive.MedicineID, ids);
            Assert.DoesNotContain(outOfStock.MedicineID, ids);

            DataRow row = lookup.Rows.Cast<DataRow>().Single(r => Convert.ToInt32(r["MedicineID"]) == sellable.MedicineID);
            Assert.Equal(sellable.MedicineName + " 500 mg (Tablet)", row["DisplayName"]);
            Assert.Equal(12.75m, row["UnitPrice"]);
            Assert.Equal(100, row["QuantityInStock"]);
            Assert.Equal(true, row["RequiresPrescription"]);

            // Seed data: medicine 30 is inactive.
            Assert.DoesNotContain(30, ids);
        }

        [Fact]
        public void Supplier_lookup_with_inactive_lists_all_suppliers_and_marks_the_inactive_ones()
        {
            int inactiveSupplierId = MedicineTestData.InsertSupplier(false);
            try
            {
                DataTable lookup = SupplierRepository.GetLookupWithInactive();

                Assert.Equal(new[] { "SupplierID", "SupplierName" },
                    lookup.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());

                DataRow active = lookup.Rows.Cast<DataRow>().Single(r => Convert.ToInt32(r["SupplierID"]) == supplierId);
                DataRow inactive = lookup.Rows.Cast<DataRow>().Single(r => Convert.ToInt32(r["SupplierID"]) == inactiveSupplierId);
                Assert.DoesNotContain("(inactive)", (string)active["SupplierName"]);
                Assert.EndsWith(" (inactive)", (string)inactive["SupplierName"]);

                // Active suppliers come first.
                Assert.True(lookup.Rows.IndexOf(active) < lookup.Rows.IndexOf(inactive));
            }
            finally
            {
                MedicineTestData.RemoveSupplier(inactiveSupplierId);
            }
        }

        [Fact]
        public void Model_flags_follow_stock_and_expiry()
        {
            Medicine medicine = NewMedicine();
            Assert.False(medicine.IsLowStock);
            Assert.False(medicine.IsExpired);

            medicine.QuantityInStock = medicine.ReorderLevel;
            medicine.ExpiryDate = DateTime.Today.AddDays(-1);
            Assert.True(medicine.IsLowStock);
            Assert.True(medicine.IsExpired);

            Assert.Contains("Tablet", Medicine.DosageForms);
            Assert.Equal(12, Medicine.DosageForms.Length);
        }
    }
}
