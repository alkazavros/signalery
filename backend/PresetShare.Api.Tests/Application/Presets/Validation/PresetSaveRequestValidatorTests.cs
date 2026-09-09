using FluentValidation.TestHelper;
using PresetShare.Api.Application.Presets.Validation.SaveRequestValidation;
using static PresetShare.Api.Tests.TestData.Presets.PresetSaveRequestTestData;

namespace PresetShare.Api.Tests.Application.Presets.Validation
{
    public class PresetSaveRequestValidatorTests
    {
        private readonly PresetSaveRequestValidator _validator;

        public PresetSaveRequestValidatorTests()
        {
            _validator = new PresetSaveRequestValidator();
        }

        [Fact]
        public void Validate_WhenRequestIsValid_ShouldNotHaveAnyValidationErrors()
        {
            var request = CreateValidPresetSaveRequest();

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validate_WhenDevicePositionsHaveGaps_ShouldHaveValidationError()
        {
            var request = CreateRequestWithPositionGap();

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Devices)
                  .WithErrorMessage("'Devices' must contain position numbers with no gaps.");
        }

        [Fact]
        public void Validate_WhenDeviceIdIsNotValidObjectId_ShouldHaveValidationError()
        {
            var request = CreateRequestWithInvalidDeviceId();

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor("Devices[0].DeviceId")
                  .WithErrorMessage("'Device Id' must be a valid ObjectId.");
        }

        [Fact]
        public void Validate_WhenTagsContainDuplicates_ShouldHaveValidationError()
        {
            var request = CreateValidPresetSaveRequest() with
            {
                Tags =
                [
                     "rock", "Rock", "lead"
                ]
            };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Tags)
                  .WithErrorMessage("'Tags' must contain distinct 'Tags'.");
        }
    }
}
