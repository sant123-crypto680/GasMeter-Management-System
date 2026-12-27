using gas_meter_backend.Models;

namespace gas_meter_backend.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        // Gets admin dashboard summary for a selected date range.
        Task<DashboardSummary?> GetAdminDashboardSummary(
            DateOnly fromDate,
            DateOnly toDate
        );

        // Gets dashboard information for one consumer.
        Task<ConsumerDashboard?> GetConsumerDashboard(long consumerId);

        // Gets daily consumption and energy cost for the selected date range.
        Task<IEnumerable<DailyConsumptionChart>> GetDailyConsumptionChartAsync(
            DateOnly fromDate,
            DateOnly toDate
        );

        // Retrieves consumers with the highest gas consumption for a selected date.
        Task<IEnumerable<MaxConsumptionConsumer>> GetMaxConsumptionConsumersAsync(
            DateOnly consumptionDate
        );

        // Retrieves the paginated monthly consumption report for all matching consumers.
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