using FluentValidation;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Presets.Interfaces;

namespace PresetShare.Api.Application.Devices.Services
{
    public sealed class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _deviceRepository;
        private readonly IPresetRepository _presetRepository;
        private readonly IValidator<DeviceCreateRequest> _createDeviceValidator;
        private readonly IValidator<DeviceUpdateRequest> _updateDeviceValidator;

        public DeviceService(
            IDeviceRepository deviceRepository,
            IPresetRepository presetRepository,
            IValidator<DeviceCreateRequest> createDeviceValidator,
            IValidator<DeviceUpdateRequest> updateDeviceValidator)
        {
            _deviceRepository = deviceRepository;
            _presetRepository = presetRepository;
            _createDeviceValidator = createDeviceValidator;
            _updateDeviceValidator = updateDeviceValidator;
        }

        public async Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default)
        {
            var devices = await _deviceRepository.GetAllAsync(cancellationToken);

            return devices.Select(device => device.ToDeviceResponseDto()).ToList();
        }

        public async Task<DeviceResponse> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var device = await _deviceRepository.GetByIdAsync(id, cancellationToken);

            if (device is null)
            {
                throw new NotFoundException("Requested Device could not be found.");
            }

            return device.ToDeviceResponseDto();
        }

        public async Task<DeviceResponse> CreateDeviceAsync(DeviceCreateRequest deviceCreateRequest, CancellationToken cancellationToken = default)
        {
            await _createDeviceValidator.ValidateAndThrowAsync(deviceCreateRequest, cancellationToken);

            var device = deviceCreateRequest.ToDevice();

            await _deviceRepository.AddAsync(device, cancellationToken);

            return device.ToDeviceResponseDto();
        }

        public async Task<DeviceResponse> UpdateDeviceAsync(string id, DeviceUpdateRequest deviceUpdateRequest, CancellationToken cancellationToken = default)
        {
            var isPresetsExist = await _presetRepository.ExistsByDeviceIdAsync(id, cancellationToken);

            if (isPresetsExist)
            {
                throw new ConflictException("Device cannot be updated because it is used by one or more presets.");
            }

            await _updateDeviceValidator.ValidateAndThrowAsync(deviceUpdateRequest, cancellationToken);

            var device = deviceUpdateRequest.ToDevice();

            device.Id = id;

            var isUpdated = await _deviceRepository.UpdateAsync(device, cancellationToken);

            if (!isUpdated)
            {
                throw new NotFoundException("Requested Device could not be found.");
            }

            return device.ToDeviceResponseDto();
        }

        public async Task DeleteDeviceAsync(string id, CancellationToken cancellationToken)
        {
            var isPresetsExist = await _presetRepository.ExistsByDeviceIdAsync(id, cancellationToken);

            if (isPresetsExist)
            {
                throw new ConflictException("Device cannot be deleted because it is used by one or more presets.");
            }

            var isDeleted = await _deviceRepository.DeleteAsync(id, cancellationToken);

            if (!isDeleted)
            {
                throw new NotFoundException("Requested Device could not be found.");
            }
        }
    }
}
