
using gas_meter_backend.Models.Reports;
using gas_meter_backend.Repositories.Interfaces;
using gas_meter_backend.Services.Interfaces;

namespace gas_meter_backend.Services
{
    public class ReportsService : IReportsService
    {
        private readonly IReportsRepository _reportsRepository;

        public ReportsService(IReportsRepository reportsRepository)
        {
            _reportsRepository = reportsRepository;
        }

        // Get daily consumption report.
        public async Task<List<DailyConsumptionReport>>
            GetDailyConsumptionReportAsync(DateOnly selectedMonth)
        {
            return await _reportsRepository
                .GetDailyConsumptionReportAsync(selectedMonth);
        }

        // Get monthly consumption summary.
        public async Task<List<MonthlyConsumptionReport>>
            GetMonthlyConsumptionSummaryAsync(DateOnly selectedMonth)
        {
            return await _reportsRepository
                .GetMonthlyConsumptionSummaryAsync(selectedMonth);
        }
    }
}
