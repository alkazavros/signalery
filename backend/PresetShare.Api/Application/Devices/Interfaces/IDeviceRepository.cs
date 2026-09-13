using PresetShare.Api.Application.Devices.Models;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Interfaces
{
    public interface IDeviceRepository
    {
        Task<IReadOnlyCollection<Device>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<(IReadOnlyCollection<Device> Items, long TotalCount)> GetPagedAsync(
            DeviceFilterCriteria criteria,
            CancellationToken cancellationToken = default);

        Task<Device?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task AddAsync(Device device, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Device>> GetByIdsAsync(
            IReadOnlyCollection<string> ids,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(Device device, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
    }
}
