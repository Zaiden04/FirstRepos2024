namespace PharmacyManagement.Models
{
    /// <summary>One row of the Customers table.</summary>
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }           // optional
        public string Address { get; set; }         // optional
        public DateTime? DateOfBirth { get; set; }  // optional
        public bool IsActive { get; set; } = true;

        public string FullName
        {
            get { return (FirstName + " " + LastName).Trim(); }
        }
    }
}
