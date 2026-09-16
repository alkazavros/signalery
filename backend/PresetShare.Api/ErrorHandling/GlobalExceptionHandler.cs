using Microsoft.AspNetCore.Diagnostics;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

            var isDev = _environment.IsDevelopment();
            var detail = isDev
                    ? exception.Message
                    : "An unexpected error occurred. Please contact support with the trace ID.";

            var problemDetails = ApiProblemDetailsFactory.Create(
                httpContext,
                StatusCodes.Status500InternalServerError,
                "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                "Internal Server Error",
                detail);

            if (isDev)
            {
                problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
