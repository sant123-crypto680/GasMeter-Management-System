namespace gas_meter_frontend.Models
{
    // Represents one consumer in the consumers list.
    public class ConsumerListItem
    {
        public long ConsumerId { get; set; }

        public string ConsumerName { get; set; } = string.Empty;

        public string? MobileNumber { get; set; }

        public string? Email { get; set; }

        public string? Msn { get; set; }

        public decimal? CurrentBalance { get; set; }
    }
}