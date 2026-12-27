namespace gas_meter_backend.Models
{
    // Stores consumer, meter, account and day-wise monthly consumption details.
    public class MonthlyConsumptionReport
    {
        public long ConsumerId { get; set; }
        public string ConsumerName { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }

        public long? MeterId { get; set; }
        public string? Msn { get; set; }
        public string? MeterType { get; set; }
        public string? MeterStatus { get; set; }
        public DateOnly? InstallationDate { get; set; }

        public long? AccountId { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? CurrentBalance { get; set; }

        public Dictionary<string, decimal> DailyConsumption { get; set; }
            = new();

        public decimal TotalConsumption { get; set; }
        public decimal AverageDailyConsumption { get; set; }
        public decimal TotalBillingAmount { get; set; }
        public long TotalBillingDays { get; set; }
    }
}