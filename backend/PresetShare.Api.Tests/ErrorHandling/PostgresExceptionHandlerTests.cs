using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using PresetShare.Api.ErrorHandling;
using static PresetShare.Api.Tests.ErrorHandling.ErrorHandlingTestHelpers;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class PostgresExceptionHandlerTests
    {
        private readonly Mock<ILogger<PostgresExceptionHandler>> _logger;
        private readonly Mock<IHostEnvironment> _environment;
        private readonly PostgresExceptionHandler _handler;

        public PostgresExceptionHandlerTests()
        {
            _logger = new Mock<ILogger<PostgresExceptionHandler>>();
            _environment = new Mock<IHostEnvironment>();
            _handler = new PostgresExceptionHandler(_logger.Object, _environment.Object);
        }

        [Fact]
        public async Task TryHandleAsync_WhenNonRelationalException_ReturnsFalseAndSkipsHandling()
        {
            var context = CreateHttpContext();
            var exception = new TimeoutException("Network timeout outside database driver");

            var isHandled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.False(isHandled);
            Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
            Assert.Equal(0, context.Response.Body.Length);
        }

        [Fact]
        public async Task TryHandleAsync_WhenDbUpdateExceptionInDevelopment_ReturnsTrueWithTechnicalDetails()
        {
            _environment.Setup(env => env.EnvironmentName).Returns(Environments.Development);

            var context = CreateHttpContext();
            var innerException = new Exception("Connection refused on 5432");
            var dbException = new DbUpdateException("EF Core update failed", innerException);

            var isHandled = await _handler.TryHandleAsync(context, dbException, CancellationToken.None);

            Assert.True(isHandled);
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);

            Assert.NotNull(problemDetails);
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, problemDetails.Status);
            Assert.Equal("Postgres Database Service Unavailable", problemDetails.Title);
            Assert.Equal("Failed to connect to the Postgres service.", problemDetails.Detail);

            Assert.True(problemDetails.Extensions.ContainsKey("technicalDetails"));
        }

        [Fact]
        public async Task TryHandleAsync_WhenDbExceptionInProduction_ReturnsTrueWithGenericMessageAndHidesTechDetails()
        {
            _environment.Setup(env => env.EnvironmentName).Returns(Environments.Production);

            var context = CreateHttpContext();
            var dbException = new DbUpdateException("Fatal failure on cluster node");

            var isHandled = await _handler.TryHandleAsync(context, dbException, CancellationToken.None);

            Assert.True(isHandled);
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, context.Response.StatusCode);

            var problemDetails = await ReadProblemDetailsAsync(context);

            Assert.NotNull(problemDetails);
            Assert.Equal("Service Unavailable", problemDetails.Title);
            Assert.Equal("The service is temporarily unable to process your request. Please try again later.", problemDetails.Detail);

            Assert.False(problemDetails.Extensions.ContainsKey("technicalDetails"));
        }
    }
}
