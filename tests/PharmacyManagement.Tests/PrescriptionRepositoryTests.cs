using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;
using PharmacyManagement.Models;
using Xunit;

namespace PharmacyManagement.Tests
{
    [Collection("Database")]
    public class PrescriptionRepositoryTests
    {
        // ------------------------------------------------------------------ CRUD

        [Fact]
        public void Insert_and_GetById_round_trip()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = new Prescription
            {
                CustomerID = customer.CustomerID,
                DoctorName = "Dr. Round Trip",
                PrescriptionDate = new DateTime(2024, 4, 9, 13, 45, 0),     // the time part is dropped
                Notes = "Twice a day"
            };
            prescription.PrescriptionID = PrescriptionRepository.Insert(prescription);
            try
            {
                Assert.True(prescription.PrescriptionID > 0);

                Prescription loaded = PrescriptionRepository.GetById(prescription.PrescriptionID);
                Assert.NotNull(loaded);
                Assert.Equal(customer.CustomerID, loaded.CustomerID);
                Assert.Equal("Dr. Round Trip", loaded.DoctorName);
                Assert.Equal(new DateTime(2024, 4, 9), loaded.PrescriptionDate);
                Assert.Equal("Twice a day", loaded.Notes);
                Assert.Equal(customer.FullName, loaded.CustomerName);      // from the JOIN
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Empty_notes_are_stored_as_null()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = new Prescription
            {
                CustomerID = customer.CustomerID,
                DoctorName = "Dr. No Notes",
                PrescriptionDate = new DateTime(2024, 4, 9),
                Notes = "  "
            };
            prescription.PrescriptionID = PrescriptionRepository.Insert(prescription);
            try
            {
                Assert.Null(PrescriptionRepository.GetById(prescription.PrescriptionID).Notes);
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void GetById_returns_null_when_not_found()
        {
            Assert.Null(PrescriptionRepository.GetById(-1));
        }

        [Fact]
        public void Insert_for_an_unknown_customer_is_a_foreign_key_violation()
        {
            Prescription prescription = new Prescription
            {
                CustomerID = -1,
                DoctorName = "Dr. Nobody",
                PrescriptionDate = new DateTime(2024, 4, 9)
            };

            SqlException ex = Assert.Throws<SqlException>(() => PrescriptionRepository.Insert(prescription));
            Assert.True(Db.IsForeignKeyViolation(ex));
        }

        [Fact]
        public void Update_saves_all_fields()
        {
            Customer first = CustomerModuleTestData.InsertCustomer();
            Customer second = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(first.CustomerID);
            try
            {
                prescription.CustomerID = second.CustomerID;
                prescription.DoctorName = "Dr. Changed";
                prescription.PrescriptionDate = new DateTime(2023, 11, 30);
                prescription.Notes = "";

                Assert.Equal(1, PrescriptionRepository.Update(prescription));

                Prescription loaded = PrescriptionRepository.GetById(prescription.PrescriptionID);
                Assert.Equal(second.CustomerID, loaded.CustomerID);
                Assert.Equal(second.FullName, loaded.CustomerName);
                Assert.Equal("Dr. Changed", loaded.DoctorName);
                Assert.Equal(new DateTime(2023, 11, 30), loaded.PrescriptionDate);
                Assert.Null(loaded.Notes);
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(first.CustomerID);
                CustomerModuleTestData.RemoveCustomer(second.CustomerID);
            }
        }

        [Fact]
        public void Update_returns_zero_for_unknown_id()
        {
            Prescription prescription = new Prescription
            {
                PrescriptionID = -1,
                CustomerID = 1,
                DoctorName = "Dr. Nobody",
                PrescriptionDate = new DateTime(2024, 4, 9)
            };
            Assert.Equal(0, PrescriptionRepository.Update(prescription));
        }

        [Fact]
        public void Update_cannot_move_a_prescription_that_was_used_in_a_sale_to_another_customer()
        {
            Customer owner = CustomerModuleTestData.InsertCustomer();
            Customer other = CustomerModuleTestData.InsertCustomer();
            Employee employee = TestDb.InsertEmployee();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(owner.CustomerID);
            int saleId = CustomerModuleTestData.InsertSale(owner.CustomerID, employee.EmployeeID, prescription.PrescriptionID, DateTime.Now);
            try
            {
                // Moving it to another customer is refused and nothing is saved.
                Prescription moved = PrescriptionRepository.GetById(prescription.PrescriptionID);
                moved.CustomerID = other.CustomerID;
                moved.DoctorName = "Dr. Should Not Be Saved";
                BusinessRuleException error = Assert.Throws<BusinessRuleException>(() => PrescriptionRepository.Update(moved));
                Assert.Contains("already used in a sale", error.Message);

                Prescription unchanged = PrescriptionRepository.GetById(prescription.PrescriptionID);
                Assert.Equal(owner.CustomerID, unchanged.CustomerID);
                Assert.NotEqual("Dr. Should Not Be Saved", unchanged.DoctorName);

                // Doctor, date and notes can still be corrected.
                unchanged.DoctorName = "Dr. Corrected Name";
                unchanged.Notes = "corrected";
                Assert.Equal(1, PrescriptionRepository.Update(unchanged));
                Assert.Equal("Dr. Corrected Name", PrescriptionRepository.GetById(prescription.PrescriptionID).DoctorName);

                // Once the sale is gone the prescription can be moved again.
                CustomerModuleTestData.RemoveSale(saleId);
                unchanged.CustomerID = other.CustomerID;
                Assert.Equal(1, PrescriptionRepository.Update(unchanged));
                Assert.Equal(other.CustomerID, PrescriptionRepository.GetById(prescription.PrescriptionID).CustomerID);
            }
            finally
            {
                CustomerModuleTestData.RemoveSale(saleId);
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                TestDb.RemoveEmployee(employee.EmployeeID);
                CustomerModuleTestData.RemoveCustomer(owner.CustomerID);
                CustomerModuleTestData.RemoveCustomer(other.CustomerID);
            }
        }

        [Fact]
        public void Delete_removes_the_prescription()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(customer.CustomerID);
            try
            {
                Assert.Equal(1, PrescriptionRepository.Delete(prescription.PrescriptionID));
                Assert.Null(PrescriptionRepository.GetById(prescription.PrescriptionID));
                Assert.Equal(0, PrescriptionRepository.Delete(prescription.PrescriptionID));
            }
            finally
            {
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        // ------------------------------------------------------------------ foreign key

        [Fact]
        public void Delete_is_blocked_when_a_sale_uses_the_prescription()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Employee employee = TestDb.InsertEmployee();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(customer.CustomerID);
            Assert.Equal(0, PrescriptionRepository.CountSales(prescription.PrescriptionID));

            int saleId = CustomerModuleTestData.InsertSale(customer.CustomerID, employee.EmployeeID, prescription.PrescriptionID, DateTime.Now);
            try
            {
                Assert.Equal(1, PrescriptionRepository.CountSales(prescription.PrescriptionID));

                SqlException ex = Assert.Throws<SqlException>(() => PrescriptionRepository.Delete(prescription.PrescriptionID));
                Assert.True(Db.IsForeignKeyViolation(ex));
                Assert.Contains("DELETE statement", ex.Message);
                Assert.NotNull(PrescriptionRepository.GetById(prescription.PrescriptionID));

                // The grid shows how often the prescription was used.
                DataTable found = PrescriptionRepository.Search(customer.LastName, null, null, null);
                Assert.Single(found.Rows);
                Assert.Equal(1, (int)found.Rows[0]["Used in Sales"]);
            }
            finally
            {
                CustomerModuleTestData.RemoveSale(saleId);
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                TestDb.RemoveEmployee(employee.EmployeeID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        // ------------------------------------------------------------------ search

        [Fact]
        public void GetAll_shows_the_customer_name_through_the_join()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Prescription prescription = CustomerModuleTestData.InsertPrescription(customer.CustomerID);
            try
            {
                DataTable all = PrescriptionRepository.GetAll();

                foreach (string column in new[] { "PrescriptionID", "Customer", "Doctor", "Date", "Notes", "Used in Sales" })
                {
                    Assert.True(all.Columns.Contains(column), "missing column " + column);
                }

                DataRow row = all.Rows.Cast<DataRow>().Single(r => (int)r["PrescriptionID"] == prescription.PrescriptionID);
                Assert.Equal(customer.FullName, row["Customer"]);
                Assert.Equal(prescription.DoctorName, row["Doctor"]);
                Assert.Equal(new DateTime(2024, 3, 10), (DateTime)row["Date"]);
                Assert.Equal(0, (int)row["Used in Sales"]);
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(prescription.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
            }
        }

        [Fact]
        public void Search_filters_by_text_customer_and_date_range()
        {
            Customer anna = CustomerModuleTestData.InsertCustomer();
            Customer ben = CustomerModuleTestData.InsertCustomer();
            string doctor = "Dr. " + TestDb.Unique("doc");      // shared by all three prescriptions

            Prescription annaJanuary = CustomerModuleTestData.InsertPrescription(anna.CustomerID, doctor, new DateTime(2024, 1, 10));
            Prescription annaMarch = CustomerModuleTestData.InsertPrescription(anna.CustomerID, doctor, new DateTime(2024, 3, 20));
            Prescription benMarch = CustomerModuleTestData.InsertPrescription(ben.CustomerID, doctor, new DateTime(2024, 3, 25));
            try
            {
                // Doctor name: all three, newest first
                DataTable byDoctor = PrescriptionRepository.Search(doctor.Substring(4).ToUpper(), null, null, null);
                Assert.Equal(3, byDoctor.Rows.Count);
                Assert.Equal(benMarch.PrescriptionID, (int)byDoctor.Rows[0]["PrescriptionID"]);
                Assert.Equal(annaJanuary.PrescriptionID, (int)byDoctor.Rows[2]["PrescriptionID"]);

                // Customer name
                DataTable byCustomerName = PrescriptionRepository.Search(anna.LastName, null, null, null);
                Assert.Equal(2, byCustomerName.Rows.Count);
                Assert.All(byCustomerName.Rows.Cast<DataRow>(), r => Assert.Equal(anna.FullName, r["Customer"]));

                // Customer id
                Assert.Equal(2, PrescriptionRepository.Search("", anna.CustomerID, null, null).Rows.Count);
                Assert.Single(PrescriptionRepository.Search(doctor, ben.CustomerID, null, null).Rows);

                // Date range (both ends are included)
                Assert.Equal(2, PrescriptionRepository.Search(doctor, null, new DateTime(2024, 3, 20), new DateTime(2024, 3, 25)).Rows.Count);
                Assert.Single(PrescriptionRepository.Search(doctor, null, new DateTime(2024, 3, 21), new DateTime(2024, 3, 25)).Rows);
                Assert.Single(PrescriptionRepository.Search(doctor, null, null, new DateTime(2024, 1, 10)).Rows);       // only "to"
                Assert.Equal(2, PrescriptionRepository.Search(doctor, null, new DateTime(2024, 1, 11), null).Rows.Count);  // only "from"
                Assert.Empty(PrescriptionRepository.Search(doctor, null, new DateTime(2024, 4, 1), new DateTime(2024, 4, 30)).Rows);

                // A time of day in the filter does not matter
                Assert.Single(PrescriptionRepository.Search(doctor, null, null, new DateTime(2024, 1, 10, 0, 0, 1)).Rows);

                // All filters together
                DataTable combined = PrescriptionRepository.Search(doctor, anna.CustomerID, new DateTime(2024, 3, 1), new DateTime(2024, 3, 31));
                Assert.Single(combined.Rows);
                Assert.Equal(annaMarch.PrescriptionID, (int)combined.Rows[0]["PrescriptionID"]);

                // No filter = everything
                Assert.Equal(PrescriptionRepository.GetAll().Rows.Count, PrescriptionRepository.Search("", null, null, null).Rows.Count);
                Assert.Equal(PrescriptionRepository.GetAll().Rows.Count, PrescriptionRepository.Search(null, null, null, null).Rows.Count);
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(annaJanuary.PrescriptionID);
                CustomerModuleTestData.RemovePrescription(annaMarch.PrescriptionID);
                CustomerModuleTestData.RemovePrescription(benMarch.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(anna.CustomerID);
                CustomerModuleTestData.RemoveCustomer(ben.CustomerID);
            }
        }

        [Theory]
        [InlineData("%")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DROP TABLE Prescriptions; --")]
        public void Search_treats_special_characters_as_normal_text(string text)
        {
            Assert.Empty(PrescriptionRepository.Search(text, null, null, null).Rows);
            Assert.True(PrescriptionRepository.GetAll().Rows.Count >= 5);
        }

        // ------------------------------------------------------------------ lookup for the Sales module

        [Fact]
        public void GetLookupForCustomer_lists_the_customers_prescriptions_newest_first()
        {
            Customer customer = CustomerModuleTestData.InsertCustomer();
            Customer other = CustomerModuleTestData.InsertCustomer();
            Prescription older = CustomerModuleTestData.InsertPrescription(customer.CustomerID, "Dr. Old", new DateTime(2024, 2, 1));
            Prescription newer = CustomerModuleTestData.InsertPrescription(customer.CustomerID, "Dr. New", new DateTime(2024, 5, 9));
            Prescription foreign = CustomerModuleTestData.InsertPrescription(other.CustomerID);
            try
            {
                DataTable lookup = PrescriptionRepository.GetLookupForCustomer(customer.CustomerID);

                Assert.Equal(2, lookup.Columns.Count);
                Assert.Equal(2, lookup.Rows.Count);
                Assert.Equal(newer.PrescriptionID, (int)lookup.Rows[0]["PrescriptionID"]);
                Assert.Equal("#" + newer.PrescriptionID + " — Dr. New — 2024-05-09", lookup.Rows[0]["DisplayText"]);
                Assert.Equal(older.PrescriptionID, (int)lookup.Rows[1]["PrescriptionID"]);
                Assert.Equal("#" + older.PrescriptionID + " — Dr. Old — 2024-02-01", lookup.Rows[1]["DisplayText"]);

                Assert.Empty(PrescriptionRepository.GetLookupForCustomer(-1).Rows);
            }
            finally
            {
                CustomerModuleTestData.RemovePrescription(older.PrescriptionID);
                CustomerModuleTestData.RemovePrescription(newer.PrescriptionID);
                CustomerModuleTestData.RemovePrescription(foreign.PrescriptionID);
                CustomerModuleTestData.RemoveCustomer(customer.CustomerID);
                CustomerModuleTestData.RemoveCustomer(other.CustomerID);
            }
        }
    }
}
