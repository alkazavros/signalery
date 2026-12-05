using Signalery.Api.Application.Presets.DTO;

namespace Signalery.Api.Application.Presets.Interfaces
{
    public interface IPresetConsistencyValidator
    {
        Task ValidateAsync(PresetSaveRequest request, CancellationToken cancellationToken = default);
    }
}
