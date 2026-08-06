using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation
{
    public class CreateParameterValueRequestValidator : AbstractValidator<ParameterValueCreateRequest>
    {
        public CreateParameterValueRequestValidator()
        {
            RuleFor(pv => pv.Key)
                .NotEmpty()
                .MaximumLength(100);
        }
    }

    public class CreateNumberParameterValueRequestValidator : AbstractValidator<NumberParameterValueCreateRequest>
    {
        public CreateNumberParameterValueRequestValidator()
        {
            Include(new CreateParameterValueRequestValidator());

            RuleFor(x => x.Value)
                .InclusiveBetween(-1000, 1000)
                .Must(value => !double.IsNaN(value) && !double.IsInfinity(value))
                .WithMessage("'{PropertyName}' must not contain NaN or Infinity values. You entered: {PropertyValue}.");
        }
    }

    public class CreateBoolParameterValueRequestValidator : AbstractValidator<BoolParameterValueCreateRequest>
    {
        public CreateBoolParameterValueRequestValidator()
        {
            Include(new CreateParameterValueRequestValidator());
        }
    }

    public class CreateEnumParameterValueRequestValidator : AbstractValidator<EnumParameterValueCreateRequest>
    {
        public CreateEnumParameterValueRequestValidator()
        {
            Include(new CreateParameterValueRequestValidator());

            RuleFor(x => x.Value)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
