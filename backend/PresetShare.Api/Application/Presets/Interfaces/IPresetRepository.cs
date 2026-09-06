using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetRepository
    {
        Task<IReadOnlyCollection<Preset>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Preset>> GetAllPublicAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Preset>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

        Task<Preset?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task AddAsync(Preset preset, CancellationToken cancellationToken = default);

        Task<bool> ExistsByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(Preset preset, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

        Task<bool> SetPublicationStatusAsync(string id, bool isPublished, CancellationToken cancellationToken = default);
    }
}
