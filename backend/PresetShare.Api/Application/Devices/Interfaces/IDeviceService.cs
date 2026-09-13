using PresetShare.Api.Application.Common.Models;
using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Interfaces
{
    public interface IDeviceService
    {
        Task<IReadOnlyCollection<DeviceResponse>> GetAllDevicesAsync(CancellationToken cancellationToken = default);

        Task<PagedResponse<DeviceResponse>> GetDevicesByQueryParametersAsync(
            DeviceQueryParameters queryParameters,
            CancellationToken cancellationToken = default);

        Task<DeviceResponse> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<DeviceResponse> CreateDeviceAsync(DeviceSaveRequest request, CancellationToken cancellationToken = default);

        Task<DeviceResponse> UpdateDeviceAsync(string id, DeviceSaveRequest request, CancellationToken cancellationToken = default);

        Task DeleteDeviceAsync(string id, CancellationToken cancellationToken = default);
    }
}
