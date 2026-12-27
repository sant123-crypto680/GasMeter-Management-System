namespace gas_meter_frontend.Models
{
    // Represents one billing record for a consumer.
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