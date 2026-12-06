using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>
    /// Helpers shared by the customer, supplier and prescription tests.
    /// Rows that belong to other modules (medicines, sales) are inserted with plain SQL.
    /// </summary>
    internal static class CustomerModuleTestData
    {
        public static Customer NewCustomer(bool isActive = true)
        {
            string unique = TestDb.Unique("cust");
            return new Customer
            {
                FirstName = "Test",
                LastName = unique,
                Phone = "+961 3 555 " + Random.Shared.Next(100, 999),
                Email = unique + "@test.example",
                Address = "1 Test Street",
                DateOfBirth = new DateTime(1990, 5, 17),
                IsActive = isActive
            };
        }

        public static Customer InsertCustomer(bool isActive = true)
        {
            Customer customer = NewCustomer(isActive);
            customer.CustomerID = CustomerRepository.Insert(customer);
            return customer;
        }

        public static Supplier NewSupplier(bool isActive = true)
        {
            string unique = TestDb.Unique("supp");
            return new Supplier
            {
                SupplierName = unique,
                ContactName = "Contact " + unique,
                Phone = "+961 1 444 555",
                Email = unique + "@test.example",
                Address = "2 Supplier Road",
                IsActive = isActive
            };
        }

        public static Supplier InsertSupplier(bool isActive = true)
        {
            Supplier supplier = NewSupplier(isActive);
            supplier.SupplierID = SupplierRepository.Insert(supplier);
            return supplier;
        }

        public static Prescription InsertPrescription(int customerId, string doctorName = null, DateTime? date = null)
        {
            Prescription prescription = new Prescription
            {
                CustomerID = customerId,
                DoctorName = doctorName ?? "Dr. " + TestDb.Unique("doc"),
                PrescriptionDate = date ?? new DateTime(2024, 3, 10),
                Notes = "Test notes"
            };
            prescription.PrescriptionID = PrescriptionRepository.Insert(prescription);
            return prescription;
        }

        /// <summary>Inserts a medicine in category 1 for the given supplier and returns its id.</summary>
        public static int InsertMedicine(int supplierId, string name, decimal unitPrice = 2.50m)
        {
            return Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Medicines (MedicineName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice, QuantityInStock, ExpiryDate)
                VALUES (@Name, 1, @SupplierID, N'Tablet', N'10 mg', @UnitPrice, 50, '2099-12-31');
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@Name", name), Db.P("@SupplierID", supplierId), Db.P("@UnitPrice", unitPrice)));
        }

        /// <summary>Inserts a sale header and returns its id.</summary>
        public static int InsertSale(int? customerId, int employeeId, int? prescriptionId, DateTime saleDate)
        {
            return Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Sales (SaleDate, CustomerID, EmployeeID, PrescriptionID, PaymentMethod, TotalAmount)
                VALUES (@SaleDate, @CustomerID, @EmployeeID, @PrescriptionID, N'Cash', 0);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@SaleDate", saleDate), Db.P("@CustomerID", customerId),
                Db.P("@EmployeeID", employeeId), Db.P("@PrescriptionID", prescriptionId)));
        }

        public static void InsertSaleItem(int saleId, int medicineId, int quantity, decimal unitPrice)
        {
            Db.Execute(@"
                INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
                VALUES (@SaleID, @MedicineID, @Quantity, @UnitPrice)",
                Db.P("@SaleID", saleId), Db.P("@MedicineID", medicineId),
                Db.P("@Quantity", quantity), Db.P("@UnitPrice", unitPrice));
        }

        // Clean-up helpers: plain deletes that ignore a missing row. The sale items go with the sale (cascade).
        public static void RemoveSale(int id) { Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @Id", Db.P("@Id", id)); }
        public static void RemoveMedicine(int id) { Db.Execute("DELETE FROM dbo.Medicines WHERE MedicineID = @Id", Db.P("@Id", id)); }
        public static void RemovePrescription(int id) { Db.Execute("DELETE FROM dbo.Prescriptions WHERE PrescriptionID = @Id", Db.P("@Id", id)); }
        public static void RemoveCustomer(int id) { Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID = @Id", Db.P("@Id", id)); }
        public static void RemoveSupplier(int id) { Db.Execute("DELETE FROM dbo.Suppliers WHERE SupplierID = @Id", Db.P("@Id", id)); }

        public static bool HasId(DataTable table, string column, int id)
        {
            return table.Rows.Cast<DataRow>().Any(r => (int)r[column] == id);
        }
    }

    [Collection("Database")]
    public class CustomerRepositoryTests
    {
        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Customer customer = CustomerModuleTestData.NewCustomer();
            customer.CustomerID = CustomerRepository.Insert(customer);
            try
            {
                Assert.True(customer.CustomerID > 0);

                Customer loaded = CustomerRepository.GetById(customer.CustomerID);
                Assert.NotNull(loaded);
                Assert.Equal("Test", loaded.FirstName);
                Assert.Equal(customer.LastName, loaded.LastName);
                Assert.Equal(customer.Phone, loaded.Phone);
                Assert.Equal(customer.Email, loaded.Email);
                Assert.Equal("1 Test Street", loaded.Address);
                Assert.Equal(new DateTime(1990, 5, 17), loaded.DateOfBirth);
                Assert.True(loaded.IsActive);
                Assert.Equal("Test " + customer.LastName, loaded.FullName);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Optional_fields_are_stored_as_null()
        {
            Customer customer = CustomerModuleTestData.NewCustomer();
            customer.Email = "  ";
            customer.Address = "";
            customer.DateOfBirth = null;
            customer.CustomerID = CustomerRepository.Insert(customer);
            try
            {
                Customer loaded = CustomerRepository.GetById(customer.CustomerID);
                Assert.Null(loaded.Email);
                Assert.Null(loaded.Address);
                Assert.Null(loaded.DateOfBirth);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Date_of_birth_keeps_only_the_date_part()
        {
            Customer customer = CustomerModuleTestData.NewCustomer();
            customer.DateOfBirth = new DateTime(1985, 12, 31, 23, 59, 0);
            customer.CustomerID = CustomerRepository.Insert(customer);
            try
            {
                Assert.Equal(new DateTime(1985, 12, 31), CustomerRepository.GetById(customer.CustomerID).DateOfBirth);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(CustomerRepository.GetById(-1));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            try
            {
                string newLastName = TestDb.Unique("changed");
                customer.FirstName = "Updated";
                customer.LastName = newLastName;
                customer.Phone = "01 999 888";
                customer.Email = newLastName + "@test.example";
                customer.Address = "";
                customer.DateOfBirth = new DateTime(2001, 2, 3);
                customer.IsActive = false;

                Assert.Equal(1, CustomerRepository.Update(customer));

                Customer loaded = CustomerRepository.GetById(customer.CustomerID);
                Assert.Equal("Updated", loaded.FirstName);
                Assert.Equal(newLastName, loaded.LastName);
                Assert.Equal("01 999 888", loaded.Phone);
                Assert.Equal(newLastName + "@test.example", loaded.Email);
                Assert.Null(loaded.Address);
                Assert.Equal(new DateTime(2001, 2, 3), loaded.DateOfBirth);
                Assert.False(loaded.IsActive);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Update_returns_zero_for_unknown_id()
        {
            Customer customer = CustomerModuleTestData.NewCustomer();
            customer.CustomerID = -1;
            Assert.Equal(0, CustomerRepository.Update(customer));
        }

        [Fact]
        public void Delete_removes_the_customer()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();

            Assert.Equal(1, CustomerRepository.Delete(customer.CustomerID));
            Assert.Null(CustomerRepository.GetById(customer.CustomerID));
            Assert.Equal(0, CustomerRepository.Delete(customer.CustomerID));    // second time: nothing left to delete
        }

        // ------------------------------------------------------------------ foreign keys

        [Fact]
        public void Delete_is_blocked_when_the_customer_has_a_sale()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Employee employee = TestDb.InsertEmployee();
            int saleId = CustomerModuleTestData.InsertSale(customer.CustomerID, employee.EmployeeID, null, DateTime.Now);
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => CustomerRepository.Delete(customer.CustomerID));
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.Contains("DELETE statement", ex.Message);    // UiHelper uses this text to pick the message
                Assert.NotNull(CustomerRepository.GetById(customer.CustomerID));
            }
            finally
            {
                CustomerModuleTestData.RemoveSale(saleId);
                TestDb.RemoveEmployee(employee.EmployeeID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Delete_is_blocked_when_the_customer_has_a_prescription()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(customer.CustomerID);
            try
            {
                SqlException ex = Assert.Throws<SqlException>(() => CustomerRepository.Delete(customer.CustomerID));
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.NotNull(CustomerRepository.GetById(customer.CustomerID));

                // Once the prescription is gone the customer can be deleted.
                PrescriptionRepository.Delete(prescription.PrescriptionID);
                Assert.Equal(1, CustomerRepository.Delete(customer.CustomerID));
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        // ------------------------------------------------------------------ search

        [Fact]
        public void GetAll_has_the_grid_columns_and_contains_new_rows()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            try
            {
                DataTable all = CustomerRepository.GetAll();

                foreach (string column in new[] { "CustomerID", "First Name", "Last Name", "Phone", "Email", "Address", "Date of Birth", "Active" })
                {
                    Assert.True(all.Columns.Contains(column), "missing column " + column);
                }
                Assert.True(CustomerModuleTestData.HasId(all, "CustomerID", customer.CustomerID));
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Search_filters_by_customers_with_or_without_purchases()
        {
            Customer buyer = CustomerModuleTestData.InsertCustomer();
            Customer visitor = CustomerModuleTestData.InsertCustomer();
            Employee employee = TestDb.InsertEmployee();
            int saleId = CustomerModuleTestData.InsertSale(buyer.CustomerID, employee.EmployeeID, null, DateTime.Now);
            try
            {
                // With purchases
                Assert.Single(CustomerRepository.Search(buyer.LastName, false, true).Rows);
                Assert.Empty(CustomerRepository.Search(visitor.LastName, false, true).Rows);

                // Without purchases
                Assert.Empty(CustomerRepository.Search(buyer.LastName, false, false).Rows);
                Assert.Single(CustomerRepository.Search(visitor.LastName, false, false).Rows);

                // null = no filter; the two groups together are everybody.
                Assert.Single(CustomerRepository.Search(buyer.LastName, false, null).Rows);
                Assert.Single(CustomerRepository.Search(visitor.LastName, false, null).Rows);
                Assert.Equal(CustomerRepository.Search("", false).Rows.Count,
                    CustomerRepository.Search("", false, true).Rows.Count + CustomerRepository.Search("", false, false).Rows.Count);
            }
            finally
            {
                CustomerModuleTestData.RemoveSale(saleId);
                TestDb.RemoveEmployee(employee.EmployeeID);
                CustomerModuleTestData.RemoveCustomer(buyer.CustomerID);
                CustomerModuleTestData.RemoveCustomer(visitor.CustomerID);
            }
        }

        [Fact]
        public void Search_filters_by_name_phone_email_and_active()
        {
            Customer active = CustomerModuleTestData.NewCustomer(true);
            active.Phone = "+961 70 " + Random.Shared.Next(100000, 999999);
            active.CustomerID = CustomerRepository.Insert(active);
            Customer inactive = CustomerModuleTestData.InsertCustomer(false);
            try
            {
                // Last name (part of it, different case)
                DataTable byName = CustomerRepository.Search(active.LastName.Substring(2).ToUpper(), false);
                Assert.Single(byName.Rows);
                Assert.Equal(active.CustomerID, (int)byName.Rows[0]["CustomerID"]);

                // "First Last" typed as a full name
                Assert.Single(CustomerRepository.Search("Test " + active.LastName, false).Rows);

                // Phone
                Assert.True(CustomerModuleTestData.HasId(CustomerRepository.Search(active.Phone, false), "CustomerID", active.CustomerID));

                // E-mail
                Assert.Single(CustomerRepository.Search(active.Email, false).Rows);

                // Surrounding spaces are ignored
                Assert.Single(CustomerRepository.Search("  " + active.LastName + "  ", false).Rows);

                // Active only hides the inactive customer
                Assert.Single(CustomerRepository.Search(inactive.LastName, false).Rows);
                Assert.Empty(CustomerRepository.Search(inactive.LastName, true).Rows);

                // No filter = everything; null text is treated as empty
                Assert.Equal(CustomerRepository.GetAll().Rows.Count, CustomerRepository.Search("", false).Rows.Count);
                Assert.Equal(CustomerRepository.GetAll().Rows.Count, CustomerRepository.Search(null, false).Rows.Count);

                DataTable activeOnly = CustomerRepository.Search("", true);
                Assert.True(CustomerModuleTestData.HasId(activeOnly, "CustomerID", active.CustomerID));
                Assert.False(CustomerModuleTestData.HasId(activeOnly, "CustomerID", inactive.CustomerID));
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(active.CustomerID);
                CustomerModuleTestData.RemoveCustomer(inactive.CustomerID);
            }
        }

        [Theory]
        [InlineData("%")]
        [InlineData("_")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DROP TABLE Customers; --")]
        public void Search_treats_special_characters_as_normal_text(string text)
        {
            Assert.Empty(CustomerRepository.Search(text, false).Rows);
            Assert.True(CustomerRepository.GetAll().Rows.Count >= 10);      // the table is still there
        }

        // ------------------------------------------------------------------ lookup

        [Fact]
        public void GetLookup_lists_only_active_customers_with_name_and_phone()
        {
            Customer active = CustomerModuleTestData.InsertCustomer(true);
            Customer inactive = CustomerModuleTestData.InsertCustomer(false);
            try
            {
                DataTable lookup = CustomerRepository.GetLookup();

                DataRow row = lookup.Rows.Cast<DataRow>().Single(r => (int)r["CustomerID"] == active.CustomerID);
                Assert.Equal(active.FullName, row["FullName"]);
                Assert.Equal(active.Phone, row["Phone"]);
                Assert.Equal(active.FullName + " (" + active.Phone + ")", row["DisplayText"]);
                Assert.False(CustomerModuleTestData.HasId(lookup, "CustomerID", inactive.CustomerID));

                // The overload adds one chosen customer even when inactive.
                DataTable withInactive = CustomerRepository.GetLookup(inactive.CustomerID);
                Assert.True(CustomerModuleTestData.HasId(withInactive, "CustomerID", inactive.CustomerID));
                Assert.True(CustomerModuleTestData.HasId(withInactive, "CustomerID", active.CustomerID));
                Assert.Equal(lookup.Rows.Count + 1, withInactive.Rows.Count);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(active.CustomerID);
                CustomerModuleTestData.RemoveCustomer(inactive.CustomerID);
            }
        }

        // ------------------------------------------------------------------ purchase history (JOIN)

        [Fact]
        public void GetPurchaseHistory_returns_the_items_of_the_customers_sales()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Customer other = CustomerModuleTestData.InsertCustomer();
            Employee employee = TestDb.InsertEmployee();
            Supplier supplier = CustomerModuleTestData.InsertSupplier();
            string nameA = TestDb.Unique("medA");
            string nameB = TestDb.Unique("medB");
            int medicineA = CustomerModuleTestData.InsertMedicine(supplier.SupplierID, nameA);
            int medicineB = CustomerModuleTestData.InsertMedicine(supplier.SupplierID, nameB);

            int oldSale = CustomerModuleTestData.InsertSale(customer.CustomerID, employee.EmployeeID, null, new DateTime(2024, 1, 5, 10, 0, 0));
            int newSale = CustomerModuleTestData.InsertSale(customer.CustomerID, employee.EmployeeID, null, new DateTime(2024, 6, 20, 15, 30, 0));
            int otherSale = CustomerModuleTestData.InsertSale(other.CustomerID, employee.EmployeeID, null, new DateTime(2024, 6, 21, 9, 0, 0));
            int walkInSale = CustomerModuleTestData.InsertSale(null, employee.EmployeeID, null, new DateTime(2024, 6, 22, 9, 0, 0));
            try
            {
                CustomerModuleTestData.InsertSaleItem(oldSale, medicineA, 2, 3.25m);
                CustomerModuleTestData.InsertSaleItem(newSale, medicineA, 1, 3.50m);
                CustomerModuleTestData.InsertSaleItem(newSale, medicineB, 4, 10.00m);
                CustomerModuleTestData.InsertSaleItem(otherSale, medicineB, 9, 10.00m);
                CustomerModuleTestData.InsertSaleItem(walkInSale, medicineB, 7, 10.00m);

                DataTable history = CustomerRepository.GetPurchaseHistory(customer.CustomerID);

                foreach (string column in new[] { "SaleID", "Sale Date", "Medicine", "Quantity", "Unit Price", "Line Total" })
                {
                    Assert.True(history.Columns.Contains(column), "missing column " + column);
                }

                // Three lines, newest sale first, medicines of one sale by name.
                Assert.Equal(3, history.Rows.Count);

                Assert.Equal(newSale, (int)history.Rows[0]["SaleID"]);
                Assert.Equal(nameA + " 10 mg", history.Rows[0]["Medicine"]);
                Assert.Equal(1, (int)history.Rows[0]["Quantity"]);
                Assert.Equal(3.50m, (decimal)history.Rows[0]["Line Total"]);

                Assert.Equal(newSale, (int)history.Rows[1]["SaleID"]);
                Assert.Equal(nameB + " 10 mg", history.Rows[1]["Medicine"]);
                Assert.Equal(new DateTime(2024, 6, 20, 15, 30, 0), (DateTime)history.Rows[1]["Sale Date"]);
                Assert.Equal(4, (int)history.Rows[1]["Quantity"]);
                Assert.Equal(10.00m, (decimal)history.Rows[1]["Unit Price"]);
                Assert.Equal(40.00m, (decimal)history.Rows[1]["Line Total"]);

                Assert.Equal(oldSale, (int)history.Rows[2]["SaleID"]);
                Assert.Equal(2, (int)history.Rows[2]["Quantity"]);
                Assert.Equal(6.50m, (decimal)history.Rows[2]["Line Total"]);

                // The other customer only sees his own sale.
                DataTable otherHistory = CustomerRepository.GetPurchaseHistory(other.CustomerID);
                Assert.Single(otherHistory.Rows);
                Assert.Equal(90.00m, (decimal)otherHistory.Rows[0]["Line Total"]);
            }
            finally
            {
                CustomerModuleTestData.RemoveSale(oldSale);
                CustomerModuleTestData.RemoveSale(newSale);
                CustomerModuleTestData.RemoveSale(otherSale);
                CustomerModuleTestData.RemoveSale(walkInSale);
                CustomerModuleTestData.RemoveMedicine(medicineA);
                CustomerModuleTestData.RemoveMedicine(medicineB);
                CustomerModuleTestData.RemoveSupplier(supplier.SupplierID);
                TestDb.RemoveEmployee(employee.EmployeeID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
                CustomerModuleTestData.RemoveCustomer(other.CustomerID);
            }
        }

        [Fact]
        public void GetPurchaseHistory_is_empty_for_a_customer_without_sales()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            try
            {
                Assert.Empty(CustomerRepository.GetPurchaseHistory(customer.CustomerID).Rows);
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void GetPurchaseHistory_works_on_the_seed_data()
        {
            // Every history line of seeded customer 1 belongs to a sale of customer 1.
            DataTable history = CustomerRepository.GetPurchaseHistory(1);
            int expected = Convert.ToInt32(Db.Scalar(@"
                SELECT COUNT(*) FROM dbo.SaleItems si INNER JOIN dbo.Sales s ON s.SaleID = si.SaleID
                WHERE s.CustomerID = 1"));
            Assert.Equal(expected, history.Rows.Count);
        }
    }
}
