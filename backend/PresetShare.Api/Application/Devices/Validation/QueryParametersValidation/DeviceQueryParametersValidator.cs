using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Validation.QueryParametersValidation
{
    public sealed class DeviceQueryParametersValidator : AbstractValidator<DeviceQueryParameters>
    {
        private static readonly string[] AllowedSortFields = ["Model", "Brand", "Type", "FormFactor"];
        public DeviceQueryParametersValidator()
        {
            RuleFor(parameters => parameters.Search)
                .MaximumLength(100);

            RuleFor(parameters => parameters.Model)
                .MaximumLength(100);

            RuleFor(parameters => parameters.Brand)
                .MaximumLength(100);

            RuleFor(parameters => parameters.Type)
                .IsEnumName(typeof(DeviceType), caseSensitive: false);

            RuleFor(parameters => parameters.FormFactor)
                .IsEnumName(typeof(DeviceFormFactor), caseSensitive: false);

            RuleFor(parameters => parameters.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(parameters => parameters.PageSize)
                .InclusiveBetween(1, 50);

            RuleFor(parameters => parameters.SortBy)
                .Must(field => string.IsNullOrEmpty(field) || AllowedSortFields.Contains(field, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"SortBy can only be one of: {string.Join(", ", AllowedSortFields)}.");
        }
    }
}
