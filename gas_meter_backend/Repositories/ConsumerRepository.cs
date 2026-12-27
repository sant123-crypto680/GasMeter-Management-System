
using Npgsql;
using gas_meter_backend.Data;
using gas_meter_backend.Models;
using gas_meter_backend.Repositories.Interfaces;

namespace gas_meter_backend.Repositories
{
    public class ConsumerRepository : IConsumerRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ConsumerRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Get paginated and searchable consumer list
        public async Task<ConsumerListResult> GetConsumersAsync(
            string? search,
            int page,
            int pageSize)
        {
            string query = @"
                SELECT *
                FROM master.fn_get_consumers(
                    @p_search,
                    @p_page,
                    @p_page_size
                );";

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "p_search",
                (object?)search ?? DBNull.Value
            );

            command.Parameters.AddWithValue("p_page", page);
            command.Parameters.AddWithValue("p_page_size", pageSize);

            await using var reader = await command.ExecuteReaderAsync();

            var result = new ConsumerListResult();
            var consumers = new List<ConsumerList>();

            while (await reader.ReadAsync())
            {
                if (consumers.Count == 0)
                {
                    result.TotalRecords =
                        reader.GetInt64(reader.GetOrdinal("total_count"));
                }

                var consumer = new ConsumerList
                {
                    ConsumerId = reader.GetInt64(
                        reader.GetOrdinal("consumer_id")),

                    ConsumerName = reader.GetString(
                        reader.GetOrdinal("consumer_name")),

                    MobileNumber = reader.GetString(
                        reader.GetOrdinal("mobile_number")),

                    Email = reader.IsDBNull(reader.GetOrdinal("email"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("email")),

                    Msn = reader.GetString(
                        reader.GetOrdinal("msn")),

                    CurrentBalance = reader.GetDecimal(
                        reader.GetOrdinal("current_balance"))
                };

                consumers.Add(consumer);
            }

            result.Data = consumers;

            return result;
        }

