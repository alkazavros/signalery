using FluentValidation.TestHelper;
using PresetShare.Api.Application.Devices.Validation.QueryParametersValidation;
using PresetShare.Api.Tests.TestData.Devices;

namespace PresetShare.Api.Tests.Application.Devices.Validation
{
    public class DeviceQueryParametersValidatorTests
    {
        private readonly DeviceQueryParametersValidator _validator;

        public DeviceQueryParametersValidatorTests()
        {
            _validator = new DeviceQueryParametersValidator();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void PageNumber_WhenLessThanOne_ShouldHaveValidationError(int invalidPageNumber)
        {
            var parameters = DeviceTestData.CreateQueryParameters(pageNumber: invalidPageNumber);

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(100)]
        public void PageNumber_WhenOneOrGreater_ShouldNotHaveValidationError(int validPageNumber)
        {
            var parameters = DeviceTestData.CreateQueryParameters(pageNumber: validPageNumber);

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(51)]
        [InlineData(1000)]
        public void PageSize_WhenOutsideAllowedRange_ShouldHaveValidationError(int invalidPageSize)
        {
            var parameters = DeviceTestData.CreateQueryParameters(pageSize: invalidPageSize);

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(20)]
        [InlineData(50)]
        public void PageSize_WhenWithinAllowedRange_ShouldNotHaveValidationError(int validPageSize)
        {
            var parameters = DeviceTestData.CreateQueryParameters(pageSize: validPageSize);

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
        }

        [Theory]
        [InlineData("Delay")]
        [InlineData("delay")]
        [InlineData("DELAY")]
        [InlineData(null)]
        public void Type_WhenValidEnumOrEmpty_ShouldNotHaveValidationError(string? validType)
        {
            var parameters = DeviceTestData.CreateQueryParameters(type: validType);

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.Type);
        }

        [Theory]
        [InlineData("NotAnEffect")]
        [InlineData("Distortion123")]
        public void Type_WhenInvalidEnum_ShouldHaveValidationError(string invalidType)
        {
            var parameters = DeviceTestData.CreateQueryParameters(type: invalidType);

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.Type);
        }

        [Fact]
        public void Search_WhenExceedsMaxCharacters_ShouldHaveValidationError()
        {
            var longSearch = new string('a', 101);
            var parameters = DeviceTestData.CreateQueryParameters(search: longSearch);

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.Search);
        }
    }
}
