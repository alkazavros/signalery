using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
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

            var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden",
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                Detail = forbiddenException.Message,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            problemDetails.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
