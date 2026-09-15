using FluentValidation;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Common.Models;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Models;
using PresetShare.Api.Domain.Presets;

namespace PresetShare.Api.Application.Presets.Services
{
    public sealed class PresetService : IPresetService
    {
        private readonly IPresetRepository _repository;
        private readonly IValidator<PresetSaveRequest> _validator;
        private readonly IValidator<BasePresetQueryParameters> _queryParametersValidator;
        private readonly IPresetConsistencyValidator _consistencyValidator;
        private readonly ICurrentUserService _currentUserService;

        public PresetService(
            IPresetRepository repository,
            IValidator<PresetSaveRequest> validator,
            IValidator<BasePresetQueryParameters> queryParametersValidator,
            IPresetConsistencyValidator consistencyValidator,
            ICurrentUserService currentUserService)
        {
            _repository = repository;
            _validator = validator;
            _queryParametersValidator = queryParametersValidator;
            _consistencyValidator = consistencyValidator;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResponse<PresetResponse>> GetAllPresetsForAdminAsync(
            AdminPresetQueryParameters parameters,
            CancellationToken cancellationToken = default)
        {
            await _queryParametersValidator.ValidateAndThrowAsync(parameters, cancellationToken);

            var criteria = MapCriteria(parameters) with
            {
                UserId = NormalizeOptionalString(parameters.UserId),
                IsPublished = parameters.IsPublished
            };

            return await GetPagedPresetsAsync(
                criteria,
                parameters.PageNumber,
                parameters.PageSize,
                cancellationToken
            );
        }

        public async Task<PagedResponse<PresetResponse>> GetAllPublicPresetsAsync(
            PublicPresetQueryParameters parameters,
            CancellationToken cancellationToken = default)
        {
            await _queryParametersValidator.ValidateAndThrowAsync(parameters, cancellationToken);

            var criteria = MapCriteria(parameters) with
            {
                UserId = NormalizeOptionalString(parameters.UserId),
                IsPublished = true
            };

            return await GetPagedPresetsAsync(
                criteria,
                parameters.PageNumber,
                parameters.PageSize,
                cancellationToken
            );
        }

        public async Task<PagedResponse<PresetResponse>> GetAllPresetsByUserAsync(
            MyPresetQueryParameters parameters,
            CancellationToken cancellationToken = default)
        {
            await _queryParametersValidator.ValidateAndThrowAsync(parameters, cancellationToken);

            var criteria = MapCriteria(parameters) with
            {
                UserId = GetRequiredUserId(),
                IsPublished = parameters.IsPublished,
            };

            return await GetPagedPresetsAsync(
                criteria,
                parameters.PageNumber,
                parameters.PageSize,
                cancellationToken
            );
        }

        public async Task<PresetResponse> GetPresetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            var preset = await _repository.GetByIdAsync(id, cancellationToken);

            if (preset is null)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }

            if (!preset.IsPublished)
            {
                var isOwner = preset.UserId == _currentUserService.UserId;
                var isAdmin = _currentUserService.IsInRole("Admin");

                if (!isOwner && !isAdmin)
                {
                    throw new NotFoundException("Requested Preset could not be found");
                }
            }

            return preset.ToPresetResponseDto();
        }

        public async Task<PresetResponse> CreatePresetAsync(PresetSaveRequest request, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            await _consistencyValidator.ValidateAsync(request, cancellationToken);

            var preset = request.ToPreset();

            var now = DateTime.UtcNow;
            var currentUserId = GetRequiredUserId();

            preset.UserId = currentUserId;
            preset.CreatedAt = now;
            preset.LastUpdatedAt = now;
            preset.Devices.ForEach(device => device.Id = Guid.NewGuid().ToString());

            await _repository.AddAsync(preset, cancellationToken);

            return preset.ToPresetResponseDto();
        }

        public async Task<PresetResponse> UpdatePresetAsync(string id, PresetSaveRequest request, CancellationToken cancellationToken = default)
        {
            var existingPreset = await GetPresetWithOwnershipCheckAsync(id, cancellationToken);

            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            await _consistencyValidator.ValidateAsync(request, cancellationToken);

            var preset = request.ToPreset();

            preset.Id = id;
            preset.UserId = existingPreset.UserId;
            preset.CreatedAt = existingPreset.CreatedAt;
            preset.LastUpdatedAt = DateTime.UtcNow;
            preset.Devices.ForEach(device => device.Id = Guid.NewGuid().ToString());

            var isUpdated = await _repository.UpdateAsync(preset, cancellationToken);

            if (!isUpdated)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }

            return preset.ToPresetResponseDto();
        }

        public async Task DeletePresetAsync(string id, CancellationToken cancellationToken = default)
        {
            var existingPreset = await GetPresetWithOwnershipCheckAsync(id, cancellationToken);

            var isDeleted = await _repository.DeleteAsync(id, cancellationToken);

            if (!isDeleted)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }
        }

        public async Task PublishPresetAsync(string id, CancellationToken cancellationToken = default)
        {
            var existingPreset = await GetPresetWithOwnershipCheckAsync(id, cancellationToken);

            var isPublished = await _repository.SetPublicationStatusAsync(id, isPublished: true, cancellationToken);

            if (!isPublished)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }
        }

        public async Task UnpublishPresetAsync(string id, CancellationToken cancellationToken = default)
        {
            var existingPreset = await GetPresetWithOwnershipCheckAsync(id, cancellationToken);

            var isUnpublished = await _repository.SetPublicationStatusAsync(id, isPublished: false, cancellationToken);

            if (!isUnpublished)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }
        }

        private string GetRequiredUserId() =>
            _currentUserService.UserId ?? throw new UnauthorizedException("User is not authorized.");

        private async Task<Preset> GetPresetWithOwnershipCheckAsync(string presetId, CancellationToken cancellationToken = default)
        {
            var existingPreset = await _repository.GetByIdAsync(presetId, cancellationToken);

            if (existingPreset is null)
            {
                throw new NotFoundException("Requested Preset could not be found");
            }

            var currentUserId = GetRequiredUserId();

            if (existingPreset.UserId != currentUserId)
            {
                throw new ForbiddenException("You do not have rights to perform this action on this preset.");
            }

            return existingPreset;
        }

        private static string? NormalizeOptionalString(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private PresetFilterCriteria MapCriteria(BasePresetQueryParameters parameters)
        {
            return new PresetFilterCriteria(
                Search: NormalizeOptionalString(parameters.Search),
                DeviceId: NormalizeOptionalString(parameters.DeviceId),
                UserId: null,
                IsPublished: null,
                Tag: NormalizeOptionalString(parameters.Tag),
                SortBy: NormalizeOptionalString(parameters.SortBy),
                SortDescending: parameters.SortDescending,
                Skip: (parameters.PageNumber - 1) * parameters.PageSize,
                Take: parameters.PageSize
            );
        }

        private async Task<PagedResponse<PresetResponse>> GetPagedPresetsAsync(
            PresetFilterCriteria criteria,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var (presets, totalCount) = await _repository.GetPagedAsync(criteria, cancellationToken);

            return new PagedResponse<PresetResponse>
            (
                Items: presets.Select(preset => preset.ToPresetResponseDto()).ToList(),
                TotalCount: totalCount,
                PageNumber: pageNumber,
                PageSize: pageSize
            );
        }
    }
}
