using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;

namespace PresetShare.Api.Application.Presets.Services
{
    public sealed class PresetService : IPresetService
    {
        private readonly IPresetRepository _repository;
        private readonly IValidator<PresetSaveRequest> _validator;
        private readonly IPresetConsistencyValidator _consistencyValidator;

        public PresetService(
            IPresetRepository repository, 
            IValidator<PresetSaveRequest> validator,
            IPresetConsistencyValidator consistencyValidator)
        {
            _repository = repository;
            _validator = validator;
            _consistencyValidator = consistencyValidator;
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

        public async Task<PresetResponse> CreatePresetAsync(PresetSaveRequest request, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            await _consistencyValidator.ValidateAsync(request, cancellationToken);

            var preset = request.ToPreset();

            var now = DateTime.UtcNow;

            preset.CreatedAt = now;
            preset.LastUpdatedAt = now;
            preset.Devices.ForEach(device => device.Id = Guid.NewGuid().ToString());

            await _repository.AddAsync(preset, cancellationToken);

            return preset.ToPresetResponseDto();
        }

        public async Task<PresetResponse?> UpdatePresetAsync(string id, PresetSaveRequest request, CancellationToken cancellationToken = default)
        {
            var existingPreset = await _repository.GetByIdAsync(id, cancellationToken);

            if (existingPreset is null)
            {
                return null;
            }

            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            await _consistencyValidator.ValidateAsync(request, cancellationToken);

            var preset = request.ToPreset();

            preset.Id = id;
            preset.CreatedAt = existingPreset.CreatedAt;
            preset.LastUpdatedAt = DateTime.UtcNow;
            preset.Devices.ForEach(device => device.Id = Guid.NewGuid().ToString());

            var isUpdated = await _repository.UpdateAsync(preset, cancellationToken);

            if (!isUpdated)
            {
                return null;
            }

            return preset.ToPresetResponseDto();
        }

        public async Task<bool> DeletePresetAsync(string id, CancellationToken cancellationToken = default)
        {
            var isDeleted = await _repository.DeleteAsync(id, cancellationToken);

            return isDeleted;
        }

        public async Task<bool> PublishPresetAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _repository.SetPublicationStatusAsync(id, isPublished: true, cancellationToken);
        }

        public async Task<bool> UnpublishPresetAsync(string id, CancellationToken cancellationToken = default)
        {
            return await _repository.SetPublicationStatusAsync(id, isPublished: false, cancellationToken);
        }
    }
}