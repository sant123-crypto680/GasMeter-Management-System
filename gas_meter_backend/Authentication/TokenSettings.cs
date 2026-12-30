
namespace gas_meter_backend.Authentication
{
    public class TokenSettings
    {
        public string SecretKey { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int ExpiryInMinutes { get; set; }
    }
}
