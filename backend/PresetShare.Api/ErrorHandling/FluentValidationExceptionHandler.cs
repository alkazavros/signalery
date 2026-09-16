using Microsoft.AspNetCore.Diagnostics;

namespace PresetShare.Api.ErrorHandling
{
    public sealed class FluentValidationExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<FluentValidationExceptionHandler> _logger;

        public FluentValidationExceptionHandler(ILogger<FluentValidationExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not FluentValidation.ValidationException validationException)
            {
                return false;
            }

            _logger.LogInformation(exception, "Validation error: {Message}", validationException.Message);

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            var problemDetails = ApiProblemDetailsFactory.CreateValidation(
                httpContext,
                errors);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
