
using gas_meter_backend.Data;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace gas_meter_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseController : ControllerBase
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DatabaseController(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // GET: api/database/test
        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            // Create database connection
            await using var connection =
                _connectionFactory.CreateConnection();

            // Open PostgreSQL connection
            await connection.OpenAsync();

            // SQL query to check database name
            await using var command = new NpgsqlCommand(
                "SELECT current_database();",
                connection
            );

            // Execute query and get database name
            var databaseName =
                await command.ExecuteScalarAsync();

            return Ok(new
            {
                message = "Database connected successfully!",
                database = databaseName
            });
        }
    }
}
