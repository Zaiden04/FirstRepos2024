using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>
    /// Tests for SaleRepository. Every test creates its own medicines, customers,
    /// prescriptions and employee (unique names) and removes them again in Dispose,
    /// so the seed data is never changed.
    /// </summary>
    [Collection("Database")]
    public class SaleRepositoryTests : IDisposable
    {
        // Ids of everything created by the current test (xunit makes a new
        // instance of this class for each test, and calls Dispose afterwards).
        private readonly List<int> saleIds = new List<int>();
        private readonly List<int> medicineIds = new List<int>();
        private readonly List<int> prescriptionIds = new List<int>();
        private readonly List<int> customerIds = new List<int>();
        private readonly List<int> employeeIds = new List<int>();

        private readonly int employeeId;

        public SaleRepositoryTests()
        {
            employeeId = NewEmployee(true);
        }

        public void Dispose()
        {
            // Children first, because of the foreign keys.
            foreach (int id in saleIds) Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @Id", Db.P("@Id", id));
            foreach (int id in medicineIds) Db.Execute("DELETE FROM dbo.Medicines WHERE MedicineID = @Id", Db.P("@Id", id));
            foreach (int id in prescriptionIds) Db.Execute("DELETE FROM dbo.Prescriptions WHERE PrescriptionID = @Id", Db.P("@Id", id));
            foreach (int id in customerIds) Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID = @Id", Db.P("@Id", id));
            foreach (int id in employeeIds) TestDb.RemoveEmployee(id);
        }

        // ------------------------------------------------------------------ helpers

        private int NewEmployee(bool isActive)
        {
            int id = TestDb.InsertEmployee("Pharmacist", isActive).EmployeeID;
            employeeIds.Add(id);
            return id;
        }

        // Inserts a medicine with a unique name (category 1 and supplier 1 of the seed data are only referenced).
        private int NewMedicine(decimal price, int stock, bool requiresPrescription = false,
            bool isActive = true, bool expired = false, string name = null)
        {
            DateTime expiry = expired ? DateTime.Today.AddDays(-1) : DateTime.Today.AddYears(1);
            int id = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Medicines (MedicineName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice,
                                           QuantityInStock, ReorderLevel, ExpiryDate, RequiresPrescription, IsActive)
                VALUES (@Name, 1, 1, N'Tablet', N'10 mg', @Price, @Stock, 5, @Expiry, @Rx, @Active);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@Name", name ?? TestDb.Unique("med")), Db.P("@Price", price), Db.P("@Stock", stock),
                Db.P("@Expiry", expiry), Db.P("@Rx", requiresPrescription), Db.P("@Active", isActive)));
            medicineIds.Add(id);
            return id;
        }

        private int NewCustomer(bool isActive = true, string lastName = null)
        {
            int id = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Customers (FirstName, LastName, Phone, IsActive)
                VALUES (N'Sale', @LastName, N'+961 3 555 000', @Active);
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@LastName", lastName ?? TestDb.Unique("cust")), Db.P("@Active", isActive)));
            customerIds.Add(id);
            return id;
        }

        private int NewPrescription(int customerId)
        {
            int id = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO dbo.Prescriptions (CustomerID, DoctorName, PrescriptionDate)
                VALUES (@CustomerID, N'Dr. Sale Test', CAST(GETDATE() AS DATE));
                SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@CustomerID", customerId)));
            prescriptionIds.Add(id);
            return id;
        }

        private static SaleItem Item(int medicineId, int quantity, decimal unitPrice = 0)
        {
            return new SaleItem { MedicineID = medicineId, Quantity = quantity, UnitPrice = unitPrice };
        }

        private Sale NewSale(int? customerId = null, int? prescriptionId = null, string payment = Sale.PaymentCash)
        {
            return new Sale
            {
                CustomerID = customerId,
                EmployeeID = employeeId,
                PrescriptionID = prescriptionId,
                PaymentMethod = payment
            };
        }

        // Creates a sale and remembers it for the clean-up.
        private int CreateSale(Sale sale, params SaleItem[] items)
        {
            int id = SaleRepository.Create(sale, new List<SaleItem>(items));
            saleIds.Add(id);
            return id;
        }

        private static int Stock(int medicineId)
        {
            return Convert.ToInt32(Db.Scalar("SELECT QuantityInStock FROM dbo.Medicines WHERE MedicineID = @Id",
                Db.P("@Id", medicineId)));
        }

        private int SalesOfEmployee()
        {
            return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Sales WHERE EmployeeID = @Id",
                Db.P("@Id", employeeId)));
        }

        private static int ItemsOfMedicine(int medicineId)
        {
            return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.SaleItems WHERE MedicineID = @Id",
                Db.P("@Id", medicineId)));
        }

        private static bool ContainsSale(DataTable table, int saleId)
        {
            return table.Select("SaleID = " + saleId).Length == 1;
        }

        // ------------------------------------------------------------------ Create: happy path

        [Fact]
        public void Create_saves_header_and_items_and_lowers_stock()
        {
            int medicineA = NewMedicine(2.50m, 20);
            int medicineB = NewMedicine(10.00m, 5);
            int customerId = NewCustomer();

            Sale sale = NewSale(customerId, null, Sale.PaymentCard);
            int saleId = CreateSale(sale, Item(medicineA, 3), Item(medicineB, 5));

            Assert.True(saleId > 0);
            Assert.Equal(saleId, sale.SaleID);
            Assert.Equal(17, Stock(medicineA));     // 20 - 3
            Assert.Equal(0, Stock(medicineB));      // 5 - 5: selling the whole stock is allowed

            Sale loaded = SaleRepository.GetById(saleId);
            Assert.NotNull(loaded);
            Assert.Equal(customerId, loaded.CustomerID);
            Assert.Equal(employeeId, loaded.EmployeeID);
            Assert.Null(loaded.PrescriptionID);
            Assert.Equal(Sale.PaymentCard, loaded.PaymentMethod);
            Assert.Equal(57.50m, loaded.TotalAmount);           // 3 x 2.50 + 5 x 10.00
            Assert.Equal(2, loaded.Items.Count);
            Assert.Equal(loaded.TotalAmount, loaded.CalculateTotal());
            Assert.True((DateTime.Now - loaded.SaleDate).Duration() < TimeSpan.FromHours(24));
        }

        [Fact]
        public void Create_uses_the_database_price_not_the_price_passed_in()
        {
            int medicineId = NewMedicine(4.25m, 10);

            SaleItem item = Item(medicineId, 2, 0.01m);          // a wrong (far too low) price from the "UI"
            Sale sale = NewSale();
            int saleId = CreateSale(sale, item);

            Sale loaded = SaleRepository.GetById(saleId);
            Assert.Equal(8.50m, loaded.TotalAmount);
            Assert.Equal(4.25m, loaded.Items[0].UnitPrice);
            Assert.Equal(8.50m, sale.TotalAmount);               // the objects passed in are corrected too
            Assert.Equal(4.25m, item.UnitPrice);
        }

        [Fact]
        public void Create_walk_in_sale_has_no_customer()
        {
            int medicineId = NewMedicine(1.00m, 10);
            int saleId = CreateSale(NewSale(), Item(medicineId, 1));

            Sale loaded = SaleRepository.GetById(saleId);
            Assert.Null(loaded.CustomerID);
            Assert.Equal("Walk-in customer", loaded.CustomerName);
        }

        // ------------------------------------------------------------------ Create: rejected, nothing changed

        [Fact]
        public void Create_with_insufficient_stock_throws_and_rolls_back_everything()
        {
            int enough = NewMedicine(3.00m, 10);
            int tooLittle = NewMedicine(5.00m, 2);
            int salesBefore = SalesOfEmployee();

            // The first item is fine; the second one fails. Nothing of the sale may remain.
            BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(enough, 4), Item(tooLittle, 3) }));

            Assert.Contains("Not enough stock", ex.Message);
            Assert.Equal(salesBefore, SalesOfEmployee());       // no sale row
            Assert.Equal(0, ItemsOfMedicine(enough));           // no item rows
            Assert.Equal(0, ItemsOfMedicine(tooLittle));
            Assert.Equal(10, Stock(enough));                    // stock untouched
            Assert.Equal(2, Stock(tooLittle));
        }

        [Fact]
        public void Create_rolls_back_when_a_later_statement_fails_in_the_database()
        {
            // The second item points to a medicine that does not exist: the first
            // medicine was already locked and checked, and must stay unchanged.
            int medicineId = NewMedicine(3.00m, 10);
            int salesBefore = SalesOfEmployee();

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(medicineId, 1), Item(int.MaxValue, 1) }));

            Assert.Equal(salesBefore, SalesOfEmployee());
            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_rejects_expired_medicine()
        {
            int medicineId = NewMedicine(3.00m, 10, expired: true);

            BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Contains("expired", ex.Message);
            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_rejects_inactive_medicine()
        {
            int medicineId = NewMedicine(3.00m, 10, isActive: false);

            BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Contains("not active", ex.Message);
            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_rejects_the_same_medicine_twice()
        {
            int medicineId = NewMedicine(3.00m, 10);

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(medicineId, 1), Item(medicineId, 2) }));

            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_rejects_an_empty_cart()
        {
            int salesBefore = SalesOfEmployee();

            Assert.Throws<BusinessRuleException>(() => SaleRepository.Create(NewSale(), new List<SaleItem>()));
            Assert.Throws<BusinessRuleException>(() => SaleRepository.Create(NewSale(), null));

            Assert.Equal(salesBefore, SalesOfEmployee());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-2)]
        public void Create_rejects_a_quantity_that_is_not_positive(int quantity)
        {
            int medicineId = NewMedicine(3.00m, 10);

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(), new List<SaleItem> { Item(medicineId, quantity) }));

            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_rejects_an_unknown_payment_method()
        {
            int medicineId = NewMedicine(3.00m, 10);

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(null, null, "Cheque"), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_insurance_payment_needs_a_customer()
        {
            int medicineId = NewMedicine(3.00m, 10);

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(null, null, Sale.PaymentInsurance), new List<SaleItem> { Item(medicineId, 1) }));
            Assert.Equal(10, Stock(medicineId));

            int saleId = CreateSale(NewSale(NewCustomer(), null, Sale.PaymentInsurance), Item(medicineId, 1));
            Assert.Equal(Sale.PaymentInsurance, SaleRepository.GetById(saleId).PaymentMethod);
        }

        [Fact]
        public void Create_rejects_inactive_employee_and_inactive_customer()
        {
            int medicineId = NewMedicine(3.00m, 10);

            Sale byInactiveEmployee = NewSale();
            byInactiveEmployee.EmployeeID = NewEmployee(false);
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(byInactiveEmployee, new List<SaleItem> { Item(medicineId, 1) }));

            Sale forInactiveCustomer = NewSale(NewCustomer(false));
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(forInactiveCustomer, new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Equal(10, Stock(medicineId));
        }

        // ------------------------------------------------------------------ Create: prescription rule

        [Fact]
        public void Create_prescription_medicine_without_prescription_is_rejected()
        {
            int medicineId = NewMedicine(9.00m, 10, requiresPrescription: true);
            int customerId = NewCustomer();

            BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(customerId), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Contains("prescription", ex.Message);
            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_prescription_of_another_customer_is_rejected()
        {
            int medicineId = NewMedicine(9.00m, 10, requiresPrescription: true);
            int buyer = NewCustomer();
            int otherCustomer = NewCustomer();
            int otherPrescription = NewPrescription(otherCustomer);

            BusinessRuleException ex = Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(buyer, otherPrescription), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Contains("another customer", ex.Message);
            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_prescription_for_walk_in_customer_is_rejected()
        {
            int medicineId = NewMedicine(9.00m, 10, requiresPrescription: true);
            int prescriptionId = NewPrescription(NewCustomer());

            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.Create(NewSale(null, prescriptionId), new List<SaleItem> { Item(medicineId, 1) }));

            Assert.Equal(10, Stock(medicineId));
        }

        [Fact]
        public void Create_prescription_medicine_with_the_right_prescription_is_accepted()
        {
            int medicineId = NewMedicine(9.00m, 10, requiresPrescription: true);
            int customerId = NewCustomer();
            int prescriptionId = NewPrescription(customerId);

            int saleId = CreateSale(NewSale(customerId, prescriptionId), Item(medicineId, 2));

            Sale loaded = SaleRepository.GetById(saleId);
            Assert.Equal(prescriptionId, loaded.PrescriptionID);
            Assert.Equal(18.00m, loaded.TotalAmount);
            Assert.Equal(8, Stock(medicineId));
        }

        // ------------------------------------------------------------------ Delete

        [Fact]
        public void Delete_restores_stock_and_removes_the_sale_and_its_items()
        {
            int medicineA = NewMedicine(2.00m, 20);
            int medicineB = NewMedicine(3.00m, 8);
            int saleId = CreateSale(NewSale(), Item(medicineA, 6), Item(medicineB, 8));
            Assert.Equal(14, Stock(medicineA));
            Assert.Equal(0, Stock(medicineB));

            SaleRepository.Delete(saleId);

            Assert.Equal(20, Stock(medicineA));
            Assert.Equal(8, Stock(medicineB));
            Assert.Null(SaleRepository.GetById(saleId));
            Assert.Equal(0, SaleRepository.GetItems(saleId).Rows.Count);
            Assert.Equal(0, ItemsOfMedicine(medicineA));
        }

        [Fact]
        public void Delete_of_a_missing_sale_throws_and_changes_nothing()
        {
            int medicineId = NewMedicine(2.00m, 20);
            int saleId = CreateSale(NewSale(), Item(medicineId, 5));
            SaleRepository.Delete(saleId);

            // Deleting the same sale again must not give the stock back a second time.
            Assert.Throws<BusinessRuleException>(() => SaleRepository.Delete(saleId));
            Assert.Equal(20, Stock(medicineId));
        }

        // ------------------------------------------------------------------ UpdateHeader

        [Fact]
        public void UpdateHeader_changes_customer_prescription_and_payment_only()
        {
            int medicineId = NewMedicine(2.00m, 20);
            int saleId = CreateSale(NewSale(), Item(medicineId, 4));
            int customerId = NewCustomer();
            int prescriptionId = NewPrescription(customerId);

            SaleRepository.UpdateHeader(saleId, customerId, prescriptionId, Sale.PaymentInsurance);

            Sale loaded = SaleRepository.GetById(saleId);
            Assert.Equal(customerId, loaded.CustomerID);
            Assert.Equal(prescriptionId, loaded.PrescriptionID);
            Assert.Equal(Sale.PaymentInsurance, loaded.PaymentMethod);
            Assert.Equal(8.00m, loaded.TotalAmount);        // items, total and stock are not touched
            Assert.Single(loaded.Items);
            Assert.Equal(16, Stock(medicineId));

            // And back to a walk-in cash sale.
            SaleRepository.UpdateHeader(saleId, null, null, Sale.PaymentCash);
            loaded = SaleRepository.GetById(saleId);
            Assert.Null(loaded.CustomerID);
            Assert.Null(loaded.PrescriptionID);
            Assert.Equal(Sale.PaymentCash, loaded.PaymentMethod);
        }

        [Fact]
        public void UpdateHeader_keeps_the_prescription_rule()
        {
            int medicineId = NewMedicine(9.00m, 10, requiresPrescription: true);
            int customerId = NewCustomer();
            int prescriptionId = NewPrescription(customerId);
            int otherCustomer = NewCustomer();
            int otherPrescription = NewPrescription(otherCustomer);
            int saleId = CreateSale(NewSale(customerId, prescriptionId), Item(medicineId, 1));

            // Removing the prescription from a sale with a prescription-only medicine.
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.UpdateHeader(saleId, customerId, null, Sale.PaymentCash));
            // A prescription of somebody else.
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.UpdateHeader(saleId, customerId, otherPrescription, Sale.PaymentCash));
            // Changing the customer but keeping the old prescription.
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.UpdateHeader(saleId, otherCustomer, prescriptionId, Sale.PaymentCash));
            // A prescription without a customer.
            Assert.Throws<BusinessRuleException>(() =>
                SaleRepository.UpdateHeader(saleId, null, prescriptionId, Sale.PaymentCash));

            // Nothing was changed by the rejected updates.
            Sale loaded = SaleRepository.GetById(saleId);
            Assert.Equal(customerId, loaded.CustomerID);
            Assert.Equal(prescriptionId, loaded.PrescriptionID);

            // Moving the sale to the other customer WITH that customer's prescription is fine.
            SaleRepository.UpdateHeader(saleId, otherCustomer, otherPrescription, Sale.PaymentCard);
            loaded = SaleRepository.GetById(saleId);
            Assert.Equal(otherCustomer, loaded.CustomerID);
            Assert.Equal(otherPrescription, loaded.PrescriptionID);
        }

        [Fact]
        public void UpdateHeader_rejects_bad_payment_insurance_without_customer_and_missing_sale()
        {
            int medicineId = NewMedicine(2.00m, 20);
            int saleId = CreateSale(NewSale(), Item(medicineId, 1));

            Assert.Throws<BusinessRuleException>(() => SaleRepository.UpdateHeader(saleId, null, null, "Cheque"));
            Assert.Throws<BusinessRuleException>(() => SaleRepository.UpdateHeader(saleId, null, null, Sale.PaymentInsurance));
            Assert.Throws<BusinessRuleException>(() => SaleRepository.UpdateHeader(int.MaxValue, null, null, Sale.PaymentCash));

            Assert.Equal(Sale.PaymentCash, SaleRepository.GetById(saleId).PaymentMethod);
        }

        // ------------------------------------------------------------------ Search / GetItems / GetById

        [Fact]
        public void Search_filters_by_customer_employee_payment_date_and_text()
        {
            string medicineName = TestDb.Unique("searchmed");
            string lastName = TestDb.Unique("searchcust");
            int medicineId = NewMedicine(2.00m, 50, name: medicineName);
            int customerId = NewCustomer(true, lastName);
            int cardSale = CreateSale(NewSale(customerId, null, Sale.PaymentCard), Item(medicineId, 1));
            int cashSale = CreateSale(NewSale(), Item(medicineId, 2));

            // Employee filter: exactly the two sales of this test's employee.
            DataTable byEmployee = SaleRepository.Search(null, null, null, employeeId, null, null);
            Assert.Equal(2, byEmployee.Rows.Count);

            // Customer filter.
            DataTable byCustomer = SaleRepository.Search(null, null, customerId, null, null, null);
            Assert.Equal(1, byCustomer.Rows.Count);
            Assert.Equal(cardSale, (int)byCustomer.Rows[0]["SaleID"]);
            Assert.Equal("Sale " + lastName, (string)byCustomer.Rows[0]["Customer"]);
            Assert.Equal(1, Convert.ToInt32(byCustomer.Rows[0]["Items"]));
            Assert.Equal(2.00m, (decimal)byCustomer.Rows[0]["Total"]);

            // Payment filter.
            DataTable cash = SaleRepository.Search(null, null, null, employeeId, Sale.PaymentCash, null);
            Assert.Equal(1, cash.Rows.Count);
            Assert.Equal(cashSale, (int)cash.Rows[0]["SaleID"]);
            Assert.Equal("Walk-in customer", (string)cash.Rows[0]["Customer"]);

            // Date filter: the sales were made "now" (allow a day for clock / time zone differences).
            DataTable recent = SaleRepository.Search(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), null, employeeId, null, null);
            Assert.Equal(2, recent.Rows.Count);
            DataTable old = SaleRepository.Search(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(-10), null, employeeId, null, null);
            Assert.Equal(0, old.Rows.Count);

            // Text: customer name, medicine name, and nothing for unknown text.
            DataTable byCustomerName = SaleRepository.Search(null, null, null, null, null, lastName);
            Assert.Equal(1, byCustomerName.Rows.Count);
            DataTable byMedicineName = SaleRepository.Search(null, null, null, null, null, medicineName);
            Assert.Equal(2, byMedicineName.Rows.Count);
            Assert.Equal(0, SaleRepository.Search(null, null, null, null, null, TestDb.Unique("nothing")).Rows.Count);

            // No filter at all: both sales are in the full list.
            DataTable all = SaleRepository.GetAll();
            Assert.True(ContainsSale(all, cardSale));
            Assert.True(ContainsSale(all, cashSale));
        }

        [Fact]
        public void Search_text_finds_walk_in_sales_by_the_label_shown_in_the_grid()
        {
            int medicineId = NewMedicine(2.00m, 50);
            int customerId = NewCustomer();
            int walkInSale = CreateSale(NewSale(), Item(medicineId, 1));
            int customerSale = CreateSale(NewSale(customerId), Item(medicineId, 1));

            // Limited to the employee of this test, so only its two sales can match.
            foreach (string text in new[] { "walk", "Walk-in customer", "WALK-IN" })
            {
                DataTable found = SaleRepository.Search(null, null, null, employeeId, null, text);
                Assert.True(ContainsSale(found, walkInSale), text);
                Assert.False(ContainsSale(found, customerSale), text);
                Assert.Equal("Walk-in customer", (string)found.Rows[0]["Customer"]);
            }
        }

        [Fact]
        public void Search_treats_like_wildcards_as_normal_text()
        {
            int medicineId = NewMedicine(2.00m, 50);
            CreateSale(NewSale(), Item(medicineId, 1));

            // "%" must not match everything.
            Assert.Equal(0, SaleRepository.Search(null, null, null, employeeId, null, "%").Rows.Count);
        }

        [Fact]
        public void GetItems_returns_the_lines_with_medicine_name_and_line_total()
        {
            string name = TestDb.Unique("itemmed");
            int medicineA = NewMedicine(2.50m, 20, name: name);
            int medicineB = NewMedicine(1.00m, 20);
            int saleId = CreateSale(NewSale(), Item(medicineA, 4), Item(medicineB, 1));

            DataTable items = SaleRepository.GetItems(saleId);

            Assert.Equal(2, items.Rows.Count);
            DataRow row = items.Select("MedicineID = " + medicineA)[0];
            Assert.StartsWith(name, (string)row["Medicine"]);
            Assert.Equal(4, (int)row["Quantity"]);
            Assert.Equal(2.50m, (decimal)row["Unit Price"]);
            Assert.Equal(10.00m, (decimal)row["Line Total"]);
        }

        [Fact]
        public void GetById_returns_null_for_a_missing_sale_and_reads_seeded_sale_with_names()
        {
            Assert.Null(SaleRepository.GetById(int.MaxValue));

            // Sale 1 of the seed data (read only).
            Sale seeded = SaleRepository.GetById(1);
            Assert.NotNull(seeded);
            Assert.False(string.IsNullOrWhiteSpace(seeded.EmployeeName));
            Assert.False(string.IsNullOrWhiteSpace(seeded.CustomerName));
            Assert.NotEmpty(seeded.Items);
            Assert.Equal(seeded.TotalAmount, seeded.CalculateTotal());
        }
    }
}
