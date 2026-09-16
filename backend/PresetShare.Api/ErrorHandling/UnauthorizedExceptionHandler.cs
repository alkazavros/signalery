using Microsoft.AspNetCore.Diagnostics;
using PresetShare.Api.Application.Common.Exceptions;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class UnauthorizedExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<UnauthorizedExceptionHandler> _logger;
        public UnauthorizedExceptionHandler(ILogger<UnauthorizedExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not UnauthorizedException unauthorizedException)
            {
                return false;
            }

            _logger.LogWarning(unauthorizedException, "Authentication failure: {Message}", unauthorizedException.Message);

            var problemDetails = ApiProblemDetailsFactory.Create(
                httpContext,
                StatusCodes.Status401Unauthorized,
                "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                "Unauthorized",
                unauthorizedException.Message);

            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
