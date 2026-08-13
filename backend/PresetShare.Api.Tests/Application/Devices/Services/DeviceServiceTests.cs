using FluentValidation;
using MongoDB.Driver;
using Moq;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Devices;
using PresetShare.Api.Tests.TestData.Devices;
using Xunit.Abstractions;

namespace PresetShare.Api.Tests.Application.Devices.Services
{
    public class DeviceServiceTests
    {
        private readonly Mock<IDeviceRepository> _repository;
        private readonly Mock<IPresetRepository> _presetRepository;
        private readonly Mock<IValidator<DeviceCreateRequest>> _validator;
        private readonly Mock<IValidator<DeviceUpdateRequest>> _updateValidator;
        private readonly DeviceService _deviceService;

        private readonly ITestOutputHelper _outputHelper;

        public DeviceServiceTests(ITestOutputHelper outputHelper)
        {
            _repository = new Mock<IDeviceRepository>();
            _presetRepository = new Mock<IPresetRepository>();
            _validator = new Mock<IValidator<DeviceCreateRequest>>();
            _updateValidator = new Mock<IValidator<DeviceUpdateRequest>>();

            _deviceService = new DeviceService(
                _repository.Object,
                _presetRepository.Object,
                _validator.Object,
                _updateValidator.Object);

            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task GetAllDevicesAsync_WhenRepositoryThrows_PropagatesException()
        {
            var cancellationToken = CancellationToken.None;

            _repository
                .Setup(r => r.GetAllAsync(cancellationToken))
                .ThrowsAsync(new MongoException("Mongo exception"));

            await Assert.ThrowsAsync<MongoException>(async () => await _deviceService.GetAllDevicesAsync(cancellationToken));

            _repository
                .Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
        }

        [Fact]
        public async Task GetAllDevicesAsync_WhenRepositoryIsEmpty_ReturnsEmptyCollection()
        {
            var cancellationToken = CancellationToken.None;
            var emptyDeviceList = new List<Device>();

            _repository
                .Setup(r => r.GetAllAsync(cancellationToken))
                .ReturnsAsync(emptyDeviceList);

            var response = await _deviceService.GetAllDevicesAsync(cancellationToken);

            Assert.NotNull(response);
            Assert.Empty(response);

            _repository.Verify(r => r.GetAllAsync(cancellationToken), Times.Once);
        }

        [Fact]
        public async Task GetAllDevicesAsync_WhenDevicesExist_ReturnsMappedDevices()
        {
            var cancellationToken = CancellationToken.None;
            var deviceList = new List<Device>
            {
                DeviceTestData.CreateDeviceEmptyParameters(model: "test1"),
                DeviceTestData.CreateDeviceEmptyParameters(model: "test2"),
                DeviceTestData.CreateDeviceEmptyParameters(model: "test3"),
            };

            _repository
                .Setup(v => v.GetAllAsync(cancellationToken))
                .ReturnsAsync(deviceList);

            var response = await _deviceService.GetAllDevicesAsync(cancellationToken);

            Assert.Equal(3, response.Count);
            Assert.Equal("test1", response.ElementAt(0).Model);
            Assert.Equal("test2", response.ElementAt(1).Model);
            Assert.Equal("test3", response.ElementAt(2).Model);
            Assert.Collection(
                response,
                first => Assert.Equal("test1", first.Model),
                second => Assert.Equal("test2", second.Model),
                third => Assert.Equal("test3", third.Model)
            );

            _repository
                .Verify(v => v.GetAllAsync(cancellationToken), Times.Once);
        }

        [Fact]
        public async Task CreateDeviceAsync_WhenRequestIsValid_ShouldSaveToRepositoryAndReturnResponse()
        {
            var cancellationToken = CancellationToken.None;
            var testId = DeviceTestData.DeviceTestId;
            var deviceRequest = DeviceRequestTestData.CreateValidDeviceCreateRequest();

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceCreateRequest>>(), cancellationToken))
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
            _validator.Verify(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceCreateRequest>>(), cancellationToken), Times.Once);
        }

        [Fact]
        public async Task CreateDeviceAsync_WhenValidationFails_ThrowsAndDoesNotAddDevice()
        {
            var cancellationToken = CancellationToken.None;
            var request = DeviceRequestTestData.CreateDeviceRequestEmptyParameters() with
            {
                Brand = "   "
            };

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceCreateRequest>>(), cancellationToken))
                .ThrowsAsync(new ValidationException("Validation Exception"));

            var exception = await Assert.ThrowsAsync<ValidationException>(async () => await _deviceService.CreateDeviceAsync(request, cancellationToken));

            foreach (var invocation in _validator.Invocations)
            {
                _outputHelper.WriteLine(invocation.Method.ToString());
            }

            Assert.Equal("Validation Exception", exception.Message);
            _validator.Verify(v => v.ValidateAsync(It.IsAny<ValidationContext<DeviceCreateRequest>>(), cancellationToken), Times.Once);
            _repository.Verify(r => r.AddAsync(It.IsAny<Device>(), cancellationToken), Times.Never);
        }
    }
}
