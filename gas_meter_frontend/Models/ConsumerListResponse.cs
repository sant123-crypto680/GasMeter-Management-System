namespace gas_meter_frontend.Models
{
    // Holds the paginated response received from the backend.
    public class ConsumerListResponse
    {
        public long TotalRecords { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public List<ConsumerListItem> Data { get; set; } = new();
    }
}