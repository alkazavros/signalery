using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.ErrorHandling;
using static PresetShare.Api.Tests.ErrorHandling.ErrorHandlingTestHelpers;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class UnauthorizedExceptionHandlerTests
    {
        private readonly Mock<ILogger<UnauthorizedExceptionHandler>> _logger;
        private readonly UnauthorizedExceptionHandler _handler;

        public UnauthorizedExceptionHandlerTests()
        {
            _logger = new Mock<ILogger<UnauthorizedExceptionHandler>>();
            _handler = new UnauthorizedExceptionHandler(_logger.Object);
        }

        [Fact]
        public async Task TryHandleAsync_WhenExceptionIsNotUnauthorizedException_ReturnsFalseAndDoesNotModifyResponse()
        {
            var context = CreateHttpContext();
            var exception = new InvalidOperationException("Some regular error");

            var isHandled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.False(isHandled);
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
            Assert.Equal(0, context.Response.Body.Length);
        }

        [Fact]
        public async Task TryHandleAsync_WhenUnauthorizedException_ReturnsTrueAndWrites401ProblemDetails()
        {
            var context = CreateHttpContext();
            const string errorMessage = "Invalid JWT signature.";
            var exception = new UnauthorizedException(errorMessage);

            var isHandled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(isHandled);
            Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);

            Assert.NotNull(problemDetails);
            Assert.Equal(StatusCodes.Status401Unauthorized, problemDetails.Status);
            Assert.Equal("Unauthorized", problemDetails.Title);
            Assert.Equal(errorMessage, problemDetails.Detail);
        }
    }
}