        // Get complete details of one consumer
        public async Task<ConsumerDetails?> GetConsumerDetailsAsync(
            long consumerId)
        {
            string query = @"
                SELECT *
                FROM master.fn_get_consumer_details(@p_consumer_id);";

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "p_consumer_id",
                consumerId
            );

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            var consumer = new ConsumerDetails
            {
                ConsumerId = reader.GetInt64(
                    reader.GetOrdinal("consumer_id")),

                ConsumerName = reader.GetString(
                    reader.GetOrdinal("consumer_name")),

                MobileNumber = reader.IsDBNull(
                    reader.GetOrdinal("mobile_number"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("mobile_number")),

                Email = reader.IsDBNull(reader.GetOrdinal("email"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("email")),

                Address = reader.IsDBNull(reader.GetOrdinal("address"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("address")),

                CreatedAt = reader.GetDateTime(
                    reader.GetOrdinal("created_at")),

                MeterId = reader.IsDBNull(reader.GetOrdinal("meter_id"))
                    ? null
                    : reader.GetInt64(reader.GetOrdinal("meter_id")),

                Msn = reader.IsDBNull(reader.GetOrdinal("msn"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("msn")),

                MeterType = reader.IsDBNull(reader.GetOrdinal("meter_type"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("meter_type")),

                MeterStatus = reader.IsDBNull(reader.GetOrdinal("meter_status"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("meter_status")),

                InstallationDate = reader.IsDBNull(
                    reader.GetOrdinal("installation_date"))
                    ? null
                    : reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("installation_date")),

                MappingValidFrom = reader.IsDBNull(
                    reader.GetOrdinal("mapping_valid_from"))
                    ? null
                    : reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("mapping_valid_from")),

                AccountId = reader.IsDBNull(reader.GetOrdinal("account_id"))
                    ? null
                    : reader.GetInt64(reader.GetOrdinal("account_id")),

                OpeningBalance = reader.IsDBNull(
                    reader.GetOrdinal("opening_balance"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("opening_balance")),

                CurrentBalance = reader.IsDBNull(
                    reader.GetOrdinal("current_balance"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("current_balance")),

                AccountUpdatedAt = reader.IsDBNull(
                    reader.GetOrdinal("account_updated_at"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("account_updated_at"))
            };

            return consumer;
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
            string query = @"
                SELECT *
                FROM billing.fn_get_consumer_billing_history(
                    @p_consumer_id,
                    @p_from_date,
                    @p_to_date,
                    @p_page,
                    @p_page_size
                );";

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "p_consumer_id",
                consumerId
            );

            command.Parameters.AddWithValue(
                "p_from_date",
                (object?)fromDate ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "p_to_date",
                (object?)toDate ?? DBNull.Value
            );

            command.Parameters.AddWithValue("p_page", page);
            command.Parameters.AddWithValue("p_page_size", pageSize);

            await using var reader = await command.ExecuteReaderAsync();

            var result = new ConsumerBillingHistoryResult();
            var billingRecords = new List<ConsumerBillingHistory>();

            while (await reader.ReadAsync())
            {
                if (billingRecords.Count == 0)
                {
                    result.TotalRecords =
                        reader.GetInt64(reader.GetOrdinal("total_count"));
                }

                var billing = new ConsumerBillingHistory
                {
                    BillingId = reader.GetInt64(
                        reader.GetOrdinal("billing_id")),

                    BillingDate = reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("billing_date")),

                    MeterId = reader.GetInt64(
                        reader.GetOrdinal("meter_id")),

                    ConsumptionScm = reader.GetDecimal(
                        reader.GetOrdinal("consumption_scm")),

                    AppliedRate = reader.GetDecimal(
                        reader.GetOrdinal("applied_rate")),

                    EnergyCost = reader.GetDecimal(
                        reader.GetOrdinal("energy_cost"))
                };

                billingRecords.Add(billing);
            }

            result.Data = billingRecords;

            return result;
        }

        public async Task<ConsumerTransactionResult> GetConsumerTransactionsAsync(
                long consumerId,
                string? transactionType,
                DateOnly? fromDate,
                DateOnly? toDate,
                int page,
                int pageSize)
        {
            var result = new ConsumerTransactionResult();

            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            const string query = @"
        SELECT *
        FROM billing.fn_get_consumer_transactions(
            @p_consumer_id,
            @p_transaction_type,
            @p_from_date,
            @p_to_date,
            @p_page,
            @p_page_size
        );";

            await using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("@p_consumer_id", consumerId);

            command.Parameters.AddWithValue(
                "@p_transaction_type",
                (object?)transactionType ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@p_from_date",
                (object?)fromDate ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "@p_to_date",
                (object?)toDate ?? DBNull.Value
            );

            command.Parameters.AddWithValue("@p_page", page);

            command.Parameters.AddWithValue("@p_page_size", pageSize);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                // Read total records only once.
                if (result.TotalRecords == 0)
                {
                    result.TotalRecords = reader.GetInt64(
                        reader.GetOrdinal("total_count")
                    );
                }

                var transaction = new ConsumerTransaction
                {
                    TransactionId = reader.GetInt64(
                        reader.GetOrdinal("transaction_id")
                    ),

                    ConsumerId = reader.GetInt64(
                        reader.GetOrdinal("consumer_id")
                    ),

                    TransactionType = reader.GetString(
                        reader.GetOrdinal("transaction_type")
                    ),

                    Amount = reader.GetDecimal(
                        reader.GetOrdinal("amount")
                    ),

                    BalanceAfter = reader.GetDecimal(
                        reader.GetOrdinal("balance_after")
                    ),

                    TransactionTime = reader.GetDateTime(
                        reader.GetOrdinal("transaction_time")
                    )
                };

                result.Data = result.Data.Append(transaction).ToList();
            }

            return result;
        }

        public async Task<ConsumerBalance?> GetConsumerBalanceAsync(long consumerId)
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using var command = new NpgsqlCommand(
                "SELECT * FROM billing.fn_get_consumer_balance(@p_consumer_id)",
                connection
            );

            command.Parameters.AddWithValue(
                "p_consumer_id",
                consumerId
            );

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ConsumerBalance
                {
                    ConsumerId = reader.GetInt64(
                        reader.GetOrdinal("consumer_id")
                    ),

                    AccountId = reader.GetInt64(
                        reader.GetOrdinal("account_id")
                    ),

                    OpeningBalance = reader.GetDecimal(
                        reader.GetOrdinal("opening_balance")
                    ),

                    CurrentBalance = reader.GetDecimal(
                        reader.GetOrdinal("current_balance")
                    ),

                    UpdatedAt = reader.GetDateTime(
                        reader.GetOrdinal("updated_at")
                    )
                };
            }

            return null;
        }

        public async Task<IEnumerable<ConsumerMonthlyReport>>GetConsumerMonthlyReportAsync(
                long consumerId,
                DateOnly? fromDate,
                DateOnly? toDate)
        {
            var reports = new List<ConsumerMonthlyReport>();

            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using var command = new NpgsqlCommand(
                @"SELECT *
          FROM billing.fn_get_consumer_monthly_report(
              @p_consumer_id,
              @p_from_date,
              @p_to_date
          )",
                connection
            );

            command.Parameters.AddWithValue(
                "p_consumer_id",
                consumerId
            );

            command.Parameters.AddWithValue(
                "p_from_date",
                NpgsqlTypes.NpgsqlDbType.Date,
                (object?)fromDate ?? DBNull.Value
            );

            command.Parameters.AddWithValue(
                "p_to_date",
                NpgsqlTypes.NpgsqlDbType.Date,
                (object?)toDate ?? DBNull.Value
            );

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                reports.Add(new ConsumerMonthlyReport
                {
                    BillingMonth = reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("billing_month")
                    ),

                    TotalConsumption = reader.GetDecimal(
                        reader.GetOrdinal("total_consumption")
                    ),

                    TotalCost = reader.GetDecimal(
                        reader.GetOrdinal("total_cost")
                    ),

                    AverageDailyConsumption = reader.GetDecimal(
                        reader.GetOrdinal("average_daily_consumption")
                    ),

                    TotalBillingDays = reader.GetInt64(
                        reader.GetOrdinal("total_billing_days")
                    )
                });
            }

