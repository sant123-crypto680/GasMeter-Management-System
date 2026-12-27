
namespace gas_meter_backend.Models
{
    // Stores all admin dashboard summary values
    public class DashboardSummary
    {
        // Total registered consumers
        public long TotalConsumers { get; set; }

        // Total gas meters
        public long TotalMeters { get; set; }

        // Total active meters
        public long ActiveMeters { get; set; }

        // Total gas consumption billed in SCM
        public decimal TotalBilledConsumptionScm { get; set; }

        // Total billed amount
        public decimal TotalBilledAmount { get; set; }

        // Total recharge amount
        public decimal TotalRechargeAmount { get; set; }

        // Total available prepaid balance
        public decimal TotalCurrentBalance { get; set; }

        // Average daily gas consumption
        public decimal AverageDailyConsumptionScm { get; set; }

        // Number of consumers with low balance
        public long LowBalanceConsumers { get; set; }
    }
}
