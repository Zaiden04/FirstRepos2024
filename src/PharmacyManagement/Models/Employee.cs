namespace PharmacyManagement.Models
{
    /// <summary>One row of the Employees table.</summary>
    public class Employee
    {
        /// <summary>The job titles offered in the Position lists.</summary>
        public static readonly string[] Positions = { "Manager", "Pharmacist", "Pharmacy Technician", "Cashier" };

        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }      // "M" or "F"
        public string Position { get; set; }
        public string Phone { get; set; }       // optional
        public string Email { get; set; }       // optional
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; } = true;

        /// <summary>First and last name together, e.g. "Sara Haddad".</summary>
        public string FullName
        {
            get { return (FirstName + " " + LastName).Trim(); }
        }
    }
}
