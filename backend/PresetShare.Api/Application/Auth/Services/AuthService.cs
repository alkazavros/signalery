using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PresetShare.Api.Application.Auth.DTO;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Users.Interfaces;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Application.Auth.Services
{
    public sealed class AuthService : IAuthService
    {
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
             IValidator<RegisterRequest> registerValidator,
             IValidator<LoginRequest> loginValidator,
             IUserRepository userRepository,
             IPasswordHasher<User> passwordHasher,
             IJwtTokenGenerator jwtTokenGenerator
            )
        {
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var ifEmailExists = await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken);
            if (ifEmailExists)
            {
                throw new ConflictException("User with this email is already existed.");
            }

            var user = new User
            {
                Email = normalizedEmail,
                UserName = request.UserName,
                UserRole = UserRoles.User,
                CreatedAt = DateTime.UtcNow,
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _userRepository.AddAsync(user, cancellationToken);

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(user);

            return new AuthResponse(
                UserId: user.Id.ToString(),
                UserName: user.UserName,
                Email: user.Email,
                UserRole: user.UserRole,
                AccessToken: accessToken
            );
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var userByEmail = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
            if (userByEmail is null)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(userByEmail, userByEmail.PasswordHash, request.Password);
            if (passwordVerificationResult is PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedException("Invalid email or password.");
            }

            if (passwordVerificationResult is PasswordVerificationResult.SuccessRehashNeeded)
            {
                userByEmail.PasswordHash = _passwordHasher.HashPassword(userByEmail, request.Password);
                await _userRepository.SaveChangesAsync(cancellationToken);
            }

            var accessToken = _jwtTokenGenerator.GenerateAccessToken(userByEmail);
            return new AuthResponse(
                UserId: userByEmail.Id.ToString(),
                UserName: userByEmail.UserName,
                Email: userByEmail.Email,
                UserRole: userByEmail.UserRole,
                AccessToken: accessToken
            );
        }
    }
}
