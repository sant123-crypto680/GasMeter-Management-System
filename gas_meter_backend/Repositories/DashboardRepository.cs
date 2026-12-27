using Npgsql;
using NpgsqlTypes;
using gas_meter_backend.Data;
using gas_meter_backend.Models;
using gas_meter_backend.Repositories.Interfaces;
using System.Text.Json;

namespace gas_meter_backend.Repositories
{
    // Handles dashboard and monthly report database operations.
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        // Receives the database connection factory through dependency injection.
        public DashboardRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Gets admin dashboard summary from PostgreSQL.
        public async Task<DashboardSummary?> GetAdminDashboardSummary(
            DateOnly fromDate,
            DateOnly toDate)
        {
            string query = @"
                SELECT *
                FROM billing.fn_admin_dashboard_summary(
                    @p_from_date,
                    @p_to_date
                );";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("p_from_date", fromDate);
            command.Parameters.AddWithValue("p_to_date", toDate);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new DashboardSummary
            {
                TotalConsumers = reader.GetInt64(
                    reader.GetOrdinal("total_consumers")),

                TotalMeters = reader.GetInt64(
                    reader.GetOrdinal("total_meters")),

                ActiveMeters = reader.GetInt64(
                    reader.GetOrdinal("active_meters")),

                TotalBilledConsumptionScm = reader.GetDecimal(
                    reader.GetOrdinal("total_billed_consumption_scm")),

                TotalBilledAmount = reader.GetDecimal(
                    reader.GetOrdinal("total_billed_amount")),

                TotalRechargeAmount = reader.GetDecimal(
                    reader.GetOrdinal("total_recharge_amount")),

                TotalCurrentBalance = reader.GetDecimal(
                    reader.GetOrdinal("total_current_balance")),

                AverageDailyConsumptionScm = reader.GetDecimal(
                    reader.GetOrdinal("average_daily_consumption_scm")),

                LowBalanceConsumers = reader.GetInt64(
                    reader.GetOrdinal("low_balance_consumers"))
            };
        }

