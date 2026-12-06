namespace PharmacyManagement.Models
{
    /// <summary>One row of the Categories table.</summary>
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }     // optional
    }
}
