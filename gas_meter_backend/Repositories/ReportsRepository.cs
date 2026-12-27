
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;
using gas_meter_backend.Data;
using gas_meter_backend.Models.Reports;
using gas_meter_backend.Repositories.Interfaces;

namespace gas_meter_backend.Repositories
{
    public class ReportsRepository : IReportsRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ReportsRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ==========================================
        // 1. DAILY CONSUMPTION REPORT
        // ==========================================
        public async Task<List<DailyConsumptionReport>>
            GetDailyConsumptionReportAsync(DateOnly selectedMonth)
        {
            var reports = new List<DailyConsumptionReport>();

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(
                @"SELECT *
                  FROM billing.fn_daily_consumption_report(
                      @p_selected_month
                  )
                  ORDER BY sort_order, consumer_id NULLS LAST;",
                connection
            );

            // Pass selected month to PostgreSQL.
            command.Parameters.Add(
                "p_selected_month",
                NpgsqlDbType.Date
            ).Value = selectedMonth.ToDateTime(TimeOnly.MinValue);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                // Read JSONB daily consumption.
                string json = reader.GetString(
                    reader.GetOrdinal("daily_consumption")
                );

                var dailyData =
                    JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)
                    ?? new Dictionary<string, decimal>();

                var report = new DailyConsumptionReport
                {
                    ConsumerId = reader.IsDBNull(
                        reader.GetOrdinal("consumer_id"))
                        ? null
                        : reader.GetInt64(
                            reader.GetOrdinal("consumer_id")),

                    ConsumerName = reader.GetString(
                        reader.GetOrdinal("consumer_name")),

                    Msn = reader.IsDBNull(
                        reader.GetOrdinal("msn"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("msn")),

                    PreviousMonthConsumption = reader.GetDecimal(
                        reader.GetOrdinal("previous_month_consumption")),

                    CurrentMonthReading = reader.GetString(
                        reader.GetOrdinal("current_month_reading")),

                    DailyConsumption = dailyData,

                    TotalScm = reader.GetDecimal(
                        reader.GetOrdinal("total_scm")),

                    SortOrder = reader.GetInt32(
                        reader.GetOrdinal("sort_order"))
                };

                reports.Add(report);
            }

            return reports;
        }

        // ==========================================
        // 2. MONTHLY CONSUMPTION SUMMARY
        // ==========================================
        public async Task<List<MonthlyConsumptionReport>>
            GetMonthlyConsumptionSummaryAsync(DateOnly selectedMonth)
        {
            var reports = new List<MonthlyConsumptionReport>();

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command = new NpgsqlCommand(
                @"SELECT *
                  FROM billing.fn_monthly_consumption_summary(
                      @p_selected_month
                  )
                  ORDER BY sort_order, consumer_id NULLS LAST;",
                connection
            );

            // Pass selected month to PostgreSQL.
            command.Parameters.Add(
                "p_selected_month",
                NpgsqlDbType.Date
            ).Value = selectedMonth.ToDateTime(TimeOnly.MinValue);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var report = new MonthlyConsumptionReport
                {
                    ConsumerId = reader.IsDBNull(
                        reader.GetOrdinal("consumer_id"))
                        ? null
                        : reader.GetInt64(
                            reader.GetOrdinal("consumer_id")),

                    ConsumerName = reader.GetString(
                        reader.GetOrdinal("consumer_name")),

                    Msn = reader.IsDBNull(
                        reader.GetOrdinal("msn"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("msn")),

                    PreviousMonthConsumption = reader.GetDecimal(
                        reader.GetOrdinal("previous_month_consumption")),

                    CurrentMonthConsumption = reader.GetDecimal(
                        reader.GetOrdinal("current_month_consumption")),

                    CurrentMonthCost = reader.GetDecimal(
                        reader.GetOrdinal("current_month_cost")),

                    SortOrder = reader.GetInt32(
                        reader.GetOrdinal("sort_order"))
                };

                reports.Add(report);
            }

            return reports;
        }
    }
}
