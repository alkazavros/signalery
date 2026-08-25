using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Validation.UpdateRequestValidation
{
    public sealed class NumberParameterUpdateRequestValidator : AbstractValidator<NumberParameterUpdateRequest>
    {
        public NumberParameterUpdateRequestValidator()
        {
            RuleFor(parameter => parameter.Key)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.MaxValue)
                .GreaterThan(parameter => parameter.MinValue);

            RuleFor(parameter => parameter.DefaultValue)
                .GreaterThanOrEqualTo(parameter => parameter.MinValue)
                .LessThanOrEqualTo(parameter => parameter.MaxValue);

            RuleFor(parameter => parameter.Step)
                .NotNull()
                .GreaterThan(0);

            RuleFor(parameter => parameter.Unit)
                .NotEmpty()
                .IsEnumName(typeof(NumberParameterUnit), caseSensitive: false);
        }
    }
}
