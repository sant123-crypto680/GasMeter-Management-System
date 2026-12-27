
using gas_meter_backend.Models.Reports;

namespace gas_meter_backend.Services.Interfaces
{
    public interface IReportsService
    {
        // Get daily consumption report.
        Task<List<DailyConsumptionReport>> GetDailyConsumptionReportAsync(
            DateOnly selectedMonth
        );

        // Get monthly consumption summary.
        Task<List<MonthlyConsumptionReport>> GetMonthlyConsumptionSummaryAsync(
            DateOnly selectedMonth
        );
    }
}
