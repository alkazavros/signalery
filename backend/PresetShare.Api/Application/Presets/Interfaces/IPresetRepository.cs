using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetRepository
    {
        Task<IReadOnlyCollection<Preset>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Preset?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task AddAsync(Preset preset, CancellationToken cancellationToken = default);

        Task<bool> ExistsByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);
    }
}
