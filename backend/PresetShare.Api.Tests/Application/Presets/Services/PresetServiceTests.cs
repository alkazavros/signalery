using FluentValidation;
using FluentValidation.Results;
using Moq;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Domain.Presets;
using PresetShare.Api.Tests.TestData.Presets;

namespace PresetShare.Api.Tests.Application.Presets.Services
{
    public class PresetServiceTests
    {
        private readonly Mock<IPresetRepository> _repository;
        private readonly Mock<IValidator<PresetSaveRequest>> _validator;
        private readonly Mock<IPresetConsistencyValidator> _consistencyValidator;
        private readonly Mock<ICurrentUserService> _currentUserService;

        private readonly PresetService _presetService;

        public PresetServiceTests()
        {
            _repository = new Mock<IPresetRepository>();
            _validator = new Mock<IValidator<PresetSaveRequest>>();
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

            var userPresets = new List<Preset>
            {
                PresetTestData.CreateValidPreset(),
                PresetTestData.CreateValidPresetWithTwoDevices()
            };

            _repository
                .Setup(r => r.GetAllByUserIdAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(userPresets);

            var result = await _presetService.GetAllPresetsByUserAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            _repository.Verify(r => r.GetAllByUserIdAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
