using Microsoft.AspNetCore.Diagnostics;
using PresetShare.Api.Application.Common.Exceptions;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class ConflictExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ConflictExceptionHandler> _logger;

        public ConflictExceptionHandler(ILogger<ConflictExceptionHandler> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not ConflictException conflictException)
            {
                return false;
            }

            _logger.LogWarning(conflictException, "Conflict error: {Message}", conflictException.Message);

            var problemDetails = ApiProblemDetailsFactory.Create(
                httpContext,
                StatusCodes.Status409Conflict,
                "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                "Conflict",
                conflictException.Message);

            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
