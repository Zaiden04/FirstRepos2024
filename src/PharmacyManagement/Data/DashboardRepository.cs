using System.Data;

namespace PharmacyManagement.Data
{
    /// <summary>Small queries for the summary area of the main dashboard.</summary>
    public static class DashboardRepository
    {
        /// <summary>Number of active medicines.</summary>
        public static int CountMedicines()
        {
            return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Medicines WHERE IsActive = 1"));
        }

        /// <summary>Number of active customers.</summary>
        public static int CountCustomers()
        {
            return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM dbo.Customers WHERE IsActive = 1"));
        }

        /// <summary>Number of sales made today.</summary>
        public static int CountSalesToday()
        {
            return Convert.ToInt32(Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)"));
        }

        /// <summary>Money taken today (0 when there are no sales yet).</summary>
        public static decimal TotalSalesToday()
        {
            return Convert.ToDecimal(Db.Scalar(
                "SELECT ISNULL(SUM(TotalAmount), 0) FROM dbo.Sales WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)"));
        }

        /// <summary>
        /// Active medicines whose stock is at or below the reorder level.
        /// Columns: MedicineID, MedicineName, Strength, QuantityInStock, ReorderLevel.
        /// </summary>
        public static DataTable GetLowStockMedicines()
        {
            return Db.Query(@"
                SELECT MedicineID, MedicineName, Strength, QuantityInStock, ReorderLevel
                FROM dbo.Medicines
                WHERE IsActive = 1 AND QuantityInStock <= ReorderLevel
                ORDER BY QuantityInStock, MedicineName");
        }
    }
}
