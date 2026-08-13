using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Interfaces
{
    public interface IDeviceService
    {
        Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default);

        Task<DeviceResponse?> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<DeviceResponse> CreateDeviceAsync(DeviceCreateRequest deviceCreateRequest, CancellationToken cancellationToken = default);

        Task<DeviceResponse?> UpdateDeviceAsync(string id, DeviceUpdateRequest deviceUpdateRequest, CancellationToken cancellationToken = default);

        Task<bool> DeleteDeviceAsync(string id, CancellationToken cancellationToken = default);
    }
}
