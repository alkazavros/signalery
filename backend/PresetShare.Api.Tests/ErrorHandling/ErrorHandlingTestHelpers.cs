using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public static class ErrorHandlingTestHelpers
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        public static DefaultHttpContext CreateHttpContext(string method = "GET", string path = "/")
        {
            return new DefaultHttpContext
            {
                Request =
                {
                    Method = method,
                    Path = path
                },
                Response =
                {
                    Body = new MemoryStream()
                }
            };
        }

        public static async Task<ProblemDetails?> ReadProblemDetailsAsync(HttpContext context)
        {
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            return await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body, jsonSerializerOptions);
        }
    }
}
