
namespace gas_meter_backend.Models
{
    public class ConsumerBillingHistory
    {
        public long BillingId { get; set; }

        public DateOnly BillingDate { get; set; }

        public long MeterId { get; set; }

        public decimal ConsumptionScm { get; set; }

        public decimal AppliedRate { get; set; }

        public decimal EnergyCost { get; set; }
    }
}
