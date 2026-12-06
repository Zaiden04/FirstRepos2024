namespace PharmacyManagement.Models
{
    /// <summary>One row of the Prescriptions table.</summary>
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int CustomerID { get; set; }
        public string DoctorName { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public string Notes { get; set; }           // optional

        // Filled by a JOIN when the customer name is needed.
        public string CustomerName { get; set; }
    }
}
