namespace PharmacyManagement.Models
{
    /// <summary>One row of the SaleItems table (one line of a sale).</summary>
    public class SaleItem
    {
        public int SaleItemID { get; set; }
        public int SaleID { get; set; }
        public int MedicineID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }      // price at the moment of the sale

        // Filled by a JOIN when the medicine name is needed.
        public string MedicineName { get; set; }

        public decimal LineTotal
        {
            get { return Quantity * UnitPrice; }
        }
    }
}
