using PresetShare.Api.Application.Presets.Models;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetRepository
    {
        Task<(IReadOnlyCollection<Preset> items, long totalCount)> GetPagedAsync(
            PresetFilterCriteria criteria,
            CancellationToken cancellationToken = default);

        Task<Preset?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task AddAsync(Preset preset, CancellationToken cancellationToken = default);

        Task<bool> ExistsByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(Preset preset, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

        Task<bool> SetPublicationStatusAsync(string id, bool isPublished, CancellationToken cancellationToken = default);
    }
}
