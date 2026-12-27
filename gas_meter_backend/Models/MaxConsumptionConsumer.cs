namespace gas_meter_backend.Models
{
    // Represents a consumer who recorded the maximum gas consumption on a selected date.
    public class MaxConsumptionConsumer
    {
        public long ConsumerId { get; set; }

        public string ConsumerName { get; set; } = string.Empty;

        public string Msn { get; set; } = string.Empty;

        public decimal ConsumptionScm { get; set; }
    }
}