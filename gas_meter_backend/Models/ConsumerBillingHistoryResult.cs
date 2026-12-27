
namespace gas_meter_backend.Models
{
    public class ConsumerBillingHistoryResult
    {
        public long TotalRecords { get; set; }

        public IEnumerable<ConsumerBillingHistory> Data { get; set; }
            = new List<ConsumerBillingHistory>();
    }
}
