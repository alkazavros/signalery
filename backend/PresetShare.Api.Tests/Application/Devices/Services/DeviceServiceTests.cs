using FluentValidation;
using MongoDB.Driver;
using Moq;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Models;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Devices;
using PresetShare.Api.Tests.TestData.Devices;
using Xunit.Abstractions;

namespace PresetShare.Api.Tests.Application.Devices.Services
{
    public class DeviceServiceTests
    {
        private const string ExistingDeviceId = "669f1b4c8f9a2a0012345678";
        private const string NonExistingDeviceId = "669f1b4c8f9a2a0012345680";

        private readonly Mock<IDeviceRepository> _repository;
        private readonly Mock<IPresetRepository> _presetRepository;
        private readonly Mock<IValidator<DeviceSaveRequest>> _validator;
        private readonly Mock<IValidator<DeviceQueryParameters>> _queryParametersValidator;
        private readonly DeviceService _deviceService;

        private readonly ITestOutputHelper _outputHelper;

        public DeviceServiceTests(ITestOutputHelper outputHelper)
        {
            _repository = new Mock<IDeviceRepository>();
            _presetRepository = new Mock<IPresetRepository>();
            _validator = new Mock<IValidator<DeviceSaveRequest>>();
            _queryParametersValidator = new Mock<IValidator<DeviceQueryParameters>>();


            _deviceService = new DeviceService(
                _repository.Object,
                _presetRepository.Object,
                _validator.Object,
                _queryParametersValidator.Object);

            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task GetDevicesByQueryParametersAsync_WhenRepositoryThrows_PropagatesException()
        {
            var cancellationToken = CancellationToken.None;
            var deviceQueryParameters = DeviceTestData.CreateQueryParameters();
            var deviceFilterCriteria = DeviceTestData.CreateFilterCriteria();

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<DeviceFilterCriteria>(), cancellationToken))
                .ThrowsAsync(new MongoException("Mongo exception"));

            await Assert.ThrowsAsync<MongoException>
                (() => _deviceService.GetDevicesByQueryParametersAsync(deviceQueryParameters, cancellationToken));

            _repository
                .Verify(r => r.GetPagedAsync(It.IsAny<DeviceFilterCriteria>(), cancellationToken), Times.Once);
        }

        [Fact]
        public async Task GetDevicesByQueryParametersAsync_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
        {
            var cancellationToken = CancellationToken.None;
            var emptyDeviceList = new List<Device>();

            var deviceQueryParameters = DeviceTestData.CreateQueryParameters();
            var deviceFilterCriteria = DeviceTestData.CreateFilterCriteria();

            _repository
                .Setup(r => r.GetPagedAsync(deviceFilterCriteria, cancellationToken))
                .ReturnsAsync((emptyDeviceList, 0));

            var response = await _deviceService.GetDevicesByQueryParametersAsync(deviceQueryParameters, cancellationToken);

            Assert.NotNull(response);
            Assert.Empty(response.Items);

            _repository.Verify(r => r.GetPagedAsync(deviceFilterCriteria, cancellationToken), Times.Once);
        }

