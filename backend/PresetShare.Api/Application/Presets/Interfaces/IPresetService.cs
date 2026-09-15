using PresetShare.Api.Application.Common.Models;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetService
    {
        Task<PagedResponse<PresetResponse>> GetAllPresetsForAdminAsync(
            AdminPresetQueryParameters parameters,
            CancellationToken cancellationToken = default);

        Task<PagedResponse<PresetResponse>> GetAllPublicPresetsAsync(
            PublicPresetQueryParameters parameters,
            CancellationToken cancellationToken = default);

        Task<PagedResponse<PresetResponse>> GetAllPresetsByUserAsync(
            MyPresetQueryParameters parameters,
            CancellationToken cancellationToken = default);

        Task<PresetResponse> GetPresetByIdAsync(string id, CancellationToken cancellationToken = default);

        Task<PresetResponse> CreatePresetAsync(PresetSaveRequest request, CancellationToken cancellationToken = default);

        Task<PresetResponse> UpdatePresetAsync(string id, PresetSaveRequest request, CancellationToken cancellationToken = default);

        Task DeletePresetAsync(string id, CancellationToken cancellationToken = default);

        Task PublishPresetAsync(string id, CancellationToken cancellationToken = default);

        Task UnpublishPresetAsync(string id, CancellationToken cancellationToken = default);
    }
}
