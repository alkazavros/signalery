using FluentValidation;
using FluentValidation.Results;
using MongoDB.Driver;
using Moq;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Models;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Domain.Presets;
using PresetShare.Api.Tests.TestData.Presets;

namespace PresetShare.Api.Tests.Application.Presets.Services
{
    public class PresetServiceTests
    {
        private readonly Mock<IPresetRepository> _repository;
        private readonly Mock<IValidator<PresetSaveRequest>> _validator;
        private readonly Mock<IValidator<BasePresetQueryParameters>> _queryParametersValidator;
        private readonly Mock<IPresetConsistencyValidator> _consistencyValidator;
        private readonly Mock<ICurrentUserService> _currentUserService;

        private readonly PresetService _presetService;

        public PresetServiceTests()
        {
            _repository = new Mock<IPresetRepository>();
            _validator = new Mock<IValidator<PresetSaveRequest>>();
            _queryParametersValidator = new Mock<IValidator<BasePresetQueryParameters>>();
            _consistencyValidator = new Mock<IPresetConsistencyValidator>();
            _currentUserService = new Mock<ICurrentUserService>();

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetSaveRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            _consistencyValidator
                .Setup(v => v.ValidateAsync(It.IsAny<PresetSaveRequest>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            _presetService = new PresetService(
                _repository.Object,
                _validator.Object,
                _queryParametersValidator.Object,
                _consistencyValidator.Object,
                _currentUserService.Object);
        }

        [Fact]
        public async Task GetPresetByIdAsync_WhenPresetIsPublished_ReturnsPresetResponse()
        {
            var preset = PresetTestData.CreateValidPreset();
            preset.IsPublished = true;

            _repository
                .Setup(r => r.GetByIdAsync(preset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(preset);

            var result = await _presetService.GetPresetByIdAsync(preset.Id);

            Assert.NotNull(result);
            Assert.Equal(preset.Id, result.Id);
            Assert.Equal(preset.Name, result.Name);
        }

        [Fact]
        public async Task GetPresetByIdAsync_WhenPresetDoesNotExist_ThrowsNotFoundException()
        {
            _repository
                .Setup(r => r.GetByIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Preset?)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _presetService.GetPresetByIdAsync("non-existing-id"));
        }

        [Fact]
        public async Task GetPresetByIdAsync_WhenPresetIsDraftAndUserIsOwner_ReturnsPresetResponse()
        {
            var preset = PresetTestData.CreateValidPreset();
            preset.IsPublished = false;

            _currentUserService.Setup(u => u.UserId).Returns(preset.UserId);
            _currentUserService.Setup(u => u.IsInRole("Admin")).Returns(false);

            _repository
                .Setup(r => r.GetByIdAsync(preset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(preset);

            var result = await _presetService.GetPresetByIdAsync(preset.Id);

            Assert.NotNull(result);
            Assert.Equal(preset.Id, result.Id);
        }

        [Fact]
        public async Task GetPresetByIdAsync_WhenPresetIsDraftAndUserIsAdmin_ReturnsPresetResponse()
        {
            var preset = PresetTestData.CreateValidPreset();
            preset.IsPublished = false;

            _currentUserService.Setup(u => u.UserId).Returns("another-user-id");
            _currentUserService.Setup(u => u.IsInRole("Admin")).Returns(true);

            _repository
                .Setup(r => r.GetByIdAsync(preset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(preset);

            var result = await _presetService.GetPresetByIdAsync(preset.Id);

            Assert.NotNull(result);
            Assert.Equal(preset.Id, result.Id);
        }

        [Fact]
        public async Task GetPresetByIdAsync_WhenPresetIsDraftAndUserIsStranger_ThrowsNotFoundException()
        {
            var preset = PresetTestData.CreateValidPreset();
            preset.IsPublished = false;

            _currentUserService.Setup(u => u.UserId).Returns("stranger-user-id");
            _currentUserService.Setup(u => u.IsInRole("Admin")).Returns(false);

            _repository
                .Setup(r => r.GetByIdAsync(preset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(preset);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _presetService.GetPresetByIdAsync(preset.Id));
        }

        [Fact]
        public async Task CreatePresetAsync_WhenRequestIsValid_SavesPresetWithGeneratedIdsAndCurrentUser()
        {
            var request = PresetSaveRequestTestData.CreateValidPresetSaveRequest();
            var currentUserId = "creator-user-id";
            _currentUserService.Setup(u => u.UserId).Returns(currentUserId);

            Preset? savedPreset = null;
            _repository
                .Setup(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()))
                .Callback<Preset, CancellationToken>((p, _) => savedPreset = p)
                .Returns(Task.CompletedTask);

            var result = await _presetService.CreatePresetAsync(request);

            Assert.NotNull(result);
            Assert.NotNull(savedPreset);
            Assert.Equal(currentUserId, savedPreset.UserId);
            Assert.NotEmpty(savedPreset.Devices);
            Assert.All(savedPreset.Devices, d => Assert.True(Guid.TryParse(d.Id, out _)));
            _repository.Verify(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreatePresetAsync_WhenUserIsNotAuthorized_ThrowsUnauthorizedException()
        {
            var request = PresetSaveRequestTestData.CreateValidPresetSaveRequest();
            _currentUserService.Setup(u => u.UserId).Returns((string?)null);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _presetService.CreatePresetAsync(request));

            _repository.Verify(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreatePresetAsync_WhenValidationFails_ThrowsValidationExceptionAndDoesNotSave()
        {
            var request = PresetSaveRequestTestData.CreateEmptyPresetSaveRequest() with
            {
                Name = ""
            };
            var validationFailures = new List<ValidationFailure>
            {
                new("Name", "Name is required")
            };

            _validator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetSaveRequest>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ValidationException("Validation Exception", validationFailures));

            var exception = await Assert.ThrowsAsync<ValidationException>(() =>
                _presetService.CreatePresetAsync(request));

            Assert.Single(exception.Errors);
            Assert.Contains(exception.Errors, e => e.PropertyName == "Name");

            _repository.Verify(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenUserIsOwner_UpdatesAndPreservesCreationDate()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            var request = PresetSaveRequestTestData.CreateValidPresetSaveRequest();

            _currentUserService.Setup(u => u.UserId).Returns(existingPreset.UserId);

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            Preset? updatedPreset = null;
            _repository
                .Setup(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()))
                .Callback<Preset, CancellationToken>((p, _) => updatedPreset = p)
                .ReturnsAsync(true);

            var result = await _presetService.UpdatePresetAsync(existingPreset.Id, request);

            Assert.NotNull(result);
            Assert.NotNull(updatedPreset);
            Assert.Equal(existingPreset.CreatedAt, updatedPreset.CreatedAt);
            Assert.Equal(existingPreset.UserId, updatedPreset.UserId);
            Assert.Equal(existingPreset.Id, updatedPreset.Id);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenUserIsNotOwner_ThrowsForbiddenException()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            var request = PresetSaveRequestTestData.CreateValidPresetSaveRequest();

            _currentUserService.Setup(u => u.UserId).Returns("another-user-id");

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                _presetService.UpdatePresetAsync(existingPreset.Id, request));

            _repository.Verify(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenRepositoryReturnsFalse_ThrowsNotFoundException()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            var request = PresetSaveRequestTestData.CreateValidPresetSaveRequest();

            _currentUserService.Setup(u => u.UserId).Returns(existingPreset.UserId);

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            _repository
                .Setup(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _presetService.UpdatePresetAsync(existingPreset.Id, request));
        }

        [Fact]
        public async Task DeletePresetAsync_WhenUserIsOwner_DeletesPresetSuccessfully()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            _currentUserService.Setup(u => u.UserId).Returns(existingPreset.UserId);

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            _repository
                .Setup(r => r.DeleteAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _presetService.DeletePresetAsync(existingPreset.Id);

            _repository.Verify(r => r.DeleteAsync(existingPreset.Id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeletePresetAsync_WhenUserIsNotOwner_ThrowsForbiddenException()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            _currentUserService.Setup(u => u.UserId).Returns("not-an-owner-id");

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                _presetService.DeletePresetAsync(existingPreset.Id));

            _repository.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task PublishPresetAsync_WhenCalledByOwner_CallsRepositoryWithPublishedTrue()
        {
            var existingPreset = PresetTestData.CreateValidPreset();
            _currentUserService.Setup(u => u.UserId).Returns(existingPreset.UserId);

            _repository
                .Setup(r => r.GetByIdAsync(existingPreset.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            _repository
                .Setup(r => r.SetPublicationStatusAsync(existingPreset.Id, true, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _presetService.PublishPresetAsync(existingPreset.Id);

            _repository.Verify(r => r.SetPublicationStatusAsync(existingPreset.Id, true, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllPresetsByUserAsync_WhenUserIsAuthorized_ReturnsOnlyUserPresets()
        {
            var userId = "my-user-id";
            _currentUserService.Setup(u => u.UserId).Returns(userId);

            var parameters = PresetTestData.CreateMyQueryParameters();

            var criteria = PresetTestData.CreateFilterCriteria() with
            {
                UserId = userId
            };

            var userPresets = new List<Preset>
            {
                PresetTestData.CreateValidPreset(),
                PresetTestData.CreateValidPresetWithTwoDevices()
            };

            PresetFilterCriteria? captured = null;

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<PresetFilterCriteria>(), It.IsAny<CancellationToken>()))
                .Callback<PresetFilterCriteria, CancellationToken>((c, _) => captured = c)
                .ReturnsAsync((userPresets, userPresets.Count));

            var result = await _presetService.GetAllPresetsByUserAsync(parameters, CancellationToken.None);

            Assert.NotNull(result);
            Assert.NotNull(captured);
            Assert.Equal(userId, captured.UserId);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(2, result.TotalCount);
            _repository.Verify(r => r.GetPagedAsync(criteria, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllPublicPresetsAsync_WhenRepositoryThrows_PropagatesException()
        {
            var parameters = PresetTestData.CreatePublicQueryParameters();
            var criteria = PresetTestData.CreateFilterCriteria() with
            {
                IsPublished = true
            };

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<PresetFilterCriteria>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new MongoException("Mongo Exception"));

            await Assert.ThrowsAsync<MongoException>
                (() => _presetService.GetAllPublicPresetsAsync(parameters, CancellationToken.None));

            _repository
                .Verify(r => r.GetPagedAsync(criteria, CancellationToken.None), Times.Once);
        }

        [Fact]
        public async Task GetAllPublicPresetsAsync_ValidParameters_AppliesPublishedFilterAndCalculatesPagination()
        {
            var parameters = PresetTestData.CreatePublicQueryParameters() with
            {
                Search = "    search  ",
                Tag = "   tag ",
                PageNumber = 3,
                PageSize = 10
            };

            PresetFilterCriteria? captured = null;

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<PresetFilterCriteria>(), It.IsAny<CancellationToken>()))
                .Callback<PresetFilterCriteria, CancellationToken>((c, _) => captured = c)
                .ReturnsAsync((Array.Empty<Preset>(), 0));

            var result = await _presetService.GetAllPublicPresetsAsync(parameters, CancellationToken.None);

            _repository
                .Verify(r => r.GetPagedAsync(It.IsAny<PresetFilterCriteria>(), It.IsAny<CancellationToken>()), Times.Once);

            Assert.NotNull(result);
            Assert.NotNull(captured);
            Assert.True(captured.IsPublished);
            Assert.Equal("search", captured.Search);
            Assert.Equal("tag", captured.Tag);
            Assert.Equal(20, captured.Skip);
            Assert.Equal(10, captured.Take);
        }

        [Fact]
        public async Task GetAllPresetsForAdminAsync_CustomFiltersProvided_PassesAdminCriteriaDirectly()
        {
            var userId = PresetTestData.UserId;
            var parameters = PresetTestData.CreateAdminQueryParameters() with
            {
                UserId = userId,
                IsPublished = false
            };

            PresetFilterCriteria? captured = null;

            _repository
                .Setup(r => r.GetPagedAsync(It.IsAny<PresetFilterCriteria>(), It.IsAny<CancellationToken>()))
                .Callback<PresetFilterCriteria, CancellationToken>((c, _) => captured = c)
                .ReturnsAsync((Array.Empty<Preset>(), 0));

            var result = await _presetService.GetAllPresetsForAdminAsync(parameters, CancellationToken.None);

            Assert.NotNull(result);
            Assert.NotNull(captured);
            Assert.False(captured.IsPublished);
            Assert.Equal(userId, captured.UserId);
        }
    }
}
