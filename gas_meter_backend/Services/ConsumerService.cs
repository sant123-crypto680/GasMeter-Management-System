using gas_meter_backend.Exceptions;
using gas_meter_backend.Models;
using gas_meter_backend.Repositories.Interfaces;
using gas_meter_backend.Services.Interfaces;

namespace gas_meter_backend.Services
{
    public class ConsumerService : IConsumerService
    {
        private readonly IConsumerRepository _consumerRepository;

        public ConsumerService(IConsumerRepository consumerRepository)
        {
            _consumerRepository = consumerRepository;
        }

        // Get paginated and searchable consumer list
        public async Task<ConsumerListResult> GetConsumersAsync(
            string? search,
            int page,
            int pageSize)
        {
            ValidatePagination(page, pageSize);

            return await _consumerRepository.GetConsumersAsync(
                search,
                page,
                pageSize
            );
        }

        // Get complete details of one consumer
        public async Task<ConsumerDetails?> GetConsumerDetailsAsync(
            long consumerId)
        {
            if (consumerId <= 0)
            {
                throw new BadRequestException(
                    "Consumer ID must be greater than zero.");
            }

            var result = await _consumerRepository.GetConsumerDetailsAsync(
                consumerId
            );

            if (result == null)
            {
                throw new NotFoundException(
                    "Consumer details not found.");
            }

            return result;
        }

        // Get billing history of one consumer
        public async Task<ConsumerBillingHistoryResult>
            GetConsumerBillingHistoryAsync(
                long consumerId,
                DateOnly? fromDate,
                DateOnly? toDate,
                int page,
                int pageSize)
        {
            if (consumerId <= 0)
            {
                throw new BadRequestException(
                    "Consumer ID must be greater than zero.");
            }

            ValidatePagination(page, pageSize);

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                throw new BadRequestException(
                    "From date cannot be greater than To date.");
            }

            return await _consumerRepository.GetConsumerBillingHistoryAsync(
                consumerId,
                fromDate,
                toDate,
                page,
                pageSize
            );
        }

        // Common pagination validation
        private static void ValidatePagination(int page, int pageSize)
        {
            if (page < 1)
            {
                throw new BadRequestException(
                    "Page must be greater than zero.");
            }

            if (pageSize < 1 || pageSize > 100)
            {
                throw new BadRequestException(
                    "Page size must be between 1 and 100.");
            }
        }

        public async Task<ConsumerTransactionResult> GetConsumerTransactionsAsync(
                long consumerId,
                string? transactionType,
                DateOnly? fromDate,
                DateOnly? toDate,
                int page,
                int pageSize)
        {
            // Validate consumer ID.
            if (consumerId <= 0)
            {
                throw new BadRequestException("Invalid consumer ID.");
            }

            // Validate pagination.
            ValidatePagination(page, pageSize);

            // Validate date range.
            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                throw new BadRequestException(
                    "From date cannot be greater than To date."
                );
            }

            // Get transaction history from repository.
            return await _consumerRepository.GetConsumerTransactionsAsync(
                consumerId,
                transactionType,
                fromDate,
                toDate,
                page,
                pageSize
            );
        }

        public async Task<ConsumerBalance?> GetConsumerBalanceAsync(long consumerId)
        {
            if (consumerId <= 0)
            {
                throw new BadRequestException(
                    "Consumer ID must be greater than zero."
                );
            }

            var result = await _consumerRepository.GetConsumerBalanceAsync(
                consumerId
            );

            if (result == null)
            {
                throw new NotFoundException(
                    "Prepaid account not found for this consumer."
                );
            }

            return result;
        }

        public async Task<IEnumerable<ConsumerMonthlyReport>> GetConsumerMonthlyReportAsync(
                long consumerId,
                DateOnly? fromDate,
                DateOnly? toDate)
        {
            if (consumerId <= 0)
            {
                throw new BadRequestException(
                    "Consumer ID must be greater than zero."
                );
            }

            if (fromDate.HasValue &&
                toDate.HasValue &&
                fromDate.Value > toDate.Value)
            {
                throw new BadRequestException(
                    "From date cannot be greater than to date."
                );
            }

            return await _consumerRepository.GetConsumerMonthlyReportAsync(
                consumerId,
                fromDate,
                toDate
            );
        }

        // Validates the consumer ID and recharge amount before performing a recharge.
        public async Task<ConsumerRechargeResult?> RechargeConsumerAsync(
            long consumerId,
            decimal rechargeAmount)
        {
            if (consumerId <= 0)
            {
                throw new BadRequestException(
                    "Consumer ID must be greater than zero."
                );
            }

            if (rechargeAmount <= 0)
            {
                throw new BadRequestException(
                    "Recharge amount must be greater than zero."
                );
            }

            if (decimal.Round(rechargeAmount, 2) != rechargeAmount)
            {
                throw new BadRequestException(
                    "Recharge amount cannot have more than two decimal places."
                );
            }

            var result = await _consumerRepository.RechargeConsumerAsync(
                consumerId,
                rechargeAmount
            );

            if (result == null)
            {
                throw new NotFoundException(
                    "Prepaid account not found for this consumer."
                );
            }

            return result;
        }
    }
}
