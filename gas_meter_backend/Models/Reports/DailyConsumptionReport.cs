
namespace gas_meter_backend.Models.Reports
{
    public class DailyConsumptionReport
    {
        // Consumer ID. Null for the Daily Total row.
        public long? ConsumerId { get; set; }

        // Consumer name or "Daily Total".
        public string ConsumerName { get; set; } = string.Empty;

        // Meter serial number.
        // Null for the Daily Total row.
        public string? Msn { get; set; }

        // Total consumption of the previous calendar month.
        public decimal PreviousMonthConsumption { get; set; }

        // Selected month label, e.g. Nov-2026.
        public string CurrentMonthReading { get; set; } = string.Empty;

        // Dynamic daily consumption.
        // Example: { "01-Nov": 5.000, "02-Nov": 7.000 }
        public Dictionary<string, decimal> DailyConsumption { get; set; }
            = new();

        // Total consumption for the selected month.
        public decimal TotalScm { get; set; }

        // 1 = Consumer row, 2 = Daily Total row.
        public int SortOrder { get; set; }

        // Helps the frontend identify the final total row.
        public bool IsTotalRow => SortOrder == 2;
    }
}
