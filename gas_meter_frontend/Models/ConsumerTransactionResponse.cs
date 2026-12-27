namespace gas_meter_frontend.Models
{
    // Holds the paginated transaction history returned by the API.
    public class ConsumerTransactionResponse
    {
        public long TotalRecords { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public List<ConsumerTransactionItem> Data { get; set; } = new();
    }
}