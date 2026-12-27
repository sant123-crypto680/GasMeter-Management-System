namespace gas_meter_backend.Models
{
    public class ConsumerMonthlyReport
    {
        public DateOnly BillingMonth { get; set; }

        public decimal TotalConsumption { get; set; }

        public decimal TotalCost { get; set; }

        public decimal AverageDailyConsumption { get; set; }

        public long TotalBillingDays { get; set; }
    }
}