using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation.SaveRequestValidation
{
    public class ParameterValueSaveRequestValidator : AbstractValidator<ParameterValueSaveRequest>
    {
        public ParameterValueSaveRequestValidator()
        {
            RuleFor(pv => pv.Key)
                .NotEmpty()
                .MaximumLength(100);
        }
    }

    public class NumberParameterValueSaveRequestValidator : AbstractValidator<NumberParameterValueSaveRequest>
    {
        public NumberParameterValueSaveRequestValidator()
        {
            Include(new ParameterValueSaveRequestValidator());

            RuleFor(x => x.Value)
                .InclusiveBetween(-1000, 1000)
                .Must(value => !double.IsNaN(value) && !double.IsInfinity(value))
                .WithMessage("'{PropertyName}' must not contain NaN or Infinity values. You entered: {PropertyValue}.");
        }
    }

    public class BoolParameterValueSaveRequestValidator : AbstractValidator<BoolParameterValueSaveRequest>
    {
        public BoolParameterValueSaveRequestValidator()
        {
            Include(new ParameterValueSaveRequestValidator());
        }
    }

    public class EnumParameterValueSaveRequestValidator : AbstractValidator<EnumParameterValueSaveRequest>
    {
        public EnumParameterValueSaveRequestValidator()
        {
            Include(new ParameterValueSaveRequestValidator());

            RuleFor(x => x.Value)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