        // Gets dashboard information for a particular consumer.
        public async Task<ConsumerDashboard?> GetConsumerDashboard(
            long consumerId)
        {
            string query = @"
                SELECT *
                FROM billing.fn_consumer_dashboard(@p_consumer_id);";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("p_consumer_id", consumerId);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new ConsumerDashboard
            {
                ConsumerId = reader.GetInt64(
                    reader.GetOrdinal("consumer_id")),

                ConsumerName = reader.GetString(
                    reader.GetOrdinal("consumer_name")),

                Msn = reader.GetString(
                    reader.GetOrdinal("msn")),

                CurrentBalance = reader.GetDecimal(
                    reader.GetOrdinal("current_balance")),

                TotalConsumptionScm = reader.GetDecimal(
                    reader.GetOrdinal("total_consumption_scm")),

                TotalAmountDeducted = reader.GetDecimal(
                    reader.GetOrdinal("total_amount_deducted")),

                LastBillingDate = reader.IsDBNull(
                    reader.GetOrdinal("last_billing_date"))
                    ? null
                    : reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("last_billing_date"))
            };
        }

        // Gets daily consumption chart data from PostgreSQL.
        public async Task<IEnumerable<DailyConsumptionChart>>
            GetDailyConsumptionChartAsync(
                DateOnly fromDate,
                DateOnly toDate)
        {
            string query = @"
                SELECT *
                FROM billing.fn_daily_consumption_chart(
                    @p_from_date,
                    @p_to_date
                );";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(query, connection);

            command.Parameters.Add("p_from_date", NpgsqlDbType.Date)
                .Value = fromDate;

            command.Parameters.Add("p_to_date", NpgsqlDbType.Date)
                .Value = toDate;

            await using var reader = await command.ExecuteReaderAsync();

            var dailyData = new List<DailyConsumptionChart>();

            while (await reader.ReadAsync())
            {
                dailyData.Add(new DailyConsumptionChart
                {
                    BillingDate = reader.GetFieldValue<DateOnly>(
                        reader.GetOrdinal("billing_date")),

                    TotalConsumptionScm = reader.GetDecimal(
                        reader.GetOrdinal("total_consumption_scm")),

                    TotalEnergyCost = reader.GetDecimal(
                        reader.GetOrdinal("total_energy_cost"))
                });
            }

            return dailyData;
        }

        // Gets consumers with the highest consumption on a selected date.
        public async Task<IEnumerable<MaxConsumptionConsumer>>
            GetMaxConsumptionConsumersAsync(DateOnly consumptionDate)
        {
            var consumers = new List<MaxConsumptionConsumer>();

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(
                @"SELECT *
                  FROM billing.get_max_consumption_consumer(
                      @p_consumption_date
                  );",
                connection
            );

            command.Parameters.Add("p_consumption_date", NpgsqlDbType.Date)
                .Value = consumptionDate;

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                consumers.Add(new MaxConsumptionConsumer
                {
                    ConsumerId = reader.GetInt64(
                        reader.GetOrdinal("consumer_id")),

                    ConsumerName = reader.GetString(
                        reader.GetOrdinal("consumer_name")),

                    Msn = reader.GetString(
                        reader.GetOrdinal("msn")),

                    ConsumptionScm = reader.GetDecimal(
                        reader.GetOrdinal("consumption_scm"))
                });
            }

            return consumers;
        }

        // Retrieves the monthly consumer report by calling the PostgreSQL function.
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
            var result = new MonthlyConsumptionReportResult
            {
                Page = page,
                PageSize = pageSize
            };

            const string query = @"
                SELECT *
                FROM billing.fn_monthly_consumption_report(
                    @p_month,
                    @p_year,
                    @p_consumer_id,
                    @p_msn,
                    @p_search,
                    @p_page,
                    @p_page_size
                );";

            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(query, connection);

            command.Parameters.Add("p_month", NpgsqlDbType.Integer)
                .Value = month;

            command.Parameters.Add("p_year", NpgsqlDbType.Integer)
                .Value = year;

            command.Parameters.Add("p_consumer_id", NpgsqlDbType.Bigint)
                .Value = consumerId.HasValue
                    ? consumerId.Value
                    : DBNull.Value;

            command.Parameters.Add("p_msn", NpgsqlDbType.Varchar)
                .Value = string.IsNullOrWhiteSpace(msn)
                    ? DBNull.Value
                    : msn.Trim();

            command.Parameters.Add("p_search", NpgsqlDbType.Varchar)
                .Value = string.IsNullOrWhiteSpace(search)
                    ? DBNull.Value
                    : search.Trim();

            command.Parameters.Add("p_page", NpgsqlDbType.Integer)
                .Value = page;

            command.Parameters.Add("p_page_size", NpgsqlDbType.Integer)
                .Value = pageSize;

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var dailyJson = reader.GetString(
                    reader.GetOrdinal("daily_consumption"));

                var report = new MonthlyConsumptionReport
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

                    MeterId = reader.IsDBNull(reader.GetOrdinal("meter_id"))
                        ? null
                        : reader.GetInt64(reader.GetOrdinal("meter_id")),

                    Msn = reader.IsDBNull(reader.GetOrdinal("msn"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("msn")),

                    MeterType = reader.IsDBNull(reader.GetOrdinal("meter_type"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("meter_type")),

                    MeterStatus = reader.IsDBNull(
                        reader.GetOrdinal("meter_status"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("meter_status")),

                    InstallationDate = reader.IsDBNull(
                        reader.GetOrdinal("installation_date"))
                        ? null
                        : reader.GetFieldValue<DateOnly>(
                            reader.GetOrdinal("installation_date")),

                    AccountId = reader.IsDBNull(reader.GetOrdinal("account_id"))
                        ? null
                        : reader.GetInt64(reader.GetOrdinal("account_id")),

                    OpeningBalance = reader.IsDBNull(
                        reader.GetOrdinal("opening_balance"))
                        ? null
                        : reader.GetDecimal(
                            reader.GetOrdinal("opening_balance")),

                    CurrentBalance = reader.IsDBNull(
                        reader.GetOrdinal("current_balance"))
                        ? null
                        : reader.GetDecimal(
                            reader.GetOrdinal("current_balance")),

                    DailyConsumption =
                        JsonSerializer.Deserialize<Dictionary<string, decimal>>(
                            dailyJson
                        ) ?? new Dictionary<string, decimal>(),

                    TotalConsumption = reader.GetDecimal(
                        reader.GetOrdinal("total_consumption")),

                    AverageDailyConsumption = reader.GetDecimal(
                        reader.GetOrdinal("average_daily_consumption")),

                    TotalBillingAmount = reader.GetDecimal(
                        reader.GetOrdinal("total_billing_amount")),

                    TotalBillingDays = reader.GetInt64(
                        reader.GetOrdinal("total_billing_days"))
                };

                result.TotalRecords = reader.GetInt64(
                    reader.GetOrdinal("total_count"));

                result.Data.Add(report);
            }

            result.TotalPages = result.TotalRecords == 0
                ? 0
                : (int)Math.Ceiling(
                    (double)result.TotalRecords / pageSize);

            return result;
        }
    }
}