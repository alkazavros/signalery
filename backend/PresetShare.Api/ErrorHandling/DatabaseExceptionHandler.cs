using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using System.Diagnostics;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class DatabaseExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<DatabaseExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public DatabaseExceptionHandler(ILogger<DatabaseExceptionHandler> logger, IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, 
            Exception exception, 
            CancellationToken cancellationToken)
        {
            if (!IsMongoException(exception))
                return false;

            _logger.LogError(exception, "Database connectivity issue: {Message}", exception.Message);

            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            var isDev = _environment.IsDevelopment();

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = isDev ? "Database Service Unavailable" : "Service Unavailable",
                Type = "https://tools.ietf.org/html/rfc9110#section-15.6.4",

                Detail = isDev
                    ? "Failed to connect to the MongoDB cluster."
                    : "The service is temporarily unable to process your request. Please try again later.",

                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            problemDetails.Extensions["traceId"] = traceId;

            if (isDev)
            {
                problemDetails.Extensions["technicalDetails"] = new
                {
                    ExceptionType = exception.GetType().Name,
                    RootCause = GetRootExceptionMessage(exception),
                    RawLog = exception.Message.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries)
                };
            }

            httpContext.Response.StatusCode = problemDetails.Status.Value;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }

        private static bool IsMongoException(Exception? exception)
        {
            if (exception is null)
                return false;

            if (exception is MongoException)
                return true;

            if (exception.Source?.StartsWith("MongoDB", StringComparison.OrdinalIgnoreCase) == true)
                return true;

            return IsMongoException(exception.InnerException);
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
