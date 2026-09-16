using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.ErrorHandling;
using static PresetShare.Api.Tests.ErrorHandling.ErrorHandlingTestHelpers;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class ConflictExceptionHandlerTests
    {
        [Fact]
        public async Task ConflictHandler_WhenConflictException_ReturnsTrueAndWritesProblemDetails()
        {
            var logger = new Mock<ILogger<ConflictExceptionHandler>>();
            var handler = new ConflictExceptionHandler(logger.Object);
            var context = CreateHttpContext("POST", "/api/auth/register");
            var exception = new ConflictException("User with this email already exists.");

            var result = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(result);
            Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);
            Assert.NotNull(problemDetails);
            Assert.Equal(StatusCodes.Status409Conflict, problemDetails.Status);
            Assert.Equal("Conflict", problemDetails.Title);
            Assert.Equal("User with this email already exists.", problemDetails.Detail);
            Assert.Equal("/api/auth/register", problemDetails.Instance);
            Assert.Equal("POST", problemDetails.Extensions["method"]?.ToString());
        }

        [Fact]
        public async Task ConflictHandler_WhenUnrelatedException_ReturnsFalse()
        {
            var logger = new Mock<ILogger<ConflictExceptionHandler>>();
            var handler = new ConflictExceptionHandler(logger.Object);
            var context = CreateHttpContext();

            var result = await handler.TryHandleAsync(context, new ArgumentException(), CancellationToken.None);

            Assert.False(result);
            Assert.Equal(0, context.Response.Body.Length);
        }
    }
}
