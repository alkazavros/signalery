using Microsoft.AspNetCore.Diagnostics;
using MongoDB.Driver;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class MongoExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<MongoExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public MongoExceptionHandler(ILogger<MongoExceptionHandler> logger, IHostEnvironment environment)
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

            _logger.LogError(exception, "Mongo Database error: {Message}", exception.Message);

            var isDev = _environment.IsDevelopment();
            var detail = isDev
                    ? "Failed to connect to the MongoDB cluster."
                    : "The service is temporarily unable to process your request. Please try again later.";
            var title = isDev ? "Mongo Database Service Unavailable" : "Service Unavailable";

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
