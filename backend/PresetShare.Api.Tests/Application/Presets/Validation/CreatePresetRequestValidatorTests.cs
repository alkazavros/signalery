using FluentValidation.TestHelper;
using PresetShare.Api.Application.Presets.Validation.CreateRequestValidation;
using static PresetShare.Api.Tests.TestData.Presets.PresetCreateRequestTestData;

namespace PresetShare.Api.Tests.Application.Presets.Validation
{
    public class CreatePresetRequestValidatorTests
    {
        private readonly PresetCreateRequestValidator _validator;

        public CreatePresetRequestValidatorTests()
        {
            _validator = new PresetCreateRequestValidator();
        }

        [Fact]
        public void Validate_WhenRequestIsValid_ShouldNotHaveAnyValidationErrors()
        {
            // Arrange
            var request = CreateValidRequest();

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenDevicePositionsHaveGaps_ShouldHaveValidationError()
        {
            // Arrange
            var request = CreateRequestWithPositionGap();

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Devices)
                  .WithErrorMessage("'Devices' must contain position numbers with no gaps.");
        }

        [Fact]
        public void Validate_WhenDeviceIdIsNotValidObjectId_ShouldHaveValidationError()
        {
            // Arrange:
            var request = CreateRequestWithInvalidDeviceId();

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor("Devices[0].DeviceId")
                  .WithErrorMessage("'Device Id' must be a valid ObjectId.");
        }

        [Fact]
        public void Validate_WhenTagsContainDuplicates_ShouldHaveValidationError()
        {
            // Arrange
            var request = CreateValidRequest() with
            {
                Tags =
                [
                     "rock", "Rock", "lead"
                ]
            };

            // Act
            var result = _validator.TestValidate(request);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Tags)
                  .WithErrorMessage("'Tags' must contain distinct 'Tags'.");
        }
    }
}
