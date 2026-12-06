namespace PharmacyManagement.Models
{
    /// <summary>One row of the Suppliers table.</summary>
    public class Supplier
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string ContactName { get; set; }     // optional
        public string Phone { get; set; }
        public string Email { get; set; }           // optional
        public string Address { get; set; }         // optional
        public bool IsActive { get; set; } = true;
    }
}
