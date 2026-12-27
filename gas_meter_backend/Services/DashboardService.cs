using gas_meter_backend.Exceptions;
using gas_meter_backend.Models;
using gas_meter_backend.Repositories.Interfaces;
using gas_meter_backend.Services.Interfaces;

namespace gas_meter_backend.Services
{
    // Handles business logic and validation for dashboard and report operations.
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        // Receives the dashboard repository through dependency injection.
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        // Gets admin dashboard summary.
        public async Task<DashboardSummary?> GetAdminDashboardSummary(
            DateOnly fromDate,
            DateOnly toDate)
        {
            if (fromDate > toDate)
                throw new BadRequestException(
                    "From date cannot be greater than To date.");

            return await _dashboardRepository.GetAdminDashboardSummary(
                fromDate, toDate);
        }

        // Gets dashboard information for one consumer.
        public async Task<ConsumerDashboard?> GetConsumerDashboard(
            long consumerId)
        {
            if (consumerId <= 0)
                throw new BadRequestException(
                    "Consumer ID must be greater than zero.");

            var result = await _dashboardRepository.GetConsumerDashboard(
                consumerId);

            if (result == null)
                throw new NotFoundException(
                    "Consumer dashboard data not found.");

            return result;
        }

        // Gets daily consumption chart data.
        public async Task<IEnumerable<DailyConsumptionChart>>
            GetDailyConsumptionChartAsync(
                DateOnly fromDate,
                DateOnly toDate)
        {
            if (fromDate > toDate)
                throw new BadRequestException(
                    "From date cannot be greater than To date.");

            return await _dashboardRepository.GetDailyConsumptionChartAsync(
                fromDate, toDate);
        }

        // Validates the date and retrieves maximum-consumption consumers.
        public async Task<IEnumerable<MaxConsumptionConsumer>>
            GetMaxConsumptionConsumersAsync(DateOnly consumptionDate)
        {
            if (consumptionDate == default)
                throw new BadRequestException(
                    "Consumption date is required.");

            return await _dashboardRepository.GetMaxConsumptionConsumersAsync(
                consumptionDate);
        }

        // Validates monthly report filters before requesting report data.
        public async Task<MonthlyConsumptionReportResult>
            GetMonthlyConsumptionReportAsync(
                int month,
                int year,
                long? consumerId,
                string? msn,
                string? search,
                int page,
                int pageSize)
        {
            if (month < 1 || month > 12)
                throw new BadRequestException(
                    "Month must be between 1 and 12.");

            if (year < 1 || year > 9999)
                throw new BadRequestException(
                    "A valid year is required.");

            if (consumerId.HasValue && consumerId.Value <= 0)
                throw new BadRequestException(
                    "Consumer ID must be greater than zero.");

            if (page < 1)
                throw new BadRequestException(
                    "Page must be greater than zero.");

            if (pageSize < 1 || pageSize > 100)
                throw new BadRequestException(
                    "Page size must be between 1 and 100.");

            return await _dashboardRepository.GetMonthlyConsumptionReportAsync(
                month,
                year,
                consumerId,
                msn,
                search,
                page,
                pageSize
            );
        }
    }
}