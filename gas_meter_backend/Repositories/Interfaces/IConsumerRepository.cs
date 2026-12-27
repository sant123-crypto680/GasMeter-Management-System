
using gas_meter_backend.Models;

namespace gas_meter_backend.Repositories.Interfaces
{
    public interface IConsumerRepository
    {
        // Get paginated and searchable consumer list
        Task<ConsumerListResult> GetConsumersAsync(
            string? search,
            int page,
            int pageSize
        );

        // Get complete details of one consumer
        Task<ConsumerDetails?> GetConsumerDetailsAsync(
            long consumerId
        );

        // Get billing history of one consumer
        Task<ConsumerBillingHistoryResult> GetConsumerBillingHistoryAsync(
            long consumerId,
            DateOnly? fromDate,
            DateOnly? toDate,
            int page,
            int pageSize
        );

        Task<ConsumerTransactionResult> GetConsumerTransactionsAsync(
            long consumerId,
            string? transactionType,
            DateOnly? fromDate,
            DateOnly? toDate,
            int page,
            int pageSize
        );

        Task<ConsumerBalance?> GetConsumerBalanceAsync(long consumerId);

        Task<IEnumerable<ConsumerMonthlyReport>> GetConsumerMonthlyReportAsync(
            long consumerId,
            DateOnly? fromDate,
            DateOnly? toDate
        );

        // Executes the recharge operation and returns the updated transaction details.
        Task<ConsumerRechargeResult?> RechargeConsumerAsync(
            long consumerId,
            decimal rechargeAmount
        );
    }
}
