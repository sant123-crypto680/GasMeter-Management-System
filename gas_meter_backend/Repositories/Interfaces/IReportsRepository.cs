
using gas_meter_backend.Models.Reports;

namespace gas_meter_backend.Repositories.Interfaces
{
    public interface IReportsRepository
    {
        // Fetch consumer-wise daily consumption report.
        Task<List<DailyConsumptionReport>> GetDailyConsumptionReportAsync(
            DateOnly selectedMonth
        );

        // Fetch consumer-wise monthly consumption summary.
        Task<List<MonthlyConsumptionReport>> GetMonthlyConsumptionSummaryAsync(
            DateOnly selectedMonth
        );
    }
}
