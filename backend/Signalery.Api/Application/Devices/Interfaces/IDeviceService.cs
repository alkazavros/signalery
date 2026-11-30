using Signalery.Api.Application.Common.Models;
using Signalery.Api.Application.Devices.DTO;

namespace Signalery.Api.Application.Devices.Interfaces
{
    public interface IDeviceService
    {
        Task<PagedResponse<DeviceResponse>> GetDevicesByQueryParametersAsync(
            DeviceQueryParameters queryParameters,
            CancellationToken cancellationToken = default);

        Task<DeviceResponse> GetDeviceByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<DeviceResponse> CreateDeviceAsync(DeviceSaveRequest request, CancellationToken cancellationToken = default);

        Task<DeviceResponse> UpdateDeviceAsync(string id, DeviceSaveRequest request, CancellationToken cancellationToken = default);

        Task DeleteDeviceAsync(string id, CancellationToken cancellationToken = default);
    }
}
