
namespace gas_meter_backend.Models
{
    // Represents one day's consumption data for the dashboard chart.
    public class DailyConsumptionChart
    {
        // Billing date, for example: 2026-11-01
        public DateOnly BillingDate { get; set; }

        // Total gas consumed on that date (SCM).
        public decimal TotalConsumptionScm { get; set; }

        // Total billing amount for that date (₹).
        public decimal TotalEnergyCost { get; set; }
    }
}
