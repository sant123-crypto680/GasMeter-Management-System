
namespace gas_meter_frontend.Models.Reports
{
    public class DailyConsumptionReport
    {
        public long? ConsumerId { get; set; }

        public string? ConsumerName { get; set; }

        public string? Msn { get; set; }

        public decimal PreviousMonthConsumption { get; set; }

        public string? CurrentMonthReading { get; set; }

        // Stores day-wise consumption.
        // Example: "01-Nov" = 5.000
        public Dictionary<string, decimal> DailyConsumption { get; set; }
            = new();

        public decimal TotalScm { get; set; }

        public int SortOrder { get; set; }

        // Identifies the Daily Total row.
        public bool IsTotalRow =>
            ConsumerId == null && ConsumerName == "Daily Total";
    }
}
