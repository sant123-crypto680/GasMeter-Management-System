
using gas_meter_backend.Data;
using gas_meter_backend.Models.Authentication;
using gas_meter_backend.Repositories.Interfaces;
using Npgsql;

namespace gas_meter_backend.Repositories.Authentication
{
    public class AdminAuthRepository : IAdminAuthRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AdminAuthRepository(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<AdminUser?> GetByEmailAsync(string email)
        {
            const string query = @"
                SELECT
                    admin_id,
                    first_name,
                    last_name,
                    email,
                    password_hash,
                    is_active
                FROM master.admin_users
                WHERE LOWER(email) = LOWER(@Email)
                LIMIT 1;
            ";

            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await using var command =
                new NpgsqlCommand(query, connection);

            command.Parameters.AddWithValue("Email", email);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new AdminUser
            {
                AdminId = reader.GetInt64(
                    reader.GetOrdinal("admin_id")),

                FirstName = reader.GetString(
                    reader.GetOrdinal("first_name")),

                LastName = reader.IsDBNull(
                    reader.GetOrdinal("last_name"))
                    ? string.Empty
                    : reader.GetString(
                        reader.GetOrdinal("last_name")),

                Email = reader.GetString(
                    reader.GetOrdinal("email")),

                PasswordHash = reader.GetString(
                    reader.GetOrdinal("password_hash")),

                IsActive = reader.GetBoolean(
                    reader.GetOrdinal("is_active"))
            };
        }
    }
}
