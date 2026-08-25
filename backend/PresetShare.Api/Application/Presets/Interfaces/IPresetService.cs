using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetService
    {
        Task<IReadOnlyCollection<PresetResponse>> GetAllPresetsAsync(CancellationToken cancellationToken = default);

        Task<PresetResponse?> GetPresetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<PresetResponse> CreatePresetAsync(PresetSaveRequest request, CancellationToken cancellationToken = default);

        Task<PresetResponse?> UpdatePresetAsync(string id, PresetSaveRequest request, CancellationToken cancellationToken = default);

        Task<bool> DeletePresetAsync(string id, CancellationToken cancellationToken = default);

        Task<bool> PublishPresetAsync(string id, CancellationToken cancellationToken = default);

        Task<bool> UnpublishPresetAsync(string id, CancellationToken cancellationToken = default);
    }
}
