using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using PresetShare.Api.ErrorHandling;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class FluentValidationExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_WhenValidationException_ShouldReturnTrueAndSetBadRequest()
        {
            var handler = new FluentValidationExceptionHandler(
                NullLogger<FluentValidationExceptionHandler>.Instance);

            var httpContext = new DefaultHttpContext();
            httpContext.Response.Body = new MemoryStream();

            var exception = new ValidationException(
            [
                new ValidationFailure("Name", "Name is required.")
            ]);

            var handled = await handler.TryHandleAsync(
                httpContext,
                exception,
                CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);

            httpContext.Response.Body.Position = 0;
            var json = await JsonDocument.ParseAsync(httpContext.Response.Body);

            Assert.Equal("Validation Failed", json.RootElement.GetProperty("title").GetString());
            Assert.True(json.RootElement.TryGetProperty("errors", out var errors));
            Assert.True(errors.TryGetProperty("Name", out var nameErrors));
            Assert.Equal("Name is required.", nameErrors[0].GetString());
        }

        [Fact]
        public async Task TryHandleAsync_WhenExceptionIsNotValidationException_ShouldReturnFalse()
        {
            var handler = new FluentValidationExceptionHandler(
                NullLogger<FluentValidationExceptionHandler>.Instance);

            var httpContext = new DefaultHttpContext();
            httpContext.Response.Body = new MemoryStream();

            var handled = await handler.TryHandleAsync(
                httpContext,
                new InvalidOperationException("Test exception"),
                CancellationToken.None);

            Assert.False(handled);
        }
    }
}
