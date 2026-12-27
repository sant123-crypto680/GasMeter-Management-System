
namespace gas_meter_frontend.Models.Reports
{
    public class MonthlyConsumptionReport
    {
        public long? ConsumerId { get; set; }

        public string? ConsumerName { get; set; }

        public string? Msn { get; set; }

        public decimal PreviousMonthConsumption { get; set; }

        public decimal CurrentMonthConsumption { get; set; }

        public decimal CurrentMonthCost { get; set; }

        public int SortOrder { get; set; }

        // Identifies the Grand Total row.
        public bool IsTotalRow => SortOrder == 2;
    }
}
