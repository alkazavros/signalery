using FluentValidation;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Devices;
using PresetShare.Api.Tests.TestData.Devices;

namespace PresetShare.Api.Tests.Application.Devices.Services
{
    public sealed class DeviceServiceUpdateDeleteTests
    {
        private const string ExistingDeviceId = "669f1b4c8f9a2a0012345678";
        private const string NonExistingDeviceId = "669f1b4c8f9a2a0012345680";

        private readonly Mock<IDeviceRepository> _deviceRepositoryMock = new();
        private readonly Mock<IPresetRepository> _presetRepositoryMock = new();

        private readonly IValidator<DeviceCreateRequest> _createValidator =
            new InlineValidator<DeviceCreateRequest>();

        private readonly IValidator<DeviceUpdateRequest> _updateValidator =
            new InlineValidator<DeviceUpdateRequest>();

        private DeviceService CreateService()
        {
            return new DeviceService(
                _deviceRepositoryMock.Object,
                _presetRepositoryMock.Object,
                _createValidator,
                _updateValidator);
        }

        [Fact]
        public async Task UpdateDeviceAsync_WhenDeviceIsUsedByPreset_ShouldThrowConflictException()
        {
            var service = CreateService();
            var request = DeviceUpdateRequestTestData.CreateValidUpdateRequest();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var exception = await Assert.ThrowsAsync<ConflictException>(() =>
                service.UpdateDeviceAsync(
                    ExistingDeviceId,
                    request,
                    CancellationToken.None));

            Assert.Equal(
                "Device cannot be updated because it is used by one or more presets.",
                exception.Message);

            _deviceRepositoryMock.Verify(
                repository => repository.UpdateAsync(
                    It.IsAny<Device>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateDeviceAsync_WhenDeviceIsNotUsedAndRepositoryUpdates_ShouldReturnDeviceResponse()
        {
            var service = CreateService();
            var request = DeviceUpdateRequestTestData.CreateValidUpdateRequest();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _deviceRepositoryMock
                .Setup(repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == ExistingDeviceId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var response = await service.UpdateDeviceAsync(
                ExistingDeviceId,
                request,
                CancellationToken.None);

            Assert.NotNull(response);
            Assert.Equal(ExistingDeviceId, response.Id);

            _deviceRepositoryMock.Verify(
                repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == ExistingDeviceId),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateDeviceAsync_WhenRepositoryDoesNotUpdate_ShouldReturnNull()
        {
            var service = CreateService();
            var request = DeviceUpdateRequestTestData.CreateValidUpdateRequest();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _deviceRepositoryMock
                .Setup(repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == NonExistingDeviceId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var response = await service.UpdateDeviceAsync(
                NonExistingDeviceId,
                request,
                CancellationToken.None);

            Assert.Null(response);
        }

        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsUsedByPreset_ShouldThrowConflictException()
        {
            var service = CreateService();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var exception = await Assert.ThrowsAsync<ConflictException>(() =>
                service.DeleteDeviceAsync(
                    ExistingDeviceId,
                    CancellationToken.None));

            Assert.Equal(
                "Device cannot be deleted because it is used by one or more presets.",
                exception.Message);

            _deviceRepositoryMock.Verify(
                repository => repository.DeleteAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsNotUsedAndRepositoryDeletes_ShouldReturnTrue()
        {
            var service = CreateService();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _deviceRepositoryMock
                .Setup(repository => repository.DeleteAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await service.DeleteDeviceAsync(
                ExistingDeviceId,
                CancellationToken.None);

            Assert.True(result);

            _deviceRepositoryMock.Verify(
                repository => repository.DeleteAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsNotUsedAndRepositoryDoesNotDelete_ShouldReturnFalse()
        {
            var service = CreateService();

            _presetRepositoryMock
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _deviceRepositoryMock
                .Setup(repository => repository.DeleteAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await service.DeleteDeviceAsync(
                NonExistingDeviceId,
                CancellationToken.None);

            Assert.False(result);
        }
    }
}
