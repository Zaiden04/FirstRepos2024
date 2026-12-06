using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class SupplierRepositoryTests
    {
        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Supplier supplier = CustomerModuleTestData.NewSupplier();
            supplier.SupplierID = SupplierRepository.Insert(supplier);
            try
            {
                Assert.True(supplier.SupplierID > 0);

                Supplier loaded = SupplierRepository.GetById(supplier.SupplierID);
                Assert.NotNull(loaded);
                Assert.Equal(supplier.SupplierName, loaded.SupplierName);
                Assert.Equal(supplier.ContactName, loaded.ContactName);
                Assert.Equal("+961 1 444 555", loaded.Phone);
                Assert.Equal(supplier.Email, loaded.Email);
                Assert.Equal("2 Supplier Road", loaded.Address);
                Assert.True(loaded.IsActive);
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
            }
        }

        [Fact]
        public void Optional_fields_are_stored_as_null()
        {
            Supplier supplier = CustomerModuleTestData.NewSupplier();
            supplier.ContactName = "";
            supplier.Email = null;
            supplier.Address = "   ";
            supplier.SupplierID = SupplierRepository.Insert(supplier);
            try
            {
                Supplier loaded = SupplierRepository.GetById(supplier.SupplierID);
                Assert.Null(loaded.ContactName);
                Assert.Null(loaded.Email);
                Assert.Null(loaded.Address);
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
            }
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(SupplierRepository.GetById(-1));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Supplier supplier = CustomerModuleTestData.InsertSupplier();
            try
            {
                string newName = TestDb.Unique("renamed");
                supplier.SupplierName = newName;
                supplier.ContactName = "New Contact";
                supplier.Phone = "01 222 333";
                supplier.Email = "";
                supplier.Address = "New address";
                supplier.IsActive = false;

                Assert.Equal(1, SupplierRepository.Update(supplier));

                Supplier loaded = SupplierRepository.GetById(supplier.SupplierID);
                Assert.Equal(newName, loaded.SupplierName);
                Assert.Equal("New Contact", loaded.ContactName);
                Assert.Equal("01 222 333", loaded.Phone);
                Assert.Null(loaded.Email);
                Assert.Equal("New address", loaded.Address);
                Assert.False(loaded.IsActive);
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
            }
        }

        [Fact]
        public void Update_returns_zero_for_unknown_id()
        {
            Supplier supplier = CustomerModuleTestData.NewSupplier();
            supplier.SupplierID = -1;
            Assert.Equal(0, SupplierRepository.Update(supplier));
        }

        [Fact]
        public void Delete_removes_the_supplier()
        {
            Supplier supplier = CustomerModuleTestData.InsertSupplier();

            Assert.Equal(1, SupplierRepository.Delete(supplier.SupplierID));
            Assert.Null(SupplierRepository.GetById(supplier.SupplierID));
            Assert.Equal(0, SupplierRepository.Delete(supplier.SupplierID));
        }

        // ------------------------------------------------------------------ unique name

        [Fact]
        public void Insert_with_an_existing_name_is_a_unique_violation()
        {
            Supplier first = CustomerModuleTestData.InsertSupplier();
            try
            {
                Supplier duplicate = CustomerModuleTestData.NewSupplier();
                duplicate.SupplierName = first.SupplierName;

                SqlException ex = Assert.Throws<SqlException>(() => SupplierRepository.Insert(duplicate));
                Assert.True(Db.IsUniqueViolation(ex));
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(first.SupplierID);
            }
        }

        [Fact]
        public void Update_to_an_existing_name_is_a_unique_violation()
        {
            Supplier first = CustomerModuleTestData.InsertSupplier();
            Supplier second = CustomerModuleTestData.InsertSupplier();
            try
            {
                string originalName = second.SupplierName;
                second.SupplierName = first.SupplierName;

                SqlException ex = Assert.Throws<SqlException>(() => SupplierRepository.Update(second));
                Assert.True(Db.IsUniqueViolation(ex));
                Assert.Equal(originalName, SupplierRepository.GetById(second.SupplierID).SupplierName);

                // Saving a supplier under its own name is fine.
                Assert.Equal(1, SupplierRepository.Update(first));
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(first.SupplierID);
                CustomerModuleTestData.RemoveSupplier(second.SupplierID);
            }
        }

        [Fact]
        public void NameExists_ignores_the_supplier_being_edited()
        {
            Supplier supplier = CustomerModuleTestData.InsertSupplier();
            try
            {
                Assert.True(SupplierRepository.NameExists(supplier.SupplierName, 0));
                Assert.True(SupplierRepository.NameExists("  " + supplier.SupplierName.ToUpper() + " ", 0));
                Assert.False(SupplierRepository.NameExists(supplier.SupplierName, supplier.SupplierID));
                Assert.False(SupplierRepository.NameExists(TestDb.Unique("nobody"), 0));
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
            }
        }

        // ------------------------------------------------------------------ foreign key

        [Fact]
        public void Delete_is_blocked_when_the_supplier_has_a_medicine()
        {
            Supplier supplier = CustomerModuleTestData.InsertSupplier();
            int medicineId = CustomerModuleTestData.InsertMedicine(supplier.SupplierID, TestDb.Unique("med"));
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => SupplierRepository.Delete(supplier.SupplierID));
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.Contains("DELETE statement", ex.Message);
                Assert.NotNull(SupplierRepository.GetById(supplier.SupplierID));

                CustomerModuleTestData.RemoveMedicine(medicineId);
                Assert.Equal(1, SupplierRepository.Delete(supplier.SupplierID));
            }
            finally
            {
                CustomerModuleTestData.RemoveMedicine(medicineId);
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
            }
        }

        // ------------------------------------------------------------------ search

        [Fact]
        public void Search_filters_by_suppliers_with_or_without_medicines()
        {
            Supplier withMedicine = CustomerModuleTestData.InsertSupplier(true);
            Supplier empty = CustomerModuleTestData.InsertSupplier(true);
            int medicineId = CustomerModuleTestData.InsertMedicine(withMedicine.SupplierID, TestDb.Unique("med"));
            try
            {
                // With medicines
                Assert.Single(SupplierRepository.Search(withMedicine.SupplierName, false, true).Rows);
                Assert.Empty(SupplierRepository.Search(empty.SupplierName, false, true).Rows);

                // Without medicines
                Assert.Empty(SupplierRepository.Search(withMedicine.SupplierName, false, false).Rows);
                Assert.Single(SupplierRepository.Search(empty.SupplierName, false, false).Rows);

                // null = no filter; the two groups together are all suppliers.
                Assert.Single(SupplierRepository.Search(empty.SupplierName, false, null).Rows);
                Assert.Equal(SupplierRepository.Search("", false).Rows.Count,
                    SupplierRepository.Search("", false, true).Rows.Count + SupplierRepository.Search("", false, false).Rows.Count);
            }
            finally
            {
                CustomerModuleTestData.RemoveMedicine(medicineId);
                CustomerModuleTestData.RemoveSupplier(withMedicine.SupplierID);
                CustomerModuleTestData.RemoveSupplier(empty.SupplierID);
            }
        }

        [Fact]
        public void Search_filters_by_text_and_active()
        {
            Supplier active = CustomerModuleTestData.InsertSupplier(true);
            Supplier inactive = CustomerModuleTestData.InsertSupplier(false);
            int medicineId = CustomerModuleTestData.InsertMedicine(active.SupplierID, TestDb.Unique("med"));
            try
            {
                // Supplier name (part of it, different case)
                DataTable byName = SupplierRepository.Search(active.SupplierName.Substring(2).ToUpper(), false);
                Assert.Single(byName.Rows);
                Assert.Equal(active.SupplierID, (int)byName.Rows[0]["SupplierID"]);
                Assert.Equal(active.SupplierName, byName.Rows[0]["Supplier"]);
                Assert.Equal(1, (int)byName.Rows[0]["Medicines"]);     // counted by the sub-query

                // Contact name and e-mail
                Assert.Single(SupplierRepository.Search("Contact " + active.SupplierName, false).Rows);
                Assert.Single(SupplierRepository.Search(active.Email, false).Rows);

                // Active only
                Assert.Single(SupplierRepository.Search(inactive.SupplierName, false).Rows);
                Assert.Empty(SupplierRepository.Search(inactive.SupplierName, true).Rows);

                // No filter = everything
                Assert.Equal(SupplierRepository.GetAll().Rows.Count, SupplierRepository.Search("", false).Rows.Count);
                Assert.Equal(SupplierRepository.GetAll().Rows.Count, SupplierRepository.Search(null, false).Rows.Count);
            }
            finally
            {
                CustomerModuleTestData.RemoveMedicine(medicineId);
                CustomerModuleTestData.RemoveSupplier(active.SupplierID);
                CustomerModuleTestData.RemoveSupplier(inactive.SupplierID);
            }
        }

        [Theory]
        [InlineData("%")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DROP TABLE Suppliers; --")]
        public void Search_treats_special_characters_as_normal_text(string text)
        {
            Assert.Empty(SupplierRepository.Search(text, false).Rows);
            Assert.True(SupplierRepository.GetAll().Rows.Count >= 5);
        }

        // ------------------------------------------------------------------ lookup

        [Fact]
        public void GetLookup_lists_only_active_suppliers_with_id_and_name()
        {
            Supplier active = CustomerModuleTestData.InsertSupplier(true);
            Supplier inactive = CustomerModuleTestData.InsertSupplier(false);
            try
            {
                DataTable lookup = SupplierRepository.GetLookup();

                Assert.Equal(2, lookup.Columns.Count);
                DataRow row = lookup.Rows.Cast<DataRow>().Single(r => (int)r["SupplierID"] == active.SupplierID);
                Assert.Equal(active.SupplierName, row["SupplierName"]);
                Assert.False(CustomerModuleTestData.HasId(lookup, "SupplierID", inactive.SupplierID));
            }
            finally
            {
                CustomerModuleTestData.RemoveSupplier(active.SupplierID);
                CustomerModuleTestData.RemoveSupplier(inactive.SupplierID);
            }
        }

        // ------------------------------------------------------------------ medicines of a supplier (JOIN)

        [Fact]
        public void GetMedicines_returns_only_the_medicines_of_the_supplier_with_category_name()
        {
            Supplier supplier = CustomerModuleTestData.InsertSupplier();
            Supplier other = CustomerModuleTestData.InsertSupplier();
            string nameA = "A" + TestDb.Unique("med");
            string nameB = "B" + TestDb.Unique("med");
            int medicineB = CustomerModuleTestData.InsertMedicine(supplier.SupplierID, nameB, 7.75m);
            int medicineA = CustomerModuleTestData.InsertMedicine(supplier.SupplierID, nameA, 1.20m);
            int otherMedicine = CustomerModuleTestData.InsertMedicine(other.SupplierID, TestDb.Unique("med"));
            try
            {
                string categoryName = (string)Db.Scalar("SELECT CategoryName FROM dbo.Categories WHERE CategoryID = 1");

                DataTable medicines = SupplierRepository.GetMedicines(supplier.SupplierID);

                Assert.Equal(2, medicines.Rows.Count);
                Assert.Equal(medicineA, (int)medicines.Rows[0]["MedicineID"]);      // ordered by name
                Assert.Equal(nameA, medicines.Rows[0]["Medicine"]);
                Assert.Equal("10 mg", medicines.Rows[0]["Strength"]);
                Assert.Equal("Tablet", medicines.Rows[0]["Dosage Form"]);
                Assert.Equal(categoryName, medicines.Rows[0]["Category"]);
                Assert.Equal(50, (int)medicines.Rows[0]["In Stock"]);
                Assert.Equal(1.20m, (decimal)medicines.Rows[0]["Unit Price"]);
                Assert.True((bool)medicines.Rows[0]["Active"]);
                Assert.Equal(medicineB, (int)medicines.Rows[1]["MedicineID"]);

                Assert.Single(SupplierRepository.GetMedicines(other.SupplierID).Rows);
                Assert.Empty(SupplierRepository.GetMedicines(-1).Rows);
            }
            finally
            {
                CustomerModuleTestData.RemoveMedicine(medicineA);
                CustomerModuleTestData.RemoveMedicine(medicineB);
                CustomerModuleTestData.RemoveMedicine(otherMedicine);
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
                CustomerModuleTestData.RemoveSupplier(other.SupplierID);
            }
        }
    }
}
