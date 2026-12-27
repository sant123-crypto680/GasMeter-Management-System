namespace gas_meter_backend.Models
{
    // Represents the result of a successful prepaid account recharge.
    public class ConsumerRechargeResult
    {
        public long TransactionId { get; set; }

        public long ConsumerId { get; set; }

        public decimal RechargeAmount { get; set; }

        public decimal BalanceAfter { get; set; }

        public DateTime TransactionTime { get; set; }
    }
}