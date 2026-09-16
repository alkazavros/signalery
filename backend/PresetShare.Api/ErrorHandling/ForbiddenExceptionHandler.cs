using Microsoft.AspNetCore.Diagnostics;
using PresetShare.Api.Application.Common.Exceptions;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class ForbiddenExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ForbiddenExceptionHandler> _logger;

        public ForbiddenExceptionHandler(ILogger<ForbiddenExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not ForbiddenException forbiddenException)
            {
                return false;
            }

            _logger.LogWarning(forbiddenException, "Authorization failure: {Message}", forbiddenException.Message);

            var problemDetails = ApiProblemDetailsFactory.Create(
                httpContext,
                StatusCodes.Status403Forbidden,
                "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                "Forbidden",
                forbiddenException.Message);

            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
