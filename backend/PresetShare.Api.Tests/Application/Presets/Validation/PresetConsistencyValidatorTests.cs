using FluentValidation;
using Moq;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Validation;
using PresetShare.Api.Domain.Devices;
using static PresetShare.Api.Tests.TestData.Presets.PresetSaveRequestTestData;

namespace PresetShare.Api.Tests.Application.Presets.Validation
{
    public class PresetConsistencyValidatorTests
    {
        private readonly Mock<IDeviceRepository> _deviceRepository;
        private readonly PresetConsistencyValidator _consistencyValidator;

        public PresetConsistencyValidatorTests()
        {
            _deviceRepository = new Mock<IDeviceRepository>();
            _consistencyValidator = new PresetConsistencyValidator(_deviceRepository.Object);
        }

        [Fact]
        public async Task ValidateAsync_WhenDeviceDoesNotExistInCatalog_ShouldThrowValidationException()
        {
            var request = CreateRequestWithNonExistingDevice();

            _deviceRepository
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Array.Empty<Device>());

            var exception = await Assert.ThrowsAsync<ValidationException>(() => _consistencyValidator.ValidateAsync(request));
            Assert.Contains(exception.Errors, e => e.PropertyName == "Devices[0].DeviceId");
        }

        [Fact]
        public async Task ValidateAsync_WhenNumberValueIsOutOfRange_ShouldThrowValidationException()
        {
            var deviceId = ExistingDeviceId;
            var request = CreateValidPresetSaveRequest() with
            {
                Devices = [
                    CreateValidPresetDeviceRequest(deviceId) with
                    {
                        Values = [
                            new NumberParameterValueSaveRequest(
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

            _deviceRepository
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([catalogDevice]);

            var exception = await Assert.ThrowsAsync<ValidationException>(() => _consistencyValidator.ValidateAsync(request));
            Assert.Contains(exception.Errors, e => e.PropertyName == "Devices[0].Values[0].Value");
        }

        [Fact]
        public async Task ValidateAsync_WhenRequestIsConsistentWithCatalog_ShouldNotThrowException()
        {
            var deviceId = "669f1b4c8f9a2a0012345678";
            var request = CreateValidPresetSaveRequest() with
            {
                Devices = [
                    CreateValidPresetDeviceRequest(deviceId) with
                    {
                        Values = [
                            new NumberParameterValueSaveRequest(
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

            _deviceRepository
                .Setup(r => r.GetByIdsAsync(It.IsAny<IReadOnlyCollection<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([catalogDevice]);

            await _consistencyValidator.ValidateAsync(request);
        }
    }
}
