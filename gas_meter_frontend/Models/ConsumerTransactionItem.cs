namespace gas_meter_frontend.Models
{
    // Represents one recharge or consumption transaction.
    public class ConsumerTransactionItem
    {
        public long TransactionId { get; set; }

        public long ConsumerId { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public decimal BalanceAfter { get; set; }

        public DateTime TransactionTime { get; set; }
    }
}