using System.Net.Http.Json;
using System.Text.Json;
using gas_meter_frontend.Models;

namespace gas_meter_frontend.Services
{
    public class ConsumerDetailsApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ConsumerDetailsApiService(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Fetches complete details for one consumer.
        public async Task<ConsumerDetails> GetConsumerDetailsAsync(
            long consumerId)
        {
            if (consumerId <= 0)
            {
                throw new ArgumentException("Invalid consumer ID.");
            }

            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string url = $"api/dashboard/consumer-details/{consumerId}";

            using var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody =
                    await response.Content.ReadAsStringAsync();

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Consumer details were not found.");
                }

                throw new Exception(
                    $"API Error: {(int)response.StatusCode} - {errorBody}");
            }

            var details = await response.Content.ReadFromJsonAsync
                <ConsumerDetails>(
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return details
                ?? throw new Exception(
                    "Consumer details API returned empty data.");
        }
    }
}