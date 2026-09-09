using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.ErrorHandling;
using static PresetShare.Api.Tests.ErrorHandling.ErrorHandlingTestHelpers;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class ForbiddenExceptionHandlerTests
    {
        [Fact]
        public async Task ForbiddenHandler_WhenForbiddenException_ReturnsTrueAndWritesProblemDetails()
        {
            var logger = new Mock<ILogger<ForbiddenExceptionHandler>>();
            var handler = new ForbiddenExceptionHandler(logger.Object);
            var context = CreateHttpContext("DELETE", "/api/presets/456");
            var exception = new ForbiddenException("No access rights.");

            var result = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(result);
            Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);
            Assert.NotNull(problemDetails);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal("No access rights.", problemDetails.Detail);
            Assert.Equal("DELETE /api/presets/456", problemDetails.Instance);
        }

        [Fact]
        public async Task ForbiddenHandler_WhenUnrelatedException_ReturnsFalse()
        {
            var logger = new Mock<ILogger<ForbiddenExceptionHandler>>();
            var handler = new ForbiddenExceptionHandler(logger.Object);
            var context = CreateHttpContext();

            var result = await handler.TryHandleAsync(context, new Exception(), CancellationToken.None);

            Assert.False(result);
            Assert.Equal(0, context.Response.Body.Length);
        }
    }
}
