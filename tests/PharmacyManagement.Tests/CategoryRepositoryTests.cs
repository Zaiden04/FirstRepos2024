using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class CategoryRepositoryTests
    {
        private static Category InsertCategory(string description = "Created by a test")
        {
            Category category = new Category { CategoryName = TestDb.Unique("cat"), Description = description };
            category.CategoryID = CategoryRepository.Insert(category);
            return category;
        }

        private static DataRow FindRow(DataTable table, string idColumn, int id)
        {
            foreach (DataRow row in table.Rows)
            {
                if (Convert.ToInt32(row[idColumn]) == id)
                {
                    return row;
                }
            }
            return null;
        }

        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Category category = InsertCategory("Round trip");
            try
            {
                Assert.True(category.CategoryID > 0);

                Category loaded = CategoryRepository.GetById(category.CategoryID);
                Assert.NotNull(loaded);
                Assert.Equal(category.CategoryName, loaded.CategoryName);
                Assert.Equal("Round trip", loaded.Description);
            }
            finally
            {
                CategoryRepository.Delete(category.CategoryID);
            }
        }

        [Fact]
        public void Empty_description_is_stored_as_null_and_name_is_trimmed()
        {
            string name = TestDb.Unique("cat");
            Category category = new Category { CategoryName = "  " + name + "  ", Description = "   " };
            category.CategoryID = CategoryRepository.Insert(category);
            try
            {
                Category loaded = CategoryRepository.GetById(category.CategoryID);
                Assert.Equal(name, loaded.CategoryName);
                Assert.Null(loaded.Description);
            }
            finally
            {
                CategoryRepository.Delete(category.CategoryID);
            }
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(CategoryRepository.GetById(-1));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Category category = InsertCategory();
            try
            {
                category.CategoryName = TestDb.Unique("renamed");
                category.Description = "Changed";

                Assert.Equal(1, CategoryRepository.Update(category));

                Category loaded = CategoryRepository.GetById(category.CategoryID);
                Assert.Equal(category.CategoryName, loaded.CategoryName);
                Assert.Equal("Changed", loaded.Description);
            }
            finally
            {
                CategoryRepository.Delete(category.CategoryID);
            }
        }

        [Fact]
        public void Update_of_a_missing_category_returns_zero()
        {
            Category ghost = new Category { CategoryID = -1, CategoryName = TestDb.Unique("ghost") };

            Assert.Equal(0, CategoryRepository.Update(ghost));
        }

        [Fact]
        public void Delete_removes_the_category()
        {
            Category category = InsertCategory();

            Assert.Equal(1, CategoryRepository.Delete(category.CategoryID));
            Assert.Null(CategoryRepository.GetById(category.CategoryID));
            Assert.Equal(0, CategoryRepository.Delete(category.CategoryID));
        }

        // ------------------------------------------------------------------ constraints

        [Fact]
        public void Duplicate_name_is_rejected_on_insert_and_on_update()
        {
            Category first = InsertCategory();
            Category second = InsertCategory();
            try
            {
                Category copy = new Category { CategoryName = first.CategoryName };
                SqlException insertError = Assert.Throws<SqlException>(() => CategoryRepository.Insert(copy));
                Assert.True(Db.IsUniqueViolation(insertError));

                second.CategoryName = first.CategoryName;
                SqlException updateError = Assert.Throws<SqlException>(() => CategoryRepository.Update(second));
                Assert.True(Db.IsUniqueViolation(updateError));
            }
            finally
            {
                CategoryRepository.Delete(first.CategoryID);
                CategoryRepository.Delete(second.CategoryID);
            }
        }

        [Fact]
        public void Delete_is_blocked_by_the_foreign_key_while_the_category_has_medicines()
        {
            Category category = InsertCategory();
            int supplierId = MedicineTestData.InsertSupplier();
            Medicine medicine = MedicineTestData.InsertMedicine(category.CategoryID, supplierId);
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => CategoryRepository.Delete(category.CategoryID));

                Assert.Equal(547, ex.Number);
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.Contains("DELETE statement", ex.Message);    // UiHelper uses this text for the friendly message
                Assert.NotNull(CategoryRepository.GetById(category.CategoryID));    // still there

                // Once the medicine is gone the category can be deleted.
                MedicineRepository.Delete(medicine.MedicineID);
                Assert.Equal(1, CategoryRepository.Delete(category.CategoryID));
            }
            finally
            {
                MedicineRepository.Delete(medicine.MedicineID);
                CategoryRepository.Delete(category.CategoryID);
                MedicineTestData.RemoveSupplier(supplierId);
            }
        }

        // ------------------------------------------------------------------ lists

        [Fact]
        public void GetAll_and_Search_count_the_medicines_of_each_category()
        {
            Category empty = InsertCategory();
            Category withTwo = InsertCategory();
            int supplierId = MedicineTestData.InsertSupplier();
            Medicine one = MedicineTestData.InsertMedicine(withTwo.CategoryID, supplierId);
            Medicine two = MedicineTestData.InsertMedicine(withTwo.CategoryID, supplierId);
            try
            {
                DataTable all = CategoryRepository.GetAll();
                Assert.Equal(new[] { "CategoryID", "Category", "Description", "Medicines" },
                    all.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());

                Assert.Equal(0, Convert.ToInt32(FindRow(all, "CategoryID", empty.CategoryID)["Medicines"]));
                Assert.Equal(2, Convert.ToInt32(FindRow(all, "CategoryID", withTwo.CategoryID)["Medicines"]));

                Assert.Equal(0, CategoryRepository.CountMedicines(empty.CategoryID));
                Assert.Equal(2, CategoryRepository.CountMedicines(withTwo.CategoryID));

                // Seed data: category 1 has medicines.
                Assert.True(Convert.ToInt32(FindRow(all, "CategoryID", 1)["Medicines"]) > 0);
            }
            finally
            {
                MedicineRepository.Delete(one.MedicineID);
                MedicineRepository.Delete(two.MedicineID);
                CategoryRepository.Delete(empty.CategoryID);
                CategoryRepository.Delete(withTwo.CategoryID);
                MedicineTestData.RemoveSupplier(supplierId);
            }
        }

        [Fact]
        public void Search_matches_name_or_description_and_escapes_wildcards()
        {
            string marker = TestDb.Unique("mark");
            Category byName = InsertCategory();
            Category byDescription = InsertCategory("Contains " + marker + " inside");
            try
            {
                DataTable nameResult = CategoryRepository.Search(byName.CategoryName.Substring(2).ToUpper());
                Assert.Single(nameResult.Rows);
                Assert.Equal(byName.CategoryID, Convert.ToInt32(nameResult.Rows[0]["CategoryID"]));

                DataTable descriptionResult = CategoryRepository.Search("  " + marker + "  ");
                Assert.Single(descriptionResult.Rows);
                Assert.Equal(byDescription.CategoryID, Convert.ToInt32(descriptionResult.Rows[0]["CategoryID"]));

                Assert.Empty(CategoryRepository.Search(TestDb.Unique("nothing")).Rows);
                Assert.Empty(CategoryRepository.Search("%" + marker.Substring(0, 3) + "%zzz").Rows);

                // An empty or missing text returns everything.
                int total = CategoryRepository.GetAll().Rows.Count;
                Assert.Equal(total, CategoryRepository.Search("").Rows.Count);
                Assert.Equal(total, CategoryRepository.Search(null).Rows.Count);
            }
            finally
            {
                CategoryRepository.Delete(byName.CategoryID);
                CategoryRepository.Delete(byDescription.CategoryID);
            }
        }

        [Fact]
        public void GetLookup_lists_every_category_sorted_by_name()
        {
            Category category = InsertCategory();
            try
            {
                DataTable lookup = CategoryRepository.GetLookup();

                Assert.Equal(new[] { "CategoryID", "CategoryName" },
                    lookup.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray());
                DataRow row = FindRow(lookup, "CategoryID", category.CategoryID);
                Assert.NotNull(row);
                Assert.Equal(category.CategoryName, row["CategoryName"]);
                Assert.Equal(CategoryRepository.GetAll().Rows.Count, lookup.Rows.Count);

                List<string> names = lookup.Rows.Cast<DataRow>().Select(r => (string)r["CategoryName"]).ToList();
                Assert.Equal(names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList(), names);
            }
            finally
            {
                CategoryRepository.Delete(category.CategoryID);
            }
        }

        [Fact]
        public void A_sql_injection_attempt_in_the_search_text_is_just_text()
        {
            int before = CategoryRepository.GetAll().Rows.Count;

            DataTable result = CategoryRepository.Search("'; DELETE FROM dbo.Categories; --");

            Assert.Empty(result.Rows);
            Assert.Equal(before, CategoryRepository.GetAll().Rows.Count);
        }
    }
}