        [Fact]
        public async Task GetDevicesByQueryParametersAsync_ShouldNormalizeParametersAndPassCorrectCriteriaToRepository()
        {
            var queryParams = DeviceTestData.CreateQueryParameters(
                search: "  boss delay  ",
                brand: "  Boss  ",
                model: "  DD-8  ",
                type: "Delay",
                formFactor: "Stompbox",
                pageNumber: 3,
                pageSize: 10
            );

            DeviceFilterCriteria? capturedCriteria = null;

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<DeviceFilterCriteria>(), It.IsAny<CancellationToken>()))
                .Callback<DeviceFilterCriteria, CancellationToken>((c, _) => capturedCriteria = c)
                .ReturnsAsync((Array.Empty<Device>(), 0));

            await _deviceService.GetDevicesByQueryParametersAsync(queryParams, CancellationToken.None);

            _repository.Verify(r => r.GetPagedAsync(It.IsAny<DeviceFilterCriteria>(), It.IsAny<CancellationToken>()), Times.Once);

            Assert.NotNull(capturedCriteria);
            Assert.Equal("boss delay", capturedCriteria.Search);
            Assert.Equal("Boss", capturedCriteria.Brand);
            Assert.Equal("DD-8", capturedCriteria.Model);
            Assert.Equal(DeviceType.Delay, capturedCriteria.Type);
            Assert.Equal(DeviceFormFactor.Stompbox, capturedCriteria.FormFactor);
            Assert.Equal(20, capturedCriteria.Skip);
            Assert.Equal(10, capturedCriteria.Take);
        }

        [Fact]
        public async Task GetDevicesByQueryParametersAsync_WhenDevicesExist_ReturnsMappedDevices()
        {
            var cancellationToken = CancellationToken.None;

            var deviceQueryParameters = DeviceTestData.CreateQueryParameters();
            var deviceFilterCriteria = DeviceTestData.CreateFilterCriteria();

            var deviceList = new List<Device>
            {
                DeviceTestData.CreateDeviceEmptyParameters(model: "test1"),
                DeviceTestData.CreateDeviceEmptyParameters(model: "test2"),
                DeviceTestData.CreateDeviceEmptyParameters(model: "test3"),
            };

            _repository
                .Setup(v => v.GetPagedAsync(deviceFilterCriteria, cancellationToken))
                .ReturnsAsync((deviceList, deviceList.Count));

            var response = await _deviceService.GetDevicesByQueryParametersAsync(deviceQueryParameters, cancellationToken);

            Assert.Equal(3, response.TotalCount);
            Assert.False(response.HasNextPage);
            Assert.False(response.HasPreviousPage);
            Assert.Equal(1, response.PageNumber);
            Assert.Equal(20, response.PageSize);

            Assert.Equal("test1", response.Items.ElementAt(0).Model);
            Assert.Equal("test2", response.Items.ElementAt(1).Model);
            Assert.Equal("test3", response.Items.ElementAt(2).Model);
            Assert.Collection(
                response.Items,
                first => Assert.Equal("test1", first.Model),
                second => Assert.Equal("test2", second.Model),
                third => Assert.Equal("test3", third.Model)
            );

            _repository
                .Verify(v => v.GetPagedAsync(It.IsAny<DeviceFilterCriteria>(), cancellationToken), Times.Once);
        }

        [Fact]
        public async Task CreateDeviceAsync_WhenRequestIsValid_ShouldSaveToRepositoryAndReturnResponse()
        {
            var cancellationToken = CancellationToken.None;
            var testId = DeviceTestData.DeviceTestId;
            var deviceRequest = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest();

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceSaveRequest>>(), cancellationToken))
                .ReturnsAsync(new FluentValidation.Results.ValidationResult());

            _repository
                .Setup(r => r.AddAsync(It.IsAny<Device>(), cancellationToken))
                .Callback<Device, CancellationToken>((device, _) => device.Id = testId)
                .Returns(Task.CompletedTask);

            var response = await _deviceService.CreateDeviceAsync(deviceRequest, cancellationToken);

            Assert.NotNull(response);
            Assert.Equal(testId, response.Id);
            Assert.Equal(deviceRequest.Model, response.Model);

            _repository.Verify(r => r.AddAsync(It.IsAny<Device>(), cancellationToken), Times.Once);
            _validator.Verify(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceSaveRequest>>(), cancellationToken), Times.Once);
        }

        [Fact]
        public async Task CreateDeviceAsync_WhenValidationFails_ThrowsAndDoesNotAddDevice()
        {
            var cancellationToken = CancellationToken.None;
            var request = DeviceSaveRequestTestData.CreateDeviceSaveRequestEmptyParameters() with
            {
                Brand = "   "
            };

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceSaveRequest>>(), cancellationToken))
                .ThrowsAsync(new ValidationException("Validation Exception"));

            var exception = await Assert.ThrowsAsync<ValidationException>(() => _deviceService.CreateDeviceAsync(request, cancellationToken));

            foreach (var invocation in _validator.Invocations)
            {
                _outputHelper.WriteLine(invocation.Method.ToString());
            }

            Assert.Equal("Validation Exception", exception.Message);
            _validator.Verify(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceSaveRequest>>(), cancellationToken), Times.Once);
            _repository.Verify(r => r.AddAsync(It.IsAny<Device>(), cancellationToken), Times.Never);
        }

        //UpdateDevice
        [Fact]
        public async Task UpdateDeviceAsync_WhenDeviceIsUsedByPreset_ShouldThrowConflictException()
        {
            var request = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest();

            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var exception = await Assert.ThrowsAsync<ConflictException>(() =>
                _deviceService.UpdateDeviceAsync(
                    ExistingDeviceId,
                    request,
                    CancellationToken.None));

            Assert.Equal(
                "Device cannot be updated because it is used by one or more presets.",
                exception.Message);

            _repository.Verify(
                repository => repository.UpdateAsync(
                    It.IsAny<Device>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateDeviceAsync_WhenDeviceIsNotUsedAndRepositoryUpdates_ShouldReturnDeviceResponse()
        {
            var request = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest();

            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _repository
                .Setup(repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == ExistingDeviceId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var response = await _deviceService.UpdateDeviceAsync(
                ExistingDeviceId,
                request,
                CancellationToken.None);

            Assert.NotNull(response);
            Assert.Equal(ExistingDeviceId, response.Id);

            _repository.Verify(
                repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == ExistingDeviceId),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateDeviceAsync_WhenRepositoryDoesNotUpdate_ShouldThrowNotFoundException()
        {
            var request = DeviceSaveRequestTestData.CreateValidDeviceSaveRequest();

            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _repository
                .Setup(repository => repository.UpdateAsync(
                    It.Is<Device>(device => device.Id == NonExistingDeviceId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _deviceService.UpdateDeviceAsync(
                    NonExistingDeviceId,
                    request,
                    CancellationToken.None));

            Assert.Equal(
                "Requested Device could not be found.",
                exception.Message);

            _repository.Verify(
                repository => repository.UpdateAsync(
                    It.IsAny<Device>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        //Deletedevice
        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsUsedByPreset_ShouldThrowConflictException()
        {
            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var exception = await Assert.ThrowsAsync<ConflictException>(() =>
                _deviceService.DeleteDeviceAsync(
                    ExistingDeviceId,
                    CancellationToken.None));

            Assert.Equal(
                "Device cannot be deleted because it is used by one or more presets.",
                exception.Message);

            _repository.Verify(
                repository => repository.DeleteAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsNotUsed_RepositoryShouldDelete()
        {
            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _repository
                .Setup(repository => repository.DeleteAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _deviceService.DeleteDeviceAsync(
                ExistingDeviceId,
                CancellationToken.None);

            _repository.Verify(
                repository => repository.DeleteAsync(
                    ExistingDeviceId,
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteDeviceAsync_WhenDeviceIsNotUsedAndRepositoryDoesNotDelete_ShouldThrowNotFoundException()
        {
            _presetRepository
                .Setup(repository => repository.ExistsByDeviceIdAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _repository
                .Setup(repository => repository.DeleteAsync(
                    NonExistingDeviceId,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
                _deviceService.DeleteDeviceAsync(
                    NonExistingDeviceId,
                    CancellationToken.None));

            Assert.Equal(
                "Requested Device could not be found.",
                exception.Message);

            _repository.Verify(repository => repository.DeleteAsync(
                NonExistingDeviceId,
                It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }
}
