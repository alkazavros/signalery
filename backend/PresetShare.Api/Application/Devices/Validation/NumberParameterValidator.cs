using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Validation
{
    public sealed class NumberParameterValidator : AbstractValidator<NumberParameterCreateRequest> 
    {
        public NumberParameterValidator()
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
                .MaximumLength(20);
        }
    }
}
