using FluentValidation;
using PresetShare.Api.Application.Devices.DTO;
using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Validation.CreateRequestValidation
{
    public sealed class DeviceCreateRequestValidator : AbstractValidator<DeviceCreateRequest>
    {
        public DeviceCreateRequestValidator()
        {
            RuleFor(request => request.Brand)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(request => request.Model)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(request => request.Description)
                .MaximumLength(1000);

            RuleFor(request => request.Type)
                .NotEmpty()
                .IsEnumName(typeof(DeviceType), caseSensitive: false);

            RuleFor(request => request.FormFactor)
                .NotEmpty()
                .IsEnumName(typeof(DeviceFormFactor), caseSensitive: false);

            RuleFor(request => request.Parameters)
                .NotNull()
                .WithMessage("'{PropertyName}' must not be null.")
                .NotEmpty()
                .WithMessage("'{PropertyName}' must not be empty.");

            RuleFor(request => request.Parameters)
                .Must((r, parameters, context) =>
                {
                    context.MessageFormatter.AppendArgument("KeyProperty", "Keys");
                    return ContainsDistinctKeys(parameters);
                })
                .WithMessage("'{PropertyName}' must contain distinct '{KeyProperty}'.")
                .When(request => request.Parameters is not null);

            RuleForEach(request => request.Parameters)
                .NotNull()
                .WithMessage("Parameter element must not be null.");

            RuleForEach(request => request.Parameters)
                .Where(parameter => parameter is not null)
                .SetInheritanceValidator(v =>
                {
                    v.Add(new NumberParameterCreateRequestValidator());
                    v.Add(new BoolParameterCreateRequestValidator());
                    v.Add(new EnumParameterCreateRequestValidator());
                });
        }

        private static bool ContainsDistinctKeys(IReadOnlyCollection<DeviceParameterCreateRequest> parameters)
        {
            if (parameters is null) return true;

            var keys = parameters
                .Where(parameter => parameter is not null)
                .Select(p => p.Key)
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .ToList();

            return keys.Distinct(StringComparer.OrdinalIgnoreCase).ToList().Count 
                == keys.Count;
        }
    }
}
