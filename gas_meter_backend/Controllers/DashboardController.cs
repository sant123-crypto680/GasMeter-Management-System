using gas_meter_backend.Models;
using gas_meter_backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace gas_meter_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly IConsumerService _consumerService;

        public DashboardController(
            IDashboardService dashboardService,
            IConsumerService consumerService)
        {
            _dashboardService = dashboardService;
            _consumerService = consumerService;
        }

        // Admin dashboard summary
        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminDashboardSummary(
            [FromQuery] DateOnly fromDate,
            [FromQuery] DateOnly toDate)
        {
            var result = await _dashboardService
                .GetAdminDashboardSummary(fromDate, toDate);

            return Ok(result);
        }

        // Individual consumer dashboard
        [HttpGet("consumer/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerDashboard(
            long consumerId)
        {
            var result = await _dashboardService
                .GetConsumerDashboard(consumerId);

            return Ok(result);
        }

        // Daily consumption chart
        [HttpGet("daily-consumption")]
        public async Task<IActionResult> GetDailyConsumptionChart(
            [FromQuery] DateOnly fromDate,
            [FromQuery] DateOnly toDate)
        {
            var result = await _dashboardService
                .GetDailyConsumptionChartAsync(fromDate, toDate);

            return Ok(result);
        }

        // Consumer list with search and pagination
        [HttpGet("consumers")]
        public async Task<IActionResult> GetConsumers(
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _consumerService.GetConsumersAsync(
                search,
                page,
                pageSize
            );

            return Ok(new
            {
                totalRecords = result.TotalRecords,
                page = page,
                pageSize = pageSize,
                data = result.Data
            });
        }

        // Complete consumer details
        [HttpGet("consumer-details/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerDetails(
            long consumerId)
        {
            var result = await _consumerService
                .GetConsumerDetailsAsync(consumerId);

            return Ok(result);
        }

        // Consumer billing history
        [HttpGet("consumer-billing-history/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerBillingHistory(
            long consumerId,
            [FromQuery] DateOnly? fromDate = null,
            [FromQuery] DateOnly? toDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _consumerService
                .GetConsumerBillingHistoryAsync(
                    consumerId,
                    fromDate,
                    toDate,
                    page,
                    pageSize
                );

            return Ok(new
            {
                consumerId = consumerId,
                totalRecords = result.TotalRecords,
                page = page,
                pageSize = pageSize,
                data = result.Data
            });
        }

        // Consumer transactions with filters and pagination
        [HttpGet("consumer-transactions/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerTransactions(
            long consumerId,
            [FromQuery] string? transactionType = null,
            [FromQuery] DateOnly? fromDate = null,
            [FromQuery] DateOnly? toDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _consumerService.GetConsumerTransactionsAsync(
                consumerId,
                transactionType,
                fromDate,
                toDate,
                page,
                pageSize
            );

            return Ok(new
            {
                totalRecords = result.TotalRecords,
                page,
                pageSize,
                data = result.Data
            });
        }

        // Consumer balance
        [HttpGet("consumer-balance/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerBalance(long consumerId)
        {
            var result = await _consumerService.GetConsumerBalanceAsync(
                consumerId
            );

            return Ok(result);
        }

        // Consumer monthly report
        [HttpGet("consumer-monthly-report/{consumerId:long}")]
        public async Task<IActionResult> GetConsumerMonthlyReport(
            long consumerId,
            [FromQuery] DateOnly? fromDate = null,
            [FromQuery] DateOnly? toDate = null)
        {
            var result =
                await _consumerService.GetConsumerMonthlyReportAsync(
                    consumerId,
                    fromDate,
                    toDate
                );

            return Ok(new
            {
                consumerId,
                fromDate,
                toDate,
                totalMonths = result.Count(),
                data = result
            });
        }

        // Receives a recharge request and returns the updated prepaid account details.
        [HttpPost("consumer-recharge")]
        public async Task<IActionResult> RechargeConsumer(
            [FromBody] ConsumerRechargeRequest request)
        {
            var result = await _consumerService.RechargeConsumerAsync(
                request.ConsumerId,
                request.RechargeAmount
            );

            return Ok(new
            {
                message = "Consumer recharged successfully.",
                data = result
            });
        }

        // Returns all consumers who recorded the highest gas consumption on a selected date.
        [HttpGet("admin-max-consumption")]
        public async Task<IActionResult> GetMaxConsumptionConsumers(
            [FromQuery] DateOnly consumptionDate)
        {
            var result =
                await _dashboardService.GetMaxConsumptionConsumersAsync(
                    consumptionDate
                );

            return Ok(new
            {
                consumptionDate,
                totalConsumers = result.Count(),
                data = result
            });
        }

        // Returns a filtered and paginated monthly consumption report for all consumers.
        [HttpGet("admin-monthly-consumption-report")]
        public async Task<IActionResult> GetAdminMonthlyConsumptionReport(
            [FromQuery] int month,
            [FromQuery] int year,
            [FromQuery] long? consumerId = null,
            [FromQuery] string? msn = null,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result =
                await _dashboardService.GetMonthlyConsumptionReportAsync(
                    month,
                    year,
                    consumerId,
                    msn,
                    search,
                    page,
                    pageSize
                );

            return Ok(new
            {
                month,
                year,
                totalRecords = result.TotalRecords,
                page = result.Page,
                pageSize = result.PageSize,
                totalPages = result.TotalPages,
                data = result.Data
            });
        }
    }
}
