using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation.CreateRequestValidation
{
    public class ParameterValueCreateRequestValidator : AbstractValidator<ParameterValueCreateRequest>
    {
        public ParameterValueCreateRequestValidator()
        {
            RuleFor(pv => pv.Key)
                .NotEmpty()
                .MaximumLength(100);
        }
    }

    public class NumberParameterValueCreateRequestValidator : AbstractValidator<NumberParameterValueCreateRequest>
    {
        public NumberParameterValueCreateRequestValidator()
        {
            Include(new ParameterValueCreateRequestValidator());

            RuleFor(x => x.Value)
                .InclusiveBetween(-1000, 1000)
                .Must(value => !double.IsNaN(value) && !double.IsInfinity(value))
                .WithMessage("'{PropertyName}' must not contain NaN or Infinity values. You entered: {PropertyValue}.");
        }
    }

    public class BoolParameterValueCreateRequestValidator : AbstractValidator<BoolParameterValueCreateRequest>
    {
        public BoolParameterValueCreateRequestValidator()
        {
            Include(new ParameterValueCreateRequestValidator());
        }
    }

    public class EnumParameterValueCreateRequestValidator : AbstractValidator<EnumParameterValueCreateRequest>
    {
        public EnumParameterValueCreateRequestValidator()
        {
            Include(new ParameterValueCreateRequestValidator());

            RuleFor(x => x.Value)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
