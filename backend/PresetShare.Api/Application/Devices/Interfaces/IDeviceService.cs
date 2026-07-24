using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Interfaces
{
    public interface IDeviceService
    {
        Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default);

        Task<DeviceResponse?> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<DeviceResponse> CreateDeviceAsync(DeviceCreateRequest deviceCreateRequest, CancellationToken cancellationToken = default);
    }
}
