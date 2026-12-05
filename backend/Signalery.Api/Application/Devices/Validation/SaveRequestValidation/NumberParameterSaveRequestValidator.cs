using FluentValidation;
using Signalery.Api.Application.Devices.DTO;
using Signalery.Api.Domain.Devices;

namespace Signalery.Api.Application.Devices.Validation.SaveRequestValidation
{
    public sealed class NumberParameterSaveRequestValidator : AbstractValidator<NumberParameterSaveRequest>
    {
        public NumberParameterSaveRequestValidator()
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
