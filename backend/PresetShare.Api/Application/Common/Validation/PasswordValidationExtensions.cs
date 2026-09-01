using FluentValidation;

namespace PresetShare.Api.Application.Common.Validation
{
    public static class PasswordValidationExtensions
    {
        public static IRuleBuilderOptions<T, string> ValidPassword<T>(
            this IRuleBuilder<T, string> ruleBuilder,
            int minLength = 8,
            int maxLength = 100)
        {
            return ruleBuilder
                .NotEmpty()
                .MinimumLength(minLength)
                .MaximumLength(maxLength)
                .Matches(@"[A-Z]").WithMessage("Password should contain at least one uppercase letter.")
                .Matches(@"[a-z]").WithMessage("Password should contain at least one lowercase letter.")
                .Matches(@"[0-9]").WithMessage("Password should contain at least one number.")
                .Matches(@"[\W_]").WithMessage("Password should contain at least one special symbol.");
        }
    }
}
