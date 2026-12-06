namespace PharmacyManagement.Models
{
    /// <summary>One row of the Medicines table.</summary>
    public class Medicine
    {
        /// <summary>The dosage forms offered in the Medicines form.</summary>
        public static readonly string[] DosageForms =
        {
            "Tablet", "Capsule", "Syrup", "Suspension", "Injection", "Cream", "Gel",
            "Drops", "Inhaler", "Nasal Spray", "Effervescent", "Lozenge"
        };

        public int MedicineID { get; set; }
        public string MedicineName { get; set; }
        public string GenericName { get; set; }     // optional
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }
        public string DosageForm { get; set; }      // Tablet, Capsule, Syrup, ...
        public string Strength { get; set; }        // 500 mg, 5 mg/ml, ...
        public decimal UnitPrice { get; set; }
        public int QuantityInStock { get; set; }
        public int ReorderLevel { get; set; } = 10;
        public DateTime ExpiryDate { get; set; }
        public bool RequiresPrescription { get; set; }
        public string ImagePath { get; set; }       // optional path of a picture file
        public bool IsActive { get; set; } = true;

        // Filled by JOINs when a repository wants to show names instead of ids.
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }

        /// <summary>True when the stock has reached the reorder level.</summary>
        public bool IsLowStock
        {
            get { return QuantityInStock <= ReorderLevel; }
        }

        /// <summary>True when the expiry date is in the past.</summary>
        public bool IsExpired
        {
            get { return ExpiryDate.Date < DateTime.Today; }
        }

        /// <summary>Text for lists, e.g. "Panadol 500 mg (Tablet)".</summary>
        public string DisplayName
        {
            get { return MedicineName + " " + Strength + " (" + DosageForm + ")"; }
        }
    }
}
