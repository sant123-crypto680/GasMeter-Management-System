namespace gas_meter_backend.Models
{
    public class ConsumerListResult
    {
        public long TotalRecords { get; set; }

        public IEnumerable<ConsumerList> Data { get; set; }
            = new List<ConsumerList>();
    }
}