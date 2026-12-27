
namespace gas_meter_backend.Models
{
    // Represents one consumer in the paginated consumer list.
    public class ConsumerList
    {

        public long ConsumerId { get; set; }

        public string ConsumerName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Msn { get; set; } = string.Empty;

        public decimal CurrentBalance { get; set; }
    }
}
