
using System.Net.Http.Json;
using gas_meter_frontend.Models.Reports;

namespace gas_meter_frontend.Services
{
    public class ReportsApiService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ReportsApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Fetch daily consumption report.
        public async Task<List<DailyConsumptionReport>>
            GetDailyConsumptionReportAsync(DateOnly month)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string url = $"api/reports/daily-consumption?month={month:yyyy-MM-dd}";

            var response =
                await client.GetFromJsonAsync<List<DailyConsumptionReport>>(url);

            return response ?? new List<DailyConsumptionReport>();
        }

        // Fetch monthly consumption summary.
        public async Task<List<MonthlyConsumptionReport>>
            GetMonthlyConsumptionSummaryAsync(DateOnly month)
        {
            var client = _httpClientFactory.CreateClient("GasMeterAPI");

            string url = $"api/reports/monthly-summary?month={month:yyyy-MM-dd}";

            var response =
                await client.GetFromJsonAsync<List<MonthlyConsumptionReport>>(url);

            return response ?? new List<MonthlyConsumptionReport>();
        }
    }
}
