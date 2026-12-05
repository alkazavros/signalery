using FluentValidation;
using Signalery.Api.Application.Auth.DTO;
using Signalery.Api.Application.Common.Validation;

namespace Signalery.Api.Application.Auth.Validation
{
    public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(request => request.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(request => request.Password)
                .ValidPassword();

            RuleFor(request => request.UserName)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(70);
        }
    }

    public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(request => request.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(request => request.Password)
                .NotEmpty();
        }
    }
}
