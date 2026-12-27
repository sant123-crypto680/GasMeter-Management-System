
using gas_meter_backend.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace gas_meter_backend.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode;
            string title;
            string detail;

            switch (exception)
            {
                case NotFoundException:
                case KeyNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    title = "Resource Not Found";
                    detail = exception.Message;
                    break;

                case BadRequestException:
                case ArgumentException:
                case FormatException:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = exception.Message;
                    break;

                case ConflictException:
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Conflict";
                    detail = exception.Message;
                    break;

                case UnauthorizedException:
                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    title = "Unauthorized";
                    detail = exception.Message;
                    break;

                case ForbiddenException:
                    statusCode = StatusCodes.Status403Forbidden;
                    title = "Forbidden";
                    detail = exception.Message;
                    break;

                case PostgresException postgresException
                    when postgresException.SqlState == "23505":
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Duplicate Record";
                    detail = "A record with the same unique value already exists.";
                    break;

                case PostgresException postgresException
                    when postgresException.SqlState == "23503":
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Database Reference Conflict";
                    detail = "The operation conflicts with an existing database reference.";
                    break;

                case PostgresException postgresException
                    when postgresException.SqlState == "23502":
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Invalid Data";
                    detail = "A required database value is missing.";
                    break;

                case NpgsqlException:
                case TimeoutException:
                    statusCode = StatusCodes.Status503ServiceUnavailable;
                    title = "Service Unavailable";
                    detail = "A database or upstream service error occurred. Please try again later.";
                    break;

                case OperationCanceledException:
                    statusCode = 499;
                    title = "Request Cancelled";
                    detail = "The request was cancelled before completion.";
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    title = "Internal Server Error";
                    detail = "An unexpected error occurred. Please try again later.";
                    break;
            }

            if (statusCode == 499)
            {
                _logger.LogWarning(
                    "Request cancelled. Path: {Path}",
                    context.Request.Path);
            }
            else
            {
                // Log complete exception details on the server
                _logger.LogError(
                    exception,
                    "Exception occurred. Status: {StatusCode}, Path: {Path}",
                    statusCode,
                    context.Request.Path);
            }

            if (context.Response.HasStarted)
            {
                return false;
            }

            // Set HTTP response status
            context.Response.StatusCode = statusCode;

            // Create standardized error response
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                context.TraceIdentifier;

            // Send JSON response
            await context.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }
    }
}
