using FluentValidation;
using FluentValidation.Results;
using Moq;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Domain.Presets;
using PresetShare.Api.Tests.TestData.Presets;

namespace PresetShare.Api.Tests.Application.Presets.Services
{
    public class PresetServiceUpdateDeleteTests
    {
        private readonly Mock<IPresetRepository> _repositoryMock = new();
        private readonly Mock<IValidator<PresetSaveRequest>> _validatorMock = new();
        private readonly Mock<IPresetConsistencyValidator> _consistencyValidatorMock = new();

        private readonly PresetService _sut;

        public PresetServiceUpdateDeleteTests()
        {
            _sut = new PresetService(
                _repositoryMock.Object,
                _validatorMock.Object,
                _consistencyValidatorMock.Object);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenPresetNotFound_ShouldReturnNullWithoutValidation()
        {
            var request = PresetCreateRequestTestData.CreateValidRequest();
            _repositoryMock
                .Setup(r => r.GetByIdAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Preset?)null);

            var result = await _sut.UpdatePresetAsync(PresetTestData.PresetId, request);

            Assert.Null(result);
            _validatorMock.Verify(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetSaveRequest>>(), It.IsAny<CancellationToken>()), Times.Never);
            _consistencyValidatorMock.Verify(c => c.ValidateAsync(It.IsAny<PresetSaveRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenShapeValidationFails_ShouldThrowExceptionAndNotUpdate()
        {
            var request = PresetCreateRequestTestData.CreateValidRequest();
            var existingPreset = PresetTestData.CreateValidPreset();

            _repositoryMock
                .Setup(r => r.GetByIdAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            _validatorMock
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetSaveRequest>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ValidationException("Name is required"));

            await Assert.ThrowsAsync<ValidationException>(() => _sut.UpdatePresetAsync(PresetTestData.PresetId, request));
            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePresetAsync_WhenValid_ShouldPreserveCreatedAtAndCallRepository()
        {
            var originalCreatedAt = DateTime.UtcNow.AddMonths(-1);
            var existingPreset = PresetTestData.CreateValidPreset();
            existingPreset.CreatedAt = originalCreatedAt;

            var request = PresetCreateRequestTestData.CreateValidRequest() with
            {
                Name = "UpdatedName"
            };

            _repositoryMock
                .Setup(r => r.GetByIdAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingPreset);

            _validatorMock
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetSaveRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            _consistencyValidatorMock
                .Setup(c => c.ValidateAsync(request, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            Preset? savedPreset = null;
            _repositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()))
                .Callback<Preset, CancellationToken>((preset, _) => savedPreset = preset)
                .ReturnsAsync(true);

            var result = await _sut.UpdatePresetAsync(PresetTestData.PresetId, request);

            Assert.NotNull(result);
            Assert.NotNull(savedPreset);
            Assert.Equal(PresetTestData.PresetId, savedPreset.Id);
            Assert.Equal(originalCreatedAt, savedPreset.CreatedAt);
            Assert.True(savedPreset.LastUpdatedAt > originalCreatedAt);
            Assert.All(savedPreset.Devices, d => Assert.False(string.IsNullOrWhiteSpace(d.Id)));
        }

        [Fact]
        public async Task DeletePresetAsync_WhenRepositoryReturnsTrue_ShouldReturnTrue()
        {
            _repositoryMock
                .Setup(r => r.DeleteAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _sut.DeletePresetAsync(PresetTestData.PresetId);

            Assert.True(result);
            _repositoryMock.Verify(r => r.DeleteAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeletePresetAsync_WhenRepositoryReturnsFalse_ShouldReturnFalse()
        {
            _repositoryMock
                .Setup(r => r.DeleteAsync(PresetTestData.PresetId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _sut.DeletePresetAsync(PresetTestData.PresetId);

            Assert.False(result);
        }

        [Fact]
        public async Task PublishPresetAsync_ShouldCallRepositoryWithTrueFlag()
        {
            _repositoryMock
                .Setup(r => r.SetPublicationStatusAsync(PresetTestData.PresetId, true, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _sut.PublishPresetAsync(PresetTestData.PresetId);

            Assert.True(result);
            _repositoryMock.Verify(r => r.SetPublicationStatusAsync(PresetTestData.PresetId, true, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UnpublishPresetAsync_ShouldCallRepositoryWithFalseFlag()
        {
            _repositoryMock
                .Setup(r => r.SetPublicationStatusAsync(PresetTestData.PresetId, false, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _sut.UnpublishPresetAsync(PresetTestData.PresetId);

            Assert.True(result);
            _repositoryMock.Verify(r => r.SetPublicationStatusAsync(PresetTestData.PresetId, false, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
