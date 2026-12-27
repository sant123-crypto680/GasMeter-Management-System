
namespace gas_meter_backend.Models
{
    public class ConsumerTransactionResult
    {
        public long TotalRecords { get; set; }

        public IEnumerable<ConsumerTransaction> Data { get; set; }
            = new List<ConsumerTransaction>();
    }
}
