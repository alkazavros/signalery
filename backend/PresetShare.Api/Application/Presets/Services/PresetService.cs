using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;

namespace PresetShare.Api.Application.Presets.Services
{
    public sealed class PresetService : IPresetService
    {
        private readonly IPresetRepository _repository;
        private readonly IValidator<PresetCreateRequest> _validator;

        public PresetService(IPresetRepository repository, 
            IValidator<PresetCreateRequest> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<IReadOnlyCollection<PresetResponse>> GetAllPresetsAsync(CancellationToken cancellationToken = default)
        {
            var presets = await _repository.GetAllAsync(cancellationToken);

            return presets.Select(preset => preset.ToPresetResponseDto()).ToList();
        }

        public async Task<PresetResponse?> GetPresetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var preset = await _repository.GetByIdAsync(id, cancellationToken);

            return preset?.ToPresetResponseDto();
        }

        public async Task<PresetResponse> CreatePresetAsync(PresetCreateRequest presetCreateRequest, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(presetCreateRequest, cancellationToken);

            var preset = presetCreateRequest.ToPreset();

            var now = DateTime.UtcNow;

            preset.CreatedAt = now;
            preset.LastUpdatedAt = now;
            preset.Devices.ForEach(device => device.Id = Guid.NewGuid().ToString());

            await _repository.AddAsync(preset, cancellationToken);

            return preset.ToPresetResponseDto();
        }
    }
}