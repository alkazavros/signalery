using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PresetShare.Api.ErrorHandling;

namespace PresetShare.Api.Tests.ErrorHandling
{
    public class GlobalExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_WhenAnyException_ShouldReturnTrueAndSetInternalServerError()
        {
            var environmentMock = new Mock<IHostEnvironment>();
            environmentMock
                .Setup(environment => environment.EnvironmentName)
                .Returns(Environments.Production);

            var handler = new GlobalExceptionHandler(
                NullLogger<GlobalExceptionHandler>.Instance,
                environmentMock.Object);

            var httpContext = new DefaultHttpContext();
            httpContext.Response.Body = new MemoryStream();

            var handled = await handler.TryHandleAsync(
                httpContext,
                new InvalidOperationException("Test exception"),
                CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        }
    }
}
