using FluentValidation;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Common.Models;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Models;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Services
{
    public sealed class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _deviceRepository;
        private readonly IPresetRepository _presetRepository;
        private readonly IValidator<DeviceSaveRequest> _validator;
        private readonly IValidator<DeviceQueryParameters> _parametersValidator;

        public DeviceService(
            IDeviceRepository deviceRepository,
            IPresetRepository presetRepository,
            IValidator<DeviceSaveRequest> validator,
            IValidator<DeviceQueryParameters> parametersValidator)
        {
            _deviceRepository = deviceRepository;
            _presetRepository = presetRepository;
            _validator = validator;
            _parametersValidator = parametersValidator;
        }

        public async Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default)
        {
            var devices = await _deviceRepository.GetAllAsync(cancellationToken);

            return devices.Select(device => device.ToDeviceResponseDto()).ToList();
        }

        public async Task<PagedResponse<DeviceResponse>> GetDevicesByQueryParametersAsync(
            DeviceQueryParameters queryParameters,
            CancellationToken cancellationToken = default)
        {
            await _parametersValidator.ValidateAndThrowAsync(queryParameters);

            var criteria = new DeviceFilterCriteria(
                Search: NormalizeOptionalString(queryParameters.Search),
                Brand: NormalizeOptionalString(queryParameters.Brand),
                Model: NormalizeOptionalString(queryParameters.Model),
                Type: ParseEnumOrNull<DeviceType>(queryParameters.Type),
                FormFactor: ParseEnumOrNull<DeviceFormFactor>(queryParameters.FormFactor),
                SortBy: NormalizeOptionalString(queryParameters.SortBy),
                SortDescending: queryParameters.SortDescending,
                Skip: queryParameters.PageSize * (queryParameters.PageNumber - 1),
                Take: queryParameters.PageSize);

            var (devices, totalCount) = await _deviceRepository.GetPagedAsync(criteria, cancellationToken);

            return new PagedResponse<DeviceResponse>
            (
                Items: devices.Select(device => device.ToDeviceResponseDto()).ToList(),
                TotalCount: totalCount,
                PageNumber: queryParameters.PageNumber,
                PageSize: queryParameters.PageSize
            );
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

        private static string? NormalizeOptionalString(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static T? ParseEnumOrNull<T>(string? value) where T : struct, Enum
        {
            return string.IsNullOrWhiteSpace(value) ? null :
                Enum.TryParse<T>(value.Trim(), ignoreCase: true, out var result) ? result : null;
        }
    }
}
