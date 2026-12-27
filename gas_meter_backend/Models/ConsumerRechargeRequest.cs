namespace gas_meter_backend.Models
{
    // Represents the consumer ID and amount submitted for a recharge.
    public class ConsumerRechargeRequest
    {
        public long ConsumerId { get; set; }

        public decimal RechargeAmount { get; set; }
    }
}