using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Validation.UpdateRequestValidation
{
    public sealed class BoolParameterUpdateRequestValidator : AbstractValidator<BoolParameterUpdateRequest>
    {
        public BoolParameterUpdateRequestValidator()
        {
            RuleFor(parameter => parameter.Key)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.TrueLabel)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.FalseLabel)
                .NotEmpty()
                .MaximumLength(100)
                .NotEqual(parameter => parameter.TrueLabel, StringComparer.OrdinalIgnoreCase);
        }
    }
}
