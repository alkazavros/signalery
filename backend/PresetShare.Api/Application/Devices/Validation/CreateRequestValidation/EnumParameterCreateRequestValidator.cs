using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;

namespace PresetShare.Api.Application.Devices.Validation.CreateRequestValidation
{
    public sealed class EnumParameterCreateRequestValidator : AbstractValidator<EnumParameterCreateRequest>
    {
        public EnumParameterCreateRequestValidator()
        {
            RuleFor(parameter => parameter.Key)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(parameter => parameter.Options)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(options => options.Count > 1)
                .WithMessage("'{PropertyName}' must contain at least two options.")
                .Must(options => options.Distinct(StringComparer.OrdinalIgnoreCase).Count() == options.Count)
                .WithMessage("'{PropertyName}' must contain distinct options.");

            RuleForEach(parameter => parameter.Options)
                .NotEmpty()
                .WithMessage("'{PropertyName}' must not contain empty values.")
                .MaximumLength(100);

            RuleFor(parameter => parameter.DefaultValue)
                .NotEmpty()
                .Must((p, defValue, context) =>
                {
                    context.MessageFormatter.AppendArgument("OptionsProperty", nameof(p.Options));
                    return p.Options is not null && p.Options.Contains(defValue, StringComparer.OrdinalIgnoreCase);
                })
                .WithMessage("'{OptionsProperty}' must contain '{PropertyName}' which is '{PropertyValue}'.");
        }
    }
}
