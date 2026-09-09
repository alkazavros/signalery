using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using Moq;
using PresetShare.Api.ErrorHandling;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class DatabaseExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_WhenMongoException_ShouldReturnTrueAndSetServiceUnavailable()
        {
            var environmentMock = new Mock<IHostEnvironment>();
            environmentMock
                .Setup(environment => environment.EnvironmentName)
                .Returns(Environments.Production);

            var handler = new DatabaseExceptionHandler(
                NullLogger<DatabaseExceptionHandler>.Instance,
                environmentMock.Object);

            var httpContext = new DefaultHttpContext();
            httpContext.Response.Body = new MemoryStream();

            var exception = new MongoException("Mongo connection failed.");

            var handled = await handler.TryHandleAsync(
                httpContext,
                exception,
                CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status503ServiceUnavailable, httpContext.Response.StatusCode);
        }

        [Fact]
        public async Task TryHandleAsync_WhenExceptionIsNotMongoException_ShouldReturnFalse()
        {
            var environmentMock = new Mock<IHostEnvironment>();
            environmentMock
                .Setup(environment => environment.EnvironmentName)
                .Returns(Environments.Production);

            var handler = new DatabaseExceptionHandler(
                NullLogger<DatabaseExceptionHandler>.Instance,
                environmentMock.Object);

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
