
namespace gas_meter_backend.Models.Reports
{
    public class MonthlyConsumptionReport
    {
        // Consumer ID. Null for the Grand Total row.
        public long? ConsumerId { get; set; }

        // Consumer name or "Grand Total".
        public string ConsumerName { get; set; } = string.Empty;

        // Meter serial number.
        public string? Msn { get; set; }

        // Previous calendar month's total consumption.
        public decimal PreviousMonthConsumption { get; set; }

        // Selected month's total consumption.
        public decimal CurrentMonthConsumption { get; set; }

        // Total billing cost for the selected month.
        public decimal CurrentMonthCost { get; set; }

        // 1 = Consumer row, 2 = Grand Total row.
        public int SortOrder { get; set; }

        // Helps the frontend identify the final total row.
        public bool IsTotalRow => SortOrder == 2;
    }
}
