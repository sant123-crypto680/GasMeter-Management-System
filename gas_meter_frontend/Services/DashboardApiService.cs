
using System.Net.Http.Json;
using System.Text.Json;
using gas_meter_frontend.Models;

namespace gas_meter_frontend.Services
{
    public class DashboardApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Calls the backend admin dashboard API for the selected date range.
        public async Task<DashboardSummary> GetAdminDashboardSummaryAsync(
            DateOnly fromDate,
            DateOnly toDate)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            // Build the API URL using the selected dates.
            string url =
                $"api/dashboard/admin?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";

            // Send GET request to backend.
            using var response = await client.GetAsync(url);

            // Read the response body.
            string responseBody =
                await response.Content.ReadAsStringAsync();

            // Handle unsuccessful API responses.
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"API Error: {(int)response.StatusCode} - {responseBody}");
            }

            // Convert JSON response into DashboardSummary model.
            var dashboard = JsonSerializer.Deserialize<DashboardSummary>(
                responseBody,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return dashboard
                ?? throw new Exception("Dashboard API returned empty data.");
        }
    }
}
