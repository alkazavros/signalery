using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class PostgresExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<PostgresExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public PostgresExceptionHandler(ILogger<PostgresExceptionHandler> logger, IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (!IsRelationalDatabaseException(exception))
            {
                return false;
            }

            _logger.LogError(exception, "Postgres database error: {Message}", exception.Message);

            var isDev = _environment.IsDevelopment();
            var detail = isDev
                    ? "Failed to connect to the Postgres service."
                    : "The service is temporarily unable to process your request. Please try again later.";
            var title = isDev ? "Postgres Database Service Unavailable" : "Service Unavailable";

            var problemDetails = ApiProblemDetailsFactory.Create(
                httpContext,
                StatusCodes.Status503ServiceUnavailable,
                "https://tools.ietf.org/html/rfc9110#section-15.6.4",
                title,
                detail);

            if (isDev)
            {
                problemDetails.Extensions["technicalDetails"] = new
                {
                    ExceptionType = exception.GetType().Name,
                    RootCause = GetRootExceptionMessage(exception),
                    RawLog = exception.Message.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
                };
            }

            httpContext.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }

        private static bool IsRelationalDatabaseException(Exception exception)
        {
            return exception is DbUpdateException
                or DbUpdateConcurrencyException
                or Npgsql.NpgsqlException
                || exception.InnerException is Npgsql.NpgsqlException;
        }

        private static string GetRootExceptionMessage(Exception exception)
        {
            var inner = exception;
            while (inner.InnerException != null)
            {
                inner = inner.InnerException;
            }
            return inner.Message;
        }
    }
}
