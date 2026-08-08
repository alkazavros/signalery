using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Interfaces
{
    public interface IPresetConsistencyValidator
    {
        Task ValidateAsync(PresetCreateRequest request, CancellationToken cancellationToken = default);
    }
}
