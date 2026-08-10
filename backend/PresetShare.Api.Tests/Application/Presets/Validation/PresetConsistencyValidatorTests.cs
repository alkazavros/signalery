using FluentValidation;
using Moq;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Validation;
using PresetShare.Api.Domain.Devices;
using static PresetShare.Api.Tests.TestData.Presets.PresetCreateRequestTestData;

namespace PresetShare.Api.Tests.Application.Presets.Validation
{
    public class PresetConsistencyValidatorTests
    {
        private readonly Mock<IDeviceRepository> _repositoryMock = new();
        private readonly PresetConsistencyValidator _sut;

        public PresetConsistencyValidatorTests()
        {
            _sut = new PresetConsistencyValidator(_repositoryMock.Object);
        }

        [Fact]
        public async Task ValidateAsync_WhenDeviceDoesNotExistInCatalog_ShouldThrowValidationException()
        {
            // Arrange
            var request = CreateRequestWithNonExistingDevice();

            _repositoryMock
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Array.Empty<Device>());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(() => _sut.ValidateAsync(request));
            Assert.Contains(exception.Errors, e => e.PropertyName == "Devices[0].DeviceId");
        }

        [Fact]
        public async Task ValidateAsync_WhenNumberValueIsOutOfRange_ShouldThrowValidationException()
        {
            // Arrange
            var deviceId = ExistingDeviceId;
            var request = CreateValidRequest() with
            {
                Devices = [
                    CreateValidPresetDeviceRequest(deviceId) with
                    {
                        Values = [
                            new NumberParameterValueCreateRequest(
                                Key: "gain",
                                Value: 15.5
                            )
                        ]
                    }
                ]
            };

            var catalogDevice = new Device
            {
                Id = deviceId,
                Parameters = new List<DeviceParameter>
                {
                    new NumberParameter { Key = "gain", MinValue = 0.0, MaxValue = 10.0 }
                }
            };

            _repositoryMock
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([catalogDevice]);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ValidationException>(() => _sut.ValidateAsync(request));
            Assert.Contains(exception.Errors, e => e.PropertyName == "Devices[0].Values[0].Value");
        }

        [Fact]
        public async Task ValidateAsync_WhenRequestIsConsistentWithCatalog_ShouldNotThrowException()
        {
            // Arrange
            var deviceId = "669f1b4c8f9a2a0012345678";
            var request = CreateValidRequest() with
            {
                Devices = [
                    CreateValidPresetDeviceRequest(deviceId) with
                    {
                        Values = [
                            new NumberParameterValueCreateRequest(
                                Key: "gain",
                                Value: 5.0
                            )
                        ]
                    }
                ]
            };

            var catalogDevice = new Device
            {
                Id = deviceId,
                Parameters = new List<DeviceParameter>
                {
                    new NumberParameter { Key = "gain", MinValue = 0.0, MaxValue = 10.0 }
                }
            };

            _repositoryMock
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([catalogDevice]);

            await _sut.ValidateAsync(request);
        }
    }
}
