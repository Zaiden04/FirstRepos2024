namespace PharmacyManagement.Models
{
    /// <summary>One row of the Sales table, plus its lines (SaleItems).</summary>
    public class Sale
    {
        // The three values allowed in the PaymentMethod column.
        public const string PaymentCash = "Cash";
        public const string PaymentCard = "Card";
        public const string PaymentInsurance = "Insurance";

        public int SaleID { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public int? CustomerID { get; set; }        // null = walk-in customer
        public int EmployeeID { get; set; }
        public int? PrescriptionID { get; set; }    // null = no prescription
        public string PaymentMethod { get; set; } = PaymentCash;
        public decimal TotalAmount { get; set; }

        // Filled by JOINs when names are needed.
        public string CustomerName { get; set; }
        public string EmployeeName { get; set; }

        /// <summary>The lines of this sale.</summary>
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();

        /// <summary>Sum of all line totals (should equal TotalAmount).</summary>
        public decimal CalculateTotal()
        {
            decimal total = 0;
            foreach (SaleItem item in Items)
            {
                total += item.LineTotal;
            }
            return total;
        }
    }
}
