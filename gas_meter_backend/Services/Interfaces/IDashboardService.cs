using gas_meter_backend.Models;

namespace gas_meter_backend.Services.Interfaces
{
    public interface IDashboardService
    {
        // Gets admin dashboard summary for a selected date range.
        Task<DashboardSummary?> GetAdminDashboardSummary(
            DateOnly fromDate,
            DateOnly toDate
        );

        // Gets dashboard information for one consumer.
        Task<ConsumerDashboard?> GetConsumerDashboard(long consumerId);

        // Gets daily consumption chart data for the selected date range.
        Task<IEnumerable<DailyConsumptionChart>> GetDailyConsumptionChartAsync(
            DateOnly fromDate,
            DateOnly toDate
        );

        // Gets consumers with the highest consumption on a selected date.
        Task<IEnumerable<MaxConsumptionConsumer>> GetMaxConsumptionConsumersAsync(
            DateOnly consumptionDate
        );

        // Validates filters and retrieves the paginated monthly consumption report.
        Task<MonthlyConsumptionReportResult> GetMonthlyConsumptionReportAsync(
            int month,
            int year,
            long? consumerId,
            string? msn,
            string? search,
            int page,
            int pageSize
        );
    }
}