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
        private readonly IValidator<DeviceSaveRequest> _validator;

        public DeviceService(
            IDeviceRepository deviceRepository,
            IPresetRepository presetRepository,
            IValidator<DeviceSaveRequest> validator)
        {
            _deviceRepository = deviceRepository;
            _presetRepository = presetRepository;
            _validator = validator;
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

        public async Task<DeviceResponse> CreateDeviceAsync(DeviceSaveRequest request, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            var device = request.ToDevice();

            await _deviceRepository.AddAsync(device, cancellationToken);

            return device.ToDeviceResponseDto();
        }

        public async Task<DeviceResponse> UpdateDeviceAsync(string id, DeviceSaveRequest request, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            var isPresetsExist = await _presetRepository.ExistsByDeviceIdAsync(id, cancellationToken);

            if (isPresetsExist)
            {
                throw new ConflictException("Device cannot be updated because it is used by one or more presets.");
            }

            var device = request.ToDevice();

            device.Id = id;

            var isUpdated = await _deviceRepository.UpdateAsync(device, cancellationToken);

            if (!isUpdated)
            {
                throw new NotFoundException("Requested Device could not be found.");
            }

            return device.ToDeviceResponseDto();
        }

        public async Task DeleteDeviceAsync(string id, CancellationToken cancellationToken = default)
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