            return reports;
        }

        // Calls the PostgreSQL recharge function and maps its result to the response model.
        public async Task<ConsumerRechargeResult?> RechargeConsumerAsync(
            long consumerId,
            decimal rechargeAmount)
        {
            using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            using var command = new NpgsqlCommand(
                @"SELECT *
          FROM billing.fn_consumer_recharge(
              @p_consumer_id,
              @p_recharge_amount
          )",
                connection
            );

            command.Parameters.AddWithValue(
                "p_consumer_id",
                consumerId
            );

            command.Parameters.AddWithValue(
                "p_recharge_amount",
                NpgsqlTypes.NpgsqlDbType.Numeric,
                rechargeAmount
            );

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ConsumerRechargeResult
                {
                    TransactionId = reader.GetInt64(
                        reader.GetOrdinal("transaction_id")
                    ),

                    ConsumerId = reader.GetInt64(
                        reader.GetOrdinal("consumer_id")
                    ),

                    RechargeAmount = reader.GetDecimal(
                        reader.GetOrdinal("recharge_amount")
                    ),

                    BalanceAfter = reader.GetDecimal(
                        reader.GetOrdinal("balance_after")
                    ),

                    TransactionTime = reader.GetDateTime(
                        reader.GetOrdinal("transaction_time")
                    )
                };
            }

            return null;
        }
    }
}
