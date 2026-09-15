using FluentValidation.TestHelper;
using PresetShare.Api.Application.Presets.DTO;
using PresetShare.Api.Application.Presets.Validation.QueryParametersValidation;

namespace PresetShare.Api.Tests.Application.Presets.Validation
{
    public class BasePresetQueryParametersValidatorTests
    {
        private readonly BasePresetQueryParametersValidator _validator;

        public BasePresetQueryParametersValidatorTests()
        {
            _validator = new BasePresetQueryParametersValidator();
        }

        private sealed record TestPresetQueryParameters : BasePresetQueryParameters;

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(100)]
        public void PageNumber_WhenOneOrGreater_ShouldNotHaveValidationError(int pageNumber)
        {
            var parameters = new TestPresetQueryParameters { PageNumber = pageNumber };

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-50)]
        public void PageNumber_WhenLessThanOne_ShouldHaveValidationError(int pageNumber)
        {
            var parameters = new TestPresetQueryParameters { PageNumber = pageNumber };

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.PageNumber);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(20)]
        [InlineData(50)]
        public void PageSize_WhenWithinAllowedRange_ShouldNotHaveValidationError(int pageSize)
        {
            var parameters = new TestPresetQueryParameters { PageSize = pageSize };

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(51)]
        [InlineData(100)]
        public void PageSize_WhenOutsideAllowedRange_ShouldHaveValidationError(int pageSize)
        {
            var parameters = new TestPresetQueryParameters { PageSize = pageSize };

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Fact]
        public void Search_WhenExceedsMaxLength_ShouldHaveValidationError()
        {
            var parameters = new TestPresetQueryParameters { Search = new string('a', 201) };

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.Search);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("ambient reverb preset")]
        public void Search_WhenValidOrEmpty_ShouldNotHaveValidationError(string? search)
        {
            var parameters = new TestPresetQueryParameters { Search = search };

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.Search);
        }

        [Fact]
        public void Tag_WhenExceedsMaxLength_ShouldHaveValidationError()
        {
            var parameters = new TestPresetQueryParameters { Tag = new string('t', 51) };

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.Tag);
        }

        [Theory]
        [InlineData("Name")]
        [InlineData("name")]
        [InlineData("CreatedAt")]
        [InlineData("createdat")]
        [InlineData("LastUpdatedAt")]
        [InlineData("lastupdatedat")]
        [InlineData("  Name  ")]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void SortBy_WhenAllowedOrEmpty_ShouldNotHaveValidationError(string? sortBy)
        {
            var parameters = new TestPresetQueryParameters { SortBy = sortBy };

            var result = _validator.TestValidate(parameters);

            result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
        }

        [Theory]
        [InlineData("id")]
        [InlineData("Description")]
        [InlineData("unknown_field")]
        public void SortBy_WhenFieldIsNotAllowed_ShouldHaveValidationError(string sortBy)
        {
            var parameters = new TestPresetQueryParameters { SortBy = sortBy };

            var result = _validator.TestValidate(parameters);

            result.ShouldHaveValidationErrorFor(x => x.SortBy);
        }
    }
}
