namespace gas_meter_backend.Models
{
    // Stores monthly report records along with pagination information.
    public class MonthlyConsumptionReportResult
    {
        public long TotalRecords { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        public List<MonthlyConsumptionReport> Data { get; set; }
            = new();
    }
}