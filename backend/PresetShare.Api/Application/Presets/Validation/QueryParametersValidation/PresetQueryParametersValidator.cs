using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation.QueryParametersValidation
{
    public sealed class BasePresetQueryParametersValidator : AbstractValidator<BasePresetQueryParameters>
    {
        private static readonly string[] AllowedSortFields = ["Name", "CreatedAt", "LastUpdatedAt"];

        public BasePresetQueryParametersValidator()
        {
            RuleFor(parameters => parameters.Search)
                .MaximumLength(200);

            RuleFor(parameters => parameters.Tag)
                .MaximumLength(50);

            RuleFor(parameters => parameters.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(parameters => parameters.PageSize)
                .InclusiveBetween(1, 50);

            RuleFor(parameters => parameters.SortBy)
                .Must(field => AllowedSortFields.Contains(field!.Trim(), StringComparer.OrdinalIgnoreCase))
                .WithMessage($"SortBy can only be one of: {string.Join(", ", AllowedSortFields)}.")
                .When(parameters => !string.IsNullOrWhiteSpace(parameters.SortBy));
        }
    }

    public sealed class PublicPresetQueryParametersValidator : AbstractValidator<PublicPresetQueryParameters>
    {
        public PublicPresetQueryParametersValidator()
        {
            Include(new BasePresetQueryParametersValidator());
        }
    }

    public sealed class MyPresetQueryParametersValidator : AbstractValidator<MyPresetQueryParameters>
    {
        public MyPresetQueryParametersValidator()
        {
            Include(new BasePresetQueryParametersValidator());
        }
    }

    public sealed class AdminPresetQueryParametersValidator : AbstractValidator<AdminPresetQueryParameters>
    {
        public AdminPresetQueryParametersValidator()
        {
            Include(new BasePresetQueryParametersValidator());
        }
    }


}
