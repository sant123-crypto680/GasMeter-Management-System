namespace gas_meter_backend.Models
{
    public class ConsumerBalance
    {
        public long ConsumerId { get; set; }

        public long AccountId { get; set; }

        public decimal OpeningBalance { get; set; }

        public decimal CurrentBalance { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}