
namespace gas_meter_backend.Models
{
    // Stores dashboard information for one consumer
    public class ConsumerDashboard
    {
        // Consumer ID
        public long ConsumerId { get; set; }

        // Consumer name
        public string ConsumerName { get; set; } = string.Empty;

        // Meter serial number
        public string Msn { get; set; } = string.Empty;

        // Current prepaid account balance
        public decimal CurrentBalance { get; set; }

        // Total gas consumption
        public decimal TotalConsumptionScm { get; set; }

        // Total amount deducted
        public decimal TotalAmountDeducted { get; set; }

        // Most recent billing date (can be null)
        public DateOnly? LastBillingDate { get; set; }
    }
}
