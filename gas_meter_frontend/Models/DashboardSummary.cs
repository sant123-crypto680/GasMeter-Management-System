
namespace gas_meter_frontend.Models
{
    // Stores the admin dashboard summary received from the API.
    public class DashboardSummary
    {
        public long TotalConsumers { get; set; }

        public long TotalMeters { get; set; }

        public long ActiveMeters { get; set; }

        public decimal TotalBilledConsumptionScm { get; set; }

        public decimal TotalBilledAmount { get; set; }

        public decimal TotalRechargeAmount { get; set; }

        public decimal TotalCurrentBalance { get; set; }

        public decimal AverageDailyConsumptionScm { get; set; }

        public long LowBalanceConsumers { get; set; }
    }
}
