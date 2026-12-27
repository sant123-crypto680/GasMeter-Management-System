
using Microsoft.AspNetCore.Mvc;
using gas_meter_backend.Services.Interfaces;

namespace gas_meter_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        // ==========================================
        // 1. DAILY CONSUMPTION REPORT
        // GET: api/reports/daily-consumption?month=2026-11-01
        // ==========================================
        [HttpGet("daily-consumption")]
        public async Task<IActionResult> GetDailyConsumptionReport(
            [FromQuery] DateOnly month)
        {
            var result = await _reportsService
                .GetDailyConsumptionReportAsync(month);

            return Ok(result);
        }

        // ==========================================
        // 2. MONTHLY CONSUMPTION SUMMARY
        // GET: api/reports/monthly-summary?month=2026-11-01
        // ==========================================
        [HttpGet("monthly-summary")]
        public async Task<IActionResult> GetMonthlyConsumptionSummary(
            [FromQuery] DateOnly month)
        {
            var result = await _reportsService
                .GetMonthlyConsumptionSummaryAsync(month);

            return Ok(result);
        }
    }
}
