using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PresetShare.Api.ErrorHandling
{
    public static class ApiProblemDetailsFactory
    {
        public static ProblemDetails Create(
            HttpContext httpContext,
            int statusCode,
            string type,
            string title,
            string detail)
        {
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Type = type,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            problemDetails.Extensions["method"] = httpContext.Request.Method;

            return problemDetails;
        }

        public static ValidationProblemDetails CreateValidation(
            HttpContext httpContext,
            IDictionary<string, string[]> errors,
            string detail = "One or more validation errors occurred.")
        {
            var problemDetails = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                Title = "Validation Failed",
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            problemDetails.Extensions["method"] = httpContext.Request.Method;

            return problemDetails;
        }
    }
}
