using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.ErrorHandling;
using static PresetShare.Api.Tests.ErrorHandling.ErrorHandlingTestHelpers;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class NotFoundExceptionHandlerTests
    {
        [Fact]
        public async Task NotFoundHandler_WhenNotFoundException_ReturnsTrueAndWritesProblemDetails()
        {
            var logger = new Mock<ILogger<NotFoundExceptionHandler>>();
            var handler = new NotFoundExceptionHandler(logger.Object);
            var context = CreateHttpContext("GET", "/api/presets/123");
            var exception = new NotFoundException("Preset not found.");

            var result = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(result);
            Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);
            Assert.NotNull(problemDetails);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
            Assert.Equal("NotFound", problemDetails.Title);
            Assert.Equal("Preset not found.", problemDetails.Detail);
            Assert.Equal("GET /api/presets/123", problemDetails.Instance);
        }

        [Fact]
        public async Task NotFoundHandler_WhenUnrelatedException_ReturnsFalseAndLeavesResponseUntouched()
        {
            var logger = new Mock<ILogger<NotFoundExceptionHandler>>();
            var handler = new NotFoundExceptionHandler(logger.Object);
            var context = CreateHttpContext();
            var exception = new InvalidOperationException("Some server error");

            var result = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.False(result);
            Assert.Equal(0, context.Response.Body.Length);
        }
    }
}
