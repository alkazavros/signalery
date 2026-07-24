using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;

namespace PresetShare.Api.Application.Devices.Services
{
    public sealed class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _repository;
        private readonly IValidator<DeviceCreateRequest> _createDeviceValidator;

        public DeviceService(
            IDeviceRepository repository, 
            IValidator<DeviceCreateRequest> createDeviceValidator)
        {
            _repository = repository;
            _createDeviceValidator = createDeviceValidator;
        }

        public async Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default)
        {
            var devices = await _repository.GetAllAsync(cancellationToken);

            return devices.Select(device => device.ToDeviceResponseDto()).ToList();
        }

        public async Task<DeviceResponse?> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var device = await _repository.GetByIdAsync(id, cancellationToken);

            return device?.ToDeviceResponseDto();
        }

        public async Task<DeviceResponse> CreateDeviceAsync(DeviceCreateRequest deviceCreateRequest, CancellationToken cancellationToken = default)
        {
            await _createDeviceValidator.ValidateAndThrowAsync(deviceCreateRequest, cancellationToken);

            var device = deviceCreateRequest.ToDevice();

            await _repository.AddAsync(device, cancellationToken);

            return device.ToDeviceResponseDto();
        }
    }
}
