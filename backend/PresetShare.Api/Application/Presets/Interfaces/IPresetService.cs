using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetService
    {
        Task<IReadOnlyCollection<PresetResponse>> GetAllPresetsAsync(CancellationToken cancellationToken = default);

        Task<PresetResponse?> GetPresetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<PresetResponse> CreatePresetAsync(PresetCreateRequest presetCreateRequest, CancellationToken cancellationToken = default);
    }
}
