
namespace gas_meter_backend.Models
{
    public class ConsumerDetails
    {
        // Consumer Information
        public long ConsumerId { get; set; }
        public string ConsumerName { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }

        // Meter Information
        public long? MeterId { get; set; }
        public string? Msn { get; set; }
        public string? MeterType { get; set; }
        public string? MeterStatus { get; set; }
        public DateOnly? InstallationDate { get; set; }
        public DateOnly? MappingValidFrom { get; set; }

        // Prepaid Account Information
        public long? AccountId { get; set; }
        public decimal? OpeningBalance { get; set; }
        public decimal? CurrentBalance { get; set; }
        public DateTime? AccountUpdatedAt { get; set; }
    }
}
