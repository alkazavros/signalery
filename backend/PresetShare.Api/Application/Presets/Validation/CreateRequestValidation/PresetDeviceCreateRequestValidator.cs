using FluentValidation;
using MongoDB.Bson;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation.CreateRequestValidation
{
    public class PresetDeviceCreateRequestValidator : AbstractValidator<PresetDeviceCreateRequest>
    {
        public PresetDeviceCreateRequestValidator()
        {
            RuleFor(device => device.DeviceId)
                .NotEmpty()
                .Must(id => ObjectId.TryParse(id, out _))
                .WithMessage("'{PropertyName}' must be a valid ObjectId.");

            RuleFor(device => device.Position)
                .GreaterThanOrEqualTo(0);

            RuleFor(device => device.Values)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("'{PropertyName}' must not be null.")
                .NotEmpty()
                .WithMessage("'{PropertyName}' must not be empty.");

            RuleFor(device => device.Values)
                .Must((d, values, context) =>
                {
                    context.MessageFormatter.AppendArgument("KeyProperty", "Keys");
                    return ContainsDistinctKeys(values);
                })
                .WithMessage("'{PropertyName}' must contain distinct '{KeyProperty}'.")
                .When(device => device.Values is not null);

            RuleForEach(device => device.Values)
                .NotNull()
                .WithMessage("Value element must not be null.");

            RuleForEach(device => device.Values)
                .Where(value => value is not null)
                .SetInheritanceValidator(v =>
                {
                    v.Add(new NumberParameterValueCreateRequestValidator());
                    v.Add(new BoolParameterValueCreateRequestValidator());
                    v.Add(new EnumParameterValueCreateRequestValidator());
                });
        }

        private static bool ContainsDistinctKeys(IReadOnlyCollection<ParameterValueCreateRequest> parameterValues)
        {
            if (parameterValues is null) return true;

            var keys = parameterValues
                .Where(value => value is not null)
                .Select(value => value.Key)
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .ToList();

            return keys.Distinct(StringComparer.OrdinalIgnoreCase).Count()
                == keys.Count;
        }
    }
}
