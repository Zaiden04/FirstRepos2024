using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    /// <summary>
    /// Tests for the reports. Each test builds its own small "pharmacy"
    /// (ReportScenario) with unique names and sales dated in March 2001, a
    /// period no other data uses, so the expected numbers are exactly known.
    /// </summary>
    [Collection("Database")]
    public class ReportRepositoryTests
    {
        private static readonly DateTime From = new DateTime(2001, 3, 1);
        private static readonly DateTime To = new DateTime(2001, 3, 31);

        // A period that certainly has no sales at all.
        private static readonly DateTime EmptyFrom = new DateTime(1990, 1, 1);
        private static readonly DateTime EmptyTo = new DateTime(1990, 1, 31);

        private static string[] ColumnNames(DataTable table)
        {
            return table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        }

        // The first row whose column has the given value, or null.
        private static DataRow Find(DataTable table, string column, object value)
        {
            return table.Rows.Cast<DataRow>().FirstOrDefault(r => Equals(r[column], value));
        }

        // ------------------------------------------------------------------ columns

        [Fact]
        public void Every_report_runs_and_returns_the_expected_columns()
        {
            DateTime from = DateTime.Today.AddDays(-365);
            DateTime to = DateTime.Today;

            Assert.Equal(new[] { "SaleID", "Sale Date", "Customer", "Employee", "Payment", "Items", "Total" },
                ColumnNames(ReportRepository.SalesByDateRange(from, to)));
            Assert.Equal(new[] { "Day", "Sales", "Revenue", "Average Sale" },
                ColumnNames(ReportRepository.SalesSummaryByDay(from, to)));
            Assert.Equal(new[] { "EmployeeID", "Employee", "Position", "Sales", "Revenue", "Average Sale" },
                ColumnNames(ReportRepository.SalesByEmployee(from, to)));
            Assert.Equal(new[] { "Category", "Sales", "Units Sold", "Revenue" },
                ColumnNames(ReportRepository.SalesByCategory(from, to)));
            Assert.Equal(new[] { "MedicineID", "Medicine", "Strength", "Category", "Units Sold", "Revenue" },
                ColumnNames(ReportRepository.TopSellingMedicines(from, to, 5)));
            Assert.Equal(new[] { "CustomerID", "Customer", "Phone", "Sales", "Total Spent", "Last Purchase" },
                ColumnNames(ReportRepository.CustomerPurchases(from, to)));
            Assert.Equal(new[] { "SaleID", "Sale Date", "PrescriptionID", "Patient", "Doctor", "Prescription Date", "Employee", "Items", "Total" },
                ColumnNames(ReportRepository.PrescriptionSales(from, to)));
            Assert.Equal(new[] { "MedicineID", "Medicine", "Strength", "Category", "In Stock", "Reorder Level", "Supplier", "Supplier Phone" },
                ColumnNames(ReportRepository.LowStock()));
            Assert.Equal(new[] { "MedicineID", "Medicine", "Strength", "Category", "Supplier", "In Stock", "Expiry Date", "Days Left" },
                ColumnNames(ReportRepository.ExpiringMedicines(30)));
            Assert.Equal(new[] { "MedicineID", "Medicine", "Strength", "Category", "Supplier", "In Stock", "Expiry Date", "Days Expired" },
                ColumnNames(ReportRepository.Expired()));
            Assert.Equal(new[] { "Category", "Medicines", "Units", "Stock Value" },
                ColumnNames(ReportRepository.InventoryValuation()));
            Assert.Equal(new[] { "Type", "ID", "Name", "Details" },
                ColumnNames(ReportRepository.GlobalSearch("a", true)));
        }

        [Fact]
        public void Seed_data_shows_up_in_the_sales_reports()
        {
            // The seed sales are dated relative to today, all within the last year.
            DateTime from = DateTime.Today.AddDays(-365);
            DateTime to = DateTime.Today;

            Assert.True(ReportRepository.SalesCount(from, to) > 0);
            Assert.True(ReportRepository.TotalRevenue(from, to) > 0);
            Assert.True(ReportRepository.SalesByDateRange(from, to).Rows.Count > 0);
            Assert.True(ReportRepository.SalesByCategory(from, to).Rows.Count > 0);
            Assert.True(ReportRepository.InventoryValuation().Rows.Count > 0);
        }

        [Fact]
        public void No_report_exposes_salaries()
        {
            DateTime from = DateTime.Today.AddDays(-365);
            DateTime to = DateTime.Today;

            DataTable[] tables =
            {
                ReportRepository.SalesByDateRange(from, to), ReportRepository.SalesSummaryByDay(from, to),
                ReportRepository.SalesByEmployee(from, to), ReportRepository.SalesByCategory(from, to),
                ReportRepository.TopSellingMedicines(from, to, 5), ReportRepository.CustomerPurchases(from, to),
                ReportRepository.PrescriptionSales(from, to), ReportRepository.LowStock(),
                ReportRepository.ExpiringMedicines(30), ReportRepository.Expired(),
                ReportRepository.InventoryValuation(), ReportRepository.GlobalSearch("a", true)
            };

            foreach (DataTable table in tables)
            {
                Assert.DoesNotContain(ColumnNames(table), name => name.Contains("Salary", StringComparison.OrdinalIgnoreCase));
            }
        }

        // ------------------------------------------------------------------ empty period and bad arguments

        [Fact]
        public void A_period_without_sales_gives_empty_reports_and_zero_totals()
        {
            Assert.Equal(0, ReportRepository.SalesCount(EmptyFrom, EmptyTo));
            Assert.Equal(0m, ReportRepository.TotalRevenue(EmptyFrom, EmptyTo));
            Assert.Empty(ReportRepository.SalesByDateRange(EmptyFrom, EmptyTo).Rows);
            Assert.Empty(ReportRepository.SalesSummaryByDay(EmptyFrom, EmptyTo).Rows);
            Assert.Empty(ReportRepository.SalesByEmployee(EmptyFrom, EmptyTo).Rows);
            Assert.Empty(ReportRepository.SalesByCategory(EmptyFrom, EmptyTo).Rows);
            Assert.Empty(ReportRepository.TopSellingMedicines(EmptyFrom, EmptyTo, 10).Rows);
            Assert.Empty(ReportRepository.CustomerPurchases(EmptyFrom, EmptyTo).Rows);
            Assert.Empty(ReportRepository.PrescriptionSales(EmptyFrom, EmptyTo).Rows);
        }

        [Fact]
        public void From_after_to_is_refused()
        {
            DateTime from = new DateTime(2001, 3, 2);
            DateTime to = new DateTime(2001, 3, 1);

            Assert.Throws<BusinessRuleException>(() => ReportRepository.SalesByDateRange(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.SalesSummaryByDay(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.SalesByEmployee(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.SalesByCategory(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.TopSellingMedicines(from, to, 5));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.CustomerPurchases(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.PrescriptionSales(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.TotalRevenue(from, to));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.SalesCount(from, to));
        }

        [Fact]
        public void Invalid_numbers_are_refused()
        {
            Assert.Throws<BusinessRuleException>(() => ReportRepository.TopSellingMedicines(From, To, 0));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.TopSellingMedicines(From, To, -3));
            Assert.Throws<BusinessRuleException>(() => ReportRepository.ExpiringMedicines(-1));
        }

        // ------------------------------------------------------------------ sales reports with known numbers

        [Fact]
        public void TotalRevenue_and_SalesCount_use_whole_days_and_include_both_ends()
        {
            using (ReportScenario s = new ReportScenario())
            {
                // March 2001: 30 + 20 + 14 + 25. The sale of 1 April is outside.
                Assert.Equal(89.00m, ReportRepository.TotalRevenue(From, To));
                Assert.Equal(4, ReportRepository.SalesCount(From, To));

                // One single day: the sale at 23:59:59 on 31 March still counts.
                Assert.Equal(25.00m, ReportRepository.TotalRevenue(To, To));
                Assert.Equal(1, ReportRepository.SalesCount(To, To));

                // A time part in the arguments is ignored.
                Assert.Equal(89.00m, ReportRepository.TotalRevenue(From.AddHours(18), To.AddHours(1)));

                // Extending the range by one day picks up the April sale.
                Assert.Equal(1089.00m, ReportRepository.TotalRevenue(From, To.AddDays(1)));
                Assert.Equal(5, ReportRepository.SalesCount(From, To.AddDays(1)));
            }
        }

        [Fact]
        public void SalesByDateRange_lists_each_sale_with_names_and_walk_in_label()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.SalesByDateRange(From, To);
                Assert.Equal(4, table.Rows.Count);

                // Ordered by date.
                Assert.Equal(new[] { s.Sale1, s.Sale2, s.Sale3, s.Sale4 },
                    table.Rows.Cast<DataRow>().Select(r => (int)r["SaleID"]).ToArray());

                DataRow first = Find(table, "SaleID", s.Sale1);
                Assert.Equal(new DateTime(2001, 3, 5, 10, 0, 0), (DateTime)first["Sale Date"]);
                Assert.Equal("Rita " + s.Customer1LastName, first["Customer"]);
                Assert.Equal(s.Employee1.FullName, first["Employee"]);
                Assert.Equal("Cash", first["Payment"]);
                Assert.Equal(2, Convert.ToInt32(first["Items"]));
                Assert.Equal(30.00m, (decimal)first["Total"]);

                DataRow walkIn = Find(table, "SaleID", s.Sale3);
                Assert.Equal("Walk-in customer", walkIn["Customer"]);
                Assert.Equal(14.00m, (decimal)walkIn["Total"]);
            }
        }

        [Fact]
        public void SalesSummaryByDay_groups_the_sales_per_day()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.SalesSummaryByDay(From, To);
                Assert.Equal(3, table.Rows.Count);

                Assert.Equal(new DateTime(2001, 3, 5), (DateTime)table.Rows[0]["Day"]);
                Assert.Equal(2, Convert.ToInt32(table.Rows[0]["Sales"]));
                Assert.Equal(50.00m, (decimal)table.Rows[0]["Revenue"]);
                Assert.Equal(25.00m, (decimal)table.Rows[0]["Average Sale"]);

                Assert.Equal(new DateTime(2001, 3, 10), (DateTime)table.Rows[1]["Day"]);
                Assert.Equal(1, Convert.ToInt32(table.Rows[1]["Sales"]));
                Assert.Equal(14.00m, (decimal)table.Rows[1]["Revenue"]);

                Assert.Equal(new DateTime(2001, 3, 31), (DateTime)table.Rows[2]["Day"]);
                Assert.Equal(25.00m, (decimal)table.Rows[2]["Revenue"]);
            }
        }

        [Fact]
        public void SalesByEmployee_counts_and_sums_per_employee()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.SalesByEmployee(From, To);
                Assert.Equal(2, table.Rows.Count);

                // Highest revenue first.
                DataRow first = table.Rows[0];
                Assert.Equal(s.Employee1.EmployeeID, (int)first["EmployeeID"]);
                Assert.Equal(s.Employee1.FullName, first["Employee"]);
                Assert.Equal("Pharmacist", first["Position"]);
                Assert.Equal(3, Convert.ToInt32(first["Sales"]));
                Assert.Equal(69.00m, (decimal)first["Revenue"]);
                Assert.Equal(23.00m, (decimal)first["Average Sale"]);

                DataRow second = table.Rows[1];
                Assert.Equal(s.Employee2.EmployeeID, (int)second["EmployeeID"]);
                Assert.Equal(1, Convert.ToInt32(second["Sales"]));
                Assert.Equal(20.00m, (decimal)second["Revenue"]);
            }
        }

        [Fact]
        public void SalesByCategory_sums_quantity_and_revenue_per_category()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.SalesByCategory(From, To);
                Assert.Equal(2, table.Rows.Count);

                // Category A: medicine 1 (2 + 1 units at 10.00) and medicine 2 (5 + 1 units at 4.00).
                DataRow a = table.Rows[0];
                Assert.Equal(s.CategoryAName, a["Category"]);
                Assert.Equal(3, Convert.ToInt32(a["Sales"]));
                Assert.Equal(9, Convert.ToInt32(a["Units Sold"]));
                Assert.Equal(54.00m, (decimal)a["Revenue"]);

                // Category B: medicine 3 (4 + 10 units at 2.50).
                DataRow b = table.Rows[1];
                Assert.Equal(s.CategoryBName, b["Category"]);
                Assert.Equal(2, Convert.ToInt32(b["Sales"]));
                Assert.Equal(14, Convert.ToInt32(b["Units Sold"]));
                Assert.Equal(35.00m, (decimal)b["Revenue"]);

                // The category revenues add up to the total of the sales.
                Assert.Equal(54.00m + 35.00m, ReportRepository.TotalRevenue(From, To));
            }
        }

        [Fact]
        public void TopSellingMedicines_orders_by_units_and_respects_topN()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable all = ReportRepository.TopSellingMedicines(From, To, 10);
                Assert.Equal(3, all.Rows.Count);

                Assert.Equal(s.Medicine3, (int)all.Rows[0]["MedicineID"]);
                Assert.Equal(s.Medicine3Name, all.Rows[0]["Medicine"]);
                Assert.Equal(s.CategoryBName, all.Rows[0]["Category"]);
                Assert.Equal(14, Convert.ToInt32(all.Rows[0]["Units Sold"]));
                Assert.Equal(35.00m, (decimal)all.Rows[0]["Revenue"]);

                Assert.Equal(s.Medicine2, (int)all.Rows[1]["MedicineID"]);
                Assert.Equal(6, Convert.ToInt32(all.Rows[1]["Units Sold"]));
                Assert.Equal(24.00m, (decimal)all.Rows[1]["Revenue"]);

                Assert.Equal(s.Medicine1, (int)all.Rows[2]["MedicineID"]);
                Assert.Equal(3, Convert.ToInt32(all.Rows[2]["Units Sold"]));
                Assert.Equal(30.00m, (decimal)all.Rows[2]["Revenue"]);

                DataTable top2 = ReportRepository.TopSellingMedicines(From, To, 2);
                Assert.Equal(new[] { s.Medicine3, s.Medicine2 },
                    top2.Rows.Cast<DataRow>().Select(r => (int)r["MedicineID"]).ToArray());

                DataTable top1 = ReportRepository.TopSellingMedicines(From, To, 1);
                Assert.Single(top1.Rows);
            }
        }

        [Fact]
        public void CustomerPurchases_counts_sales_total_and_last_purchase_per_customer()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.CustomerPurchases(From, To);

                // Two customers; the walk-in sale is not listed.
                Assert.Equal(2, table.Rows.Count);

                DataRow first = table.Rows[0];
                Assert.Equal(s.Customer1, (int)first["CustomerID"]);
                Assert.Equal("Rita " + s.Customer1LastName, first["Customer"]);
                Assert.Equal(2, Convert.ToInt32(first["Sales"]));
                Assert.Equal(50.00m, (decimal)first["Total Spent"]);
                Assert.Equal(new DateTime(2001, 3, 5, 15, 30, 0), (DateTime)first["Last Purchase"]);

                DataRow second = table.Rows[1];
                Assert.Equal(s.Customer2, (int)second["CustomerID"]);
                Assert.Equal(1, Convert.ToInt32(second["Sales"]));
                Assert.Equal(25.00m, (decimal)second["Total Spent"]);
                Assert.Equal(new DateTime(2001, 3, 31, 23, 59, 59), (DateTime)second["Last Purchase"]);
            }
        }

        [Fact]
        public void PrescriptionSales_shows_only_sales_with_a_prescription()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.PrescriptionSales(From, To);
                Assert.Single(table.Rows);

                DataRow row = table.Rows[0];
                Assert.Equal(s.Sale1, (int)row["SaleID"]);
                Assert.Equal(s.Prescription, (int)row["PrescriptionID"]);
                Assert.Equal("Rita " + s.Customer1LastName, row["Patient"]);
                Assert.Equal(s.DoctorName, row["Doctor"]);
                Assert.Equal(new DateTime(2001, 3, 4), (DateTime)row["Prescription Date"]);
                Assert.Equal(s.Employee1.FullName, row["Employee"]);
                Assert.Equal(2, Convert.ToInt32(row["Items"]));
                Assert.Equal(30.00m, (decimal)row["Total"]);
            }
        }

        // ------------------------------------------------------------------ stock reports

        [Fact]
        public void LowStock_lists_medicines_at_or_below_the_reorder_level_with_their_supplier()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.LowStock();

                // Medicine 1: stock 5, reorder level 10.
                DataRow below = Find(table, "MedicineID", s.Medicine1);
                Assert.NotNull(below);
                Assert.Equal(s.Medicine1Name, below["Medicine"]);
                Assert.Equal(s.CategoryAName, below["Category"]);
                Assert.Equal(5, (int)below["In Stock"]);
                Assert.Equal(10, (int)below["Reorder Level"]);
                Assert.Equal(s.SupplierName, below["Supplier"]);
                Assert.Equal("+961 1 555 000", below["Supplier Phone"]);

                // Medicine 2: stock exactly at the reorder level is also low.
                Assert.NotNull(Find(table, "MedicineID", s.Medicine2));

                // Medicine 3 has plenty; the inactive medicine is ignored.
                Assert.Null(Find(table, "MedicineID", s.Medicine3));
                Assert.Null(Find(table, "MedicineID", s.InactiveMedicine));
            }
        }

        [Fact]
        public void ExpiringMedicines_includes_today_and_the_last_day_of_the_window()
        {
            using (ReportScenario s = new ReportScenario())
            {
                // Medicine 1 expires in 10 days, medicine 2 today, medicine 3 expired yesterday.
                DataTable ten = ReportRepository.ExpiringMedicines(10);
                DataRow inTenDays = Find(ten, "MedicineID", s.Medicine1);
                Assert.NotNull(inTenDays);
                Assert.Equal(10, Convert.ToInt32(inTenDays["Days Left"]));
                DataRow today = Find(ten, "MedicineID", s.Medicine2);
                Assert.NotNull(today);
                Assert.Equal(0, Convert.ToInt32(today["Days Left"]));
                Assert.Null(Find(ten, "MedicineID", s.Medicine3));          // already expired
                Assert.Null(Find(ten, "MedicineID", s.InactiveMedicine));   // inactive

                // One day less: medicine 1 is just outside the window.
                DataTable nine = ReportRepository.ExpiringMedicines(9);
                Assert.Null(Find(nine, "MedicineID", s.Medicine1));
                Assert.NotNull(Find(nine, "MedicineID", s.Medicine2));

                // 0 days = expires today.
                DataTable zero = ReportRepository.ExpiringMedicines(0);
                Assert.NotNull(Find(zero, "MedicineID", s.Medicine2));
                Assert.Null(Find(zero, "MedicineID", s.Medicine1));
            }
        }

        [Fact]
        public void Expired_lists_only_medicines_past_their_expiry_date()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.Expired();

                DataRow expired = Find(table, "MedicineID", s.Medicine3);
                Assert.NotNull(expired);
                Assert.Equal(1, Convert.ToInt32(expired["Days Expired"]));
                Assert.Equal(50, (int)expired["In Stock"]);

                Assert.Null(Find(table, "MedicineID", s.Medicine2));        // expires today: still good
                Assert.Null(Find(table, "MedicineID", s.Medicine1));
                Assert.Null(Find(table, "MedicineID", s.InactiveMedicine));
            }
        }

        [Fact]
        public void InventoryValuation_sums_units_and_value_per_category()
        {
            using (ReportScenario s = new ReportScenario())
            {
                DataTable table = ReportRepository.InventoryValuation();

                // Category A: 5 x 10.00 + 10 x 4.00 (the inactive medicine is not counted).
                DataRow a = Find(table, "Category", s.CategoryAName);
                Assert.NotNull(a);
                Assert.Equal(2, Convert.ToInt32(a["Medicines"]));
                Assert.Equal(15, Convert.ToInt32(a["Units"]));
                Assert.Equal(90.00m, (decimal)a["Stock Value"]);

                // Category B: 50 x 2.50.
                DataRow b = Find(table, "Category", s.CategoryBName);
                Assert.NotNull(b);
                Assert.Equal(1, Convert.ToInt32(b["Medicines"]));
                Assert.Equal(50, Convert.ToInt32(b["Units"]));
                Assert.Equal(125.00m, (decimal)b["Stock Value"]);
            }
        }

        // ------------------------------------------------------------------ global search

        [Fact]
        public void GlobalSearch_finds_medicine_customer_supplier_and_employee()
        {
            using (ReportScenario s = new ReportScenario())
            {
                // Every name of the scenario contains the same unique token.
                DataTable table = ReportRepository.GlobalSearch(s.Token, true);

                DataRow medicine = table.Rows.Cast<DataRow>()
                    .FirstOrDefault(r => (string)r["Type"] == "Medicine" && (int)r["ID"] == s.Medicine1);
                Assert.NotNull(medicine);
                Assert.Equal(s.Medicine1Name + " 500 mg", medicine["Name"]);
                Assert.Contains(s.CategoryAName, (string)medicine["Details"]);

                DataRow customer = table.Rows.Cast<DataRow>()
                    .FirstOrDefault(r => (string)r["Type"] == "Customer" && (int)r["ID"] == s.Customer1);
                Assert.NotNull(customer);
                Assert.Equal("Rita " + s.Customer1LastName, customer["Name"]);

                Assert.Contains(table.Rows.Cast<DataRow>(),
                    r => (string)r["Type"] == "Supplier" && (string)r["Name"] == s.SupplierName);

                // Search is case-insensitive and ignores spaces around the text.
                DataTable upper = ReportRepository.GlobalSearch("  " + s.Token.ToUpperInvariant() + "  ", true);
                Assert.Equal(table.Rows.Count, upper.Rows.Count);

                // Employees are found by name; the details show the position, never the salary.
                DataTable byEmployee = ReportRepository.GlobalSearch(s.Employee1.LastName, true);
                DataRow employee = Assert.Single(byEmployee.Rows.Cast<DataRow>());
                Assert.Equal("Employee", employee["Type"]);
                Assert.Equal(s.Employee1.EmployeeID, (int)employee["ID"]);
                Assert.StartsWith("Pharmacist", (string)employee["Details"]);
                Assert.DoesNotContain("1234", (string)employee["Details"]);
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void GlobalSearch_with_empty_text_returns_no_rows(string text)
        {
            Assert.Empty(ReportRepository.GlobalSearch(text, true).Rows);
        }

        [Theory]
        [InlineData("'; DROP TABLE Sales;--")]
        [InlineData("' OR '1'='1")]
        [InlineData("x' UNION ALL SELECT 'a', 1, Username, PasswordHash FROM dbo.Users --")]
        public void GlobalSearch_treats_sql_in_the_text_as_plain_text(string text)
        {
            int salesBefore = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Sales"));

            DataTable table = ReportRepository.GlobalSearch(text, true);

            // Nothing is called like that, so nothing is found - and nothing was executed.
            Assert.Empty(table.Rows);
            Assert.Equal(salesBefore, Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Sales")));
            Assert.NotNull(Db.Scalar("SELECT OBJECT_ID('dbo.Sales', 'U')"));
        }

        [Fact]
        public void GlobalSearch_treats_like_wildcards_as_normal_characters()
        {
            // A customer whose last name contains the three special LIKE characters.
            string token = TestDb.Unique("wild");
            string lastName = token + "x%y_z[w";
            int customerId = ReportScenario.InsertId(
                "INSERT INTO dbo.Customers (FirstName, LastName, Phone) VALUES ('Wild', @LastName, '+961 3 000 111')",
                Db.P("@LastName", lastName));
            try
            {
                // Searching for the literal characters finds the customer.
                Assert.Single(ReportRepository.GlobalSearch(lastName, true).Rows);
                Assert.Single(ReportRepository.GlobalSearch(token + "x%", true).Rows);
                Assert.Single(ReportRepository.GlobalSearch("y_z[", true).Rows.Cast<DataRow>(),
                    r => (int)r["ID"] == customerId && (string)r["Type"] == "Customer");
                Assert.Single(ReportRepository.GlobalSearch(token + "x%y_z[", true).Rows);

                // If % or _ worked as wildcards these would match. They must not.
                Assert.Empty(ReportRepository.GlobalSearch(token + "%w", true).Rows);
                Assert.Empty(ReportRepository.GlobalSearch(token + "x_y", true).Rows);
                Assert.Empty(ReportRepository.GlobalSearch(token + "[a-z]", true).Rows);

                // A lone % must not return the whole database.
                int everything = Convert.ToInt32(Db.Scalar(
                    "SELECT (SELECT COUNT(*) FROM dbo.Medicines) + (SELECT COUNT(*) FROM dbo.Customers)"));
                Assert.True(ReportRepository.GlobalSearch("%", true).Rows.Count < everything);
            }
            finally
            {
                Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID", Db.P("@CustomerID", customerId));
            }
        }

        // ------------------------------------------------------------------ CSV export

        [Fact]
        public void GlobalSearch_without_employees_hides_the_staff_records()
        {
            using (ReportScenario s = new ReportScenario())
            {
                // What a regular user gets (includeEmployees = false).
                Assert.Empty(ReportRepository.GlobalSearch(s.Employee1.LastName, false).Rows);

                DataTable forUser = ReportRepository.GlobalSearch(s.Token, false);
                Assert.DoesNotContain(forUser.Rows.Cast<DataRow>(), r => (string)r["Type"] == "Employee");
                Assert.Contains(forUser.Rows.Cast<DataRow>(), r => (string)r["Type"] == "Medicine");
                Assert.Contains(forUser.Rows.Cast<DataRow>(), r => (string)r["Type"] == "Customer");

                Assert.DoesNotContain(ReportRepository.GlobalSearch("Pharmacist", false).Rows.Cast<DataRow>(),
                    r => (string)r["Type"] == "Employee");

                // An administrator still finds the employee.
                Assert.Single(ReportRepository.GlobalSearch(s.Employee1.LastName, true).Rows);
            }
        }

        [Fact]
        public void CsvExporter_makes_text_that_looks_like_a_formula_harmless()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("Count", typeof(int));
            table.Rows.Add("=1+1", -5m, -3);
            table.Rows.Add("+961 3 123 456", 1m, 1);
            table.Rows.Add("-minus", 1m, 1);
            table.Rows.Add("@cmd", 1m, 1);
            table.Rows.Add("  =spaces", 1m, 1);
            table.Rows.Add("=HYPERLINK(\"http://bad.example\",\"click\")", 1m, 1);
            table.Rows.Add("Normal name", 1m, 1);
            table.Rows.Add("a=b", 1m, 1);

            string[] lines = CsvExporter.ToCsv(table).Split(new[] { "\r\n" }, StringSplitOptions.None);

            // Text cells get a single quote in front; negative NUMBERS stay numbers.
            Assert.Equal("'=1+1,-5.00,-3", lines[1]);
            Assert.Equal("'+961 3 123 456,1.00,1", lines[2]);
            Assert.Equal("'-minus,1.00,1", lines[3]);
            Assert.Equal("'@cmd,1.00,1", lines[4]);
            Assert.Equal("'  =spaces,1.00,1", lines[5]);
            Assert.Equal("\"'=HYPERLINK(\"\"http://bad.example\"\",\"\"click\"\")\",1.00,1", lines[6]);
            Assert.Equal("Normal name,1.00,1", lines[7]);
            Assert.Equal("a=b,1.00,1", lines[8]);
        }

        [Fact]
        public void CsvExporter_Quote_follows_the_csv_rules()
        {
            Assert.Equal("plain", CsvExporter.Quote("plain"));
            Assert.Equal("", CsvExporter.Quote(null));
            Assert.Equal("", CsvExporter.Quote(""));
            Assert.Equal("\"a,b\"", CsvExporter.Quote("a,b"));
            Assert.Equal("\"say \"\"hi\"\"\"", CsvExporter.Quote("say \"hi\""));
            Assert.Equal("\"line1\nline2\"", CsvExporter.Quote("line1\nline2"));
            Assert.Equal("\" padded \"", CsvExporter.Quote(" padded "));
        }

        [Fact]
        public void CsvExporter_ToCsv_writes_header_and_formatted_rows()
        {
            DataTable table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name, full", typeof(string));
            table.Columns.Add("Total", typeof(decimal));
            table.Columns.Add("Expiry Date", typeof(DateTime));
            table.Columns.Add("Sale Date", typeof(DateTime));
            table.Columns.Add("Active", typeof(bool));
            table.Rows.Add(1, "O'Neil, \"Rita\"", 1234.5m, new DateTime(2025, 3, 31), new DateTime(2025, 3, 31, 14, 5, 9), true);
            table.Rows.Add(2, DBNull.Value, 0m, DBNull.Value, DBNull.Value, false);

            string csv = CsvExporter.ToCsv(table);

            Assert.Equal(
                "ID,\"Name, full\",Total,Expiry Date,Sale Date,Active\r\n"
                + "1,\"O'Neil, \"\"Rita\"\"\",1234.50,2025-03-31,2025-03-31 14:05:09,Yes\r\n"
                + "2,,0.00,,,No\r\n",
                csv);
        }

        [Fact]
        public void CsvExporter_Save_writes_utf8_with_byte_order_mark()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Rows.Add("Zoé صيدلية");

            string path = Path.Combine(Path.GetTempPath(), TestDb.Unique("report") + ".csv");
            try
            {
                CsvExporter.Save(table, path);

                byte[] bytes = File.ReadAllBytes(path);
                Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3).ToArray());
                Assert.Equal("Name\r\nZoé صيدلية\r\n", File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }

    /// <summary>
    /// A small, known set of rows for the report tests, inserted directly with
    /// SQL and removed again by Dispose.
    ///
    ///   Medicine 1 (category A)  10.00   stock  5 / reorder 10   expires in 10 days
    ///   Medicine 2 (category A)   4.00   stock 10 / reorder 10   expires today
    ///   Medicine 3 (category B)   2.50   stock 50 / reorder 10   expired yesterday
    ///   Inactive medicine (A)     1.00   stock  0 / reorder 10   expires in 5 days
    ///
    ///   Sale 1  2001-03-05 10:00     customer 1  employee 1  prescription  2 x M1 + 4 x M3  = 30.00
    ///   Sale 2  2001-03-05 15:30     customer 1  employee 2                5 x M2           = 20.00
    ///   Sale 3  2001-03-10 09:00     walk-in     employee 1                1 x M1 + 1 x M2  = 14.00
    ///   Sale 4  2001-03-31 23:59:59  customer 2  employee 1                10 x M3          = 25.00
    ///   Sale 5  2001-04-01 00:00     customer 2  employee 2                100 x M1         = 1000.00  (outside March)
    /// </summary>
    public sealed class ReportScenario : IDisposable
    {
        public string Token;
        public string CategoryAName, CategoryBName, SupplierName, DoctorName;
        public string Medicine1Name, Medicine2Name, Medicine3Name, Customer1LastName;
        public int CategoryA, CategoryB, Supplier;
        public int Medicine1, Medicine2, Medicine3, InactiveMedicine;
        public int Customer1, Customer2, Prescription;
        public Employee Employee1, Employee2;
        public int Sale1, Sale2, Sale3, Sale4, Sale5;

        public ReportScenario()
        {
            try
            {
                Create();
            }
            catch
            {
                Dispose();      // do not leave half a scenario behind
                throw;
            }
        }

        private void Create()
        {
            Token = TestDb.Unique("rep");
            CategoryAName = Token + " cat A";
            CategoryBName = Token + " cat B";
            SupplierName = Token + " supplier";
            DoctorName = "Dr. " + Token;
            Medicine1Name = Token + " med one";
            Medicine2Name = Token + " med two";
            Medicine3Name = Token + " med three";
            Customer1LastName = Token + " first";

            CategoryA = InsertId("INSERT INTO dbo.Categories (CategoryName) VALUES (@Name)", Db.P("@Name", CategoryAName));
            CategoryB = InsertId("INSERT INTO dbo.Categories (CategoryName) VALUES (@Name)", Db.P("@Name", CategoryBName));
            Supplier = InsertId(
                "INSERT INTO dbo.Suppliers (SupplierName, ContactName, Phone) VALUES (@Name, 'Test Contact', '+961 1 555 000')",
                Db.P("@Name", SupplierName));

            Medicine1 = InsertMedicine(Medicine1Name, CategoryA, 10.00m, 5, 10, true);
            Medicine2 = InsertMedicine(Medicine2Name, CategoryA, 4.00m, 10, 0, true);
            Medicine3 = InsertMedicine(Medicine3Name, CategoryB, 2.50m, 50, -1, true);
            InactiveMedicine = InsertMedicine(Token + " med off", CategoryA, 1.00m, 0, 5, false);

            Customer1 = InsertId(
                "INSERT INTO dbo.Customers (FirstName, LastName, Phone) VALUES ('Rita', @LastName, '+961 3 111 222')",
                Db.P("@LastName", Customer1LastName));
            Customer2 = InsertId(
                "INSERT INTO dbo.Customers (FirstName, LastName, Phone) VALUES ('Omar', @LastName, '+961 3 333 444')",
                Db.P("@LastName", Token + " second"));

            Employee1 = TestDb.InsertEmployee("Pharmacist");
            Employee2 = TestDb.InsertEmployee("Cashier");

            Prescription = InsertId(
                "INSERT INTO dbo.Prescriptions (CustomerID, DoctorName, PrescriptionDate) VALUES (@CustomerID, @Doctor, '2001-03-04')",
                Db.P("@CustomerID", Customer1), Db.P("@Doctor", DoctorName));

            Sale1 = InsertSale(new DateTime(2001, 3, 5, 10, 0, 0), Customer1, Employee1.EmployeeID, Prescription, "Cash", 30.00m);
            InsertItem(Sale1, Medicine1, 2, 10.00m);
            InsertItem(Sale1, Medicine3, 4, 2.50m);

            Sale2 = InsertSale(new DateTime(2001, 3, 5, 15, 30, 0), Customer1, Employee2.EmployeeID, null, "Card", 20.00m);
            InsertItem(Sale2, Medicine2, 5, 4.00m);

            Sale3 = InsertSale(new DateTime(2001, 3, 10, 9, 0, 0), null, Employee1.EmployeeID, null, "Cash", 14.00m);
            InsertItem(Sale3, Medicine1, 1, 10.00m);
            InsertItem(Sale3, Medicine2, 1, 4.00m);

            Sale4 = InsertSale(new DateTime(2001, 3, 31, 23, 59, 59), Customer2, Employee1.EmployeeID, null, "Insurance", 25.00m);
            InsertItem(Sale4, Medicine3, 10, 2.50m);

            Sale5 = InsertSale(new DateTime(2001, 4, 1, 0, 0, 0), Customer2, Employee2.EmployeeID, null, "Cash", 1000.00m);
            InsertItem(Sale5, Medicine1, 100, 10.00m);
        }

        /// <summary>Runs an INSERT and returns the new identity value.</summary>
        public static int InsertId(string insertSql, params Microsoft.Data.SqlClient.SqlParameter[] parameters)
        {
            return Convert.ToInt32(Db.Scalar(insertSql + "; SELECT CAST(SCOPE_IDENTITY() AS INT);", parameters));
        }

        // expiryInDays is counted from the SQL Server date (negative = already expired).
        private int InsertMedicine(string name, int categoryId, decimal price, int stock, int expiryInDays, bool isActive)
        {
            return InsertId(@"
                INSERT INTO dbo.Medicines
                    (MedicineName, CategoryID, SupplierID, DosageForm, Strength, UnitPrice,
                     QuantityInStock, ReorderLevel, ExpiryDate, IsActive)
                VALUES
                    (@Name, @CategoryID, @SupplierID, 'Tablet', '500 mg', @Price,
                     @Stock, 10, DATEADD(DAY, @ExpiryInDays, CAST(GETDATE() AS DATE)), @IsActive)",
                Db.P("@Name", name), Db.P("@CategoryID", categoryId), Db.P("@SupplierID", Supplier),
                Db.P("@Price", price), Db.P("@Stock", stock), Db.P("@ExpiryInDays", expiryInDays),
                Db.P("@IsActive", isActive));
        }

        private static int InsertSale(DateTime date, int? customerId, int employeeId, int? prescriptionId, string payment, decimal total)
        {
            return InsertId(@"
                INSERT INTO dbo.Sales (SaleDate, CustomerID, EmployeeID, PrescriptionID, PaymentMethod, TotalAmount)
                VALUES (@SaleDate, @CustomerID, @EmployeeID, @PrescriptionID, @Payment, @Total)",
                Db.P("@SaleDate", date), Db.P("@CustomerID", customerId), Db.P("@EmployeeID", employeeId),
                Db.P("@PrescriptionID", prescriptionId), Db.P("@Payment", payment), Db.P("@Total", total));
        }

        private static void InsertItem(int saleId, int medicineId, int quantity, decimal unitPrice)
        {
            Db.Execute(
                "INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice) VALUES (@SaleID, @MedicineID, @Quantity, @UnitPrice)",
                Db.P("@SaleID", saleId), Db.P("@MedicineID", medicineId),
                Db.P("@Quantity", quantity), Db.P("@UnitPrice", unitPrice));
        }

        /// <summary>Removes everything the scenario created, children before parents.</summary>
        public void Dispose()
        {
            // Deleting a sale also deletes its items (ON DELETE CASCADE).
            Db.Execute("DELETE FROM dbo.Sales WHERE SaleID IN (@S1, @S2, @S3, @S4, @S5)",
                Db.P("@S1", Sale1), Db.P("@S2", Sale2), Db.P("@S3", Sale3), Db.P("@S4", Sale4), Db.P("@S5", Sale5));
            Db.Execute("DELETE FROM dbo.Prescriptions WHERE PrescriptionID = @ID", Db.P("@ID", Prescription));
            Db.Execute("DELETE FROM dbo.Medicines WHERE MedicineID IN (@M1, @M2, @M3, @M4)",
                Db.P("@M1", Medicine1), Db.P("@M2", Medicine2), Db.P("@M3", Medicine3), Db.P("@M4", InactiveMedicine));
            Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID IN (@C1, @C2)",
                Db.P("@C1", Customer1), Db.P("@C2", Customer2));
            Db.Execute("DELETE FROM dbo.Categories WHERE CategoryID IN (@A, @B)",
                Db.P("@A", CategoryA), Db.P("@B", CategoryB));
            Db.Execute("DELETE FROM dbo.Suppliers WHERE SupplierID = @ID", Db.P("@ID", Supplier));
            if (Employee1 != null) TestDb.RemoveEmployee(Employee1.EmployeeID);
            if (Employee2 != null) TestDb.RemoveEmployee(Employee2.EmployeeID);
        }
    }
}
