using FluentValidation;
using PresetShare.Api.Application.Presets.DTO;

namespace PresetShare.Api.Application.Presets.Validation.CreateRequestValidation
{
    public class PresetCreateRequestValidator : AbstractValidator<PresetCreateRequest>
    {
        public PresetCreateRequestValidator()
        {
            RuleFor(preset => preset.UserId)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(preset => preset.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(preset => preset.Description)
                .MaximumLength(1000);

            RuleFor(preset => preset.Tags)
                .Must(tags => tags.Count <= 10)
                .WithMessage("No more than 10 '{PropertyName}' are allowed");

            RuleFor(preset => preset.Tags)
                .Must((p, tags, context) =>
                {
                    context.MessageFormatter.AppendArgument("TagProperty", "Tags");
                    return ContainsDistinctTags(tags);
                })
                .WithMessage("'{PropertyName}' must contain distinct '{TagProperty}'.");

            RuleForEach(preset => preset.Tags)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(preset => preset.Devices)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("'{PropertyName}' must not be null.")
                .NotEmpty()
                .WithMessage("'{PropertyName}' must not be empty.")
                .Must(devices => devices.Count <= 20)
                .WithMessage("No more than 20 '{PropertyName}' are allowed.");

            RuleFor(preset => preset.Devices)
                .Must((p, devices, context) =>
                {
                    context.MessageFormatter.AppendArgument("PositionProperty", "Positions");
                    return ContainsDistinctPositions(devices);
                })
                .WithMessage("'{PropertyName}' must contain distinct '{PositionProperty}'.")
                .When(preset => preset.Devices is not null);

            RuleFor(preset => preset.Devices)
                .Must(PositionsHaveNoGaps)
                .WithMessage("'{PropertyName}' must contain position numbers with no gaps.")
                .When(preset => preset.Devices is not null);

            RuleForEach(preset => preset.Devices)
                .Where(device => device is not null)
                .SetValidator(new PresetDeviceCreateRequestValidator());
        }

        private static bool PositionsHaveNoGaps(IReadOnlyCollection<PresetDeviceCreateRequest> devices)
        {
            if (devices is null) return true;

            var positions = devices
                .Where(device => device is not null)
                .Select(device => device.Position)
                .Where(position => position >= 0)
                .OrderBy(position => position)
                .ToList();

            for (var i = 0; i < positions.Count; i++)
            {
                if (positions[i] != i) return false;
            }

            return true;
        }

        private static bool ContainsDistinctPositions(IReadOnlyCollection<PresetDeviceCreateRequest> devices)
        {
            if (devices is null) return true;

            var positions = devices
                .Where(device => device is not null)
                .Select(device => device.Position)
                .Where(position => position >= 0)
                .ToList();

            return positions.Distinct().ToList().Count
                == positions.Count;
        }

        private static bool ContainsDistinctTags(IReadOnlyCollection<string> tags)
        {
            if (tags is null) return true;

            var validTags = tags
                .Where(tag => !string.IsNullOrWhiteSpace(tag))
                .Select(tag => tag.Trim())
                .ToList();

            return validTags.Distinct(StringComparer.OrdinalIgnoreCase).ToList().Count
                == validTags.Count;
        }
    }
}
