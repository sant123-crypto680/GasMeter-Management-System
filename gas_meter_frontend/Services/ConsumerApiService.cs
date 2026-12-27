using System.Text.Json;
using gas_meter_frontend.Models;

namespace gas_meter_frontend.Services
{
    public class ConsumerApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ConsumerApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Gets consumers with search and pagination.
        public async Task<ConsumerListResponse> GetConsumersAsync(
            string? search,
            int page,
            int pageSize)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string searchValue =
                Uri.EscapeDataString(search?.Trim() ?? "");

            string url =
                $"api/dashboard/consumers?search={searchValue}&page={page}&pageSize={pageSize}";

            using var response = await client.GetAsync(url);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"API Error: {(int)response.StatusCode} - {responseBody}");
            }

            var result = JsonSerializer.Deserialize<ConsumerListResponse>(
                responseBody,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return result
                ?? throw new Exception("Consumer API returned empty data.");
        }

        // Gets billing history for one consumer with date filters and pagination.
        public async Task<ConsumerBillingHistoryResponse>
            GetConsumerBillingHistoryAsync(
                long consumerId,
                DateOnly? fromDate,
                DateOnly? toDate,
                int page,
                int pageSize)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string url =
                $"api/dashboard/consumer-billing-history/{consumerId}" +
                $"?page={page}&pageSize={pageSize}";

            if (fromDate.HasValue)
            {
                url += $"&fromDate={fromDate.Value:yyyy-MM-dd}";
            }

            if (toDate.HasValue)
            {
                url += $"&toDate={toDate.Value:yyyy-MM-dd}";
            }

            using var response = await client.GetAsync(url);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"API Error: {(int)response.StatusCode} - {responseBody}");
            }

            var result =
                JsonSerializer.Deserialize<ConsumerBillingHistoryResponse>(
                    responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result
                ?? throw new Exception(
                    "Billing history API returned empty data.");
        }

        // Gets recharge and consumption transactions for one consumer.
        public async Task<ConsumerTransactionResponse>
            GetConsumerTransactionsAsync(
                long consumerId,
                string? transactionType,
                DateOnly? fromDate,
                DateOnly? toDate,
                int page,
                int pageSize)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string url =
                $"api/dashboard/consumer-transactions/{consumerId}" +
                $"?page={page}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(transactionType))
            {
                url += $"&transactionType={Uri.EscapeDataString(transactionType)}";
            }

            if (fromDate.HasValue)
            {
                url += $"&fromDate={fromDate.Value:yyyy-MM-dd}";
            }

            if (toDate.HasValue)
            {
                url += $"&toDate={toDate.Value:yyyy-MM-dd}";
            }

            using var response = await client.GetAsync(url);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"API Error: {(int)response.StatusCode} - {responseBody}");
            }

            var result =
                JsonSerializer.Deserialize<ConsumerTransactionResponse>(
                    responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result
                ?? throw new Exception(
                    "Consumer transactions API returned empty data.");
        }
    }
}