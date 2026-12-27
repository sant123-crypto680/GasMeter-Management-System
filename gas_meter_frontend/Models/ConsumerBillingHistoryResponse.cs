namespace gas_meter_frontend.Models
{
    // Holds the paginated billing history response.
    public class ConsumerBillingHistoryResponse
    {
        public long ConsumerId { get; set; }

        public long TotalRecords { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public List<ConsumerBillingHistory> Data { get; set; } = new();
    }
}