using FluentValidation;
using FluentValidation.Results;
using Moq;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Domain.Presets;
using static PresetShare.Api.Tests.TestData.Presets.PresetCreateRequestTestData;

namespace PresetShare.Api.Tests.Application.Presets.Services
{
    public class PresetServiceTests
    {
        private readonly Mock<IPresetRepository> _repositoryMock = new();
        private readonly Mock<IValidator<PresetCreateRequest>> _shapeValidatorMock = new();
        private readonly Mock<IPresetConsistencyValidator> _consistencyValidatorMock = new();

        private readonly PresetService _sut;

        public PresetServiceTests()
        {
            _sut = new PresetService(
                _repositoryMock.Object,
                _shapeValidatorMock.Object,
                _consistencyValidatorMock.Object);
        }

        [Fact]
        public async Task CreatePresetAsync_WhenShapeValidationFails_ShouldNotCallConsistencyValidatorOrRepository()
        {
            // Arrange
            var request = CreateEmptyRequest();

            _shapeValidatorMock
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetCreateRequest>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ValidationException("Shape validation failed"));

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _sut.CreatePresetAsync(request));

            _consistencyValidatorMock.Verify(c => c.ValidateAsync(It.IsAny<PresetCreateRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreatePresetAsync_WhenRequestIsValid_ShouldSetMetadataAndSaveToRepository()
        {
            // Arrange
            var request = CreateEmptyRequest();

            _shapeValidatorMock
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<PresetCreateRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            _consistencyValidatorMock
                .Setup(c => c.ValidateAsync(request, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            Preset savedPreset = null!;
            _repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()))
                .Callback<Preset, CancellationToken>((preset, _) => savedPreset = preset)
                .Returns(Task.CompletedTask);

            // Act
            var response = await _sut.CreatePresetAsync(request);

            // Assert
            Assert.NotNull(response);

            Assert.NotEqual(default, savedPreset.CreatedAt);
            Assert.NotEqual(default, savedPreset.LastUpdatedAt);
            Assert.All(savedPreset.Devices, device => Assert.False(string.IsNullOrWhiteSpace(device.Id)));

            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Preset>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
