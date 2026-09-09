using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Moq;
using PresetShare.Api.Application.Auth.DTO;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Auth.Services;
using PresetShare.Api.Application.Common.Exceptions;
using PresetShare.Api.Application.Users.Interfaces;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Tests.Application.Auth.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IValidator<RegisterRequest>> _registerValidator;
        private readonly Mock<IValidator<LoginRequest>> _loginValidator;
        private readonly Mock<IUserRepository> _userRepository;
        private readonly Mock<IPasswordHasher<User>> _passwordHasher;
        private readonly Mock<IJwtTokenGenerator> _jwtTokenGenerator;

        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _registerValidator = new Mock<IValidator<RegisterRequest>>();
            _loginValidator = new Mock<IValidator<LoginRequest>>();
            _userRepository = new Mock<IUserRepository>();
            _passwordHasher = new Mock<IPasswordHasher<User>>();
            _jwtTokenGenerator = new Mock<IJwtTokenGenerator>();

            _registerValidator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<RegisterRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            _loginValidator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<LoginRequest>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ValidationResult());

            _authService = new AuthService(
                _registerValidator.Object,
                _loginValidator.Object,
                _userRepository.Object,
                _passwordHasher.Object,
                _jwtTokenGenerator.Object);
        }

        [Fact]
        public async Task RegisterAsync_WhenRequestIsValid_CreatesUserHashesPasswordAndReturnsAuthResponse()
        {
            var request = new RegisterRequest("  TEST@Example.com ", "GuitarHero", "P@ssword123!");
            const string expectedNormalizedEmail = "test@example.com";
            const string expectedPasswordHash = "hashed_secret_password";
            const string expectedToken = "jwt_access_token";

            _userRepository
                .Setup(r => r.ExistsByEmailAsync(expectedNormalizedEmail, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            _passwordHasher
                .Setup(h => h.HashPassword(It.IsAny<User>(), request.Password))
                .Returns(expectedPasswordHash);

            _jwtTokenGenerator
                .Setup(g => g.GenerateAccessToken(It.IsAny<User>()))
                .Returns(expectedToken);

            User? savedUser = null;
            _userRepository
                .Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
                .Callback<User, CancellationToken>((u, _) =>
                {
                    u.Id = Guid.Parse("81b0d343-8a67-452c-a940-bf4ad5d1f843");
                    savedUser = u;
                })
                .Returns(Task.CompletedTask);

            var result = await _authService.RegisterAsync(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.NotNull(savedUser);
            Assert.Equal(expectedNormalizedEmail, savedUser.Email);
            Assert.Equal(request.UserName, savedUser.UserName);
            Assert.Equal(UserRoles.User, savedUser.UserRole);
            Assert.Equal(expectedPasswordHash, savedUser.PasswordHash);
            Assert.Equal(expectedToken, result.AccessToken);
            Assert.Equal(savedUser.Id.ToString(), result.UserId);

            _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
            _jwtTokenGenerator.Verify(g => g.GenerateAccessToken(savedUser), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_WhenValidationFails_ThrowsValidationExceptionAndDoesNotCheckDatabase()
        {
            var request = new RegisterRequest("invalid-email", "", "short");
            var validationFailures = new List<ValidationFailure>
            {
                new("Email", "Invalid email format.")
            };

            _registerValidator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<RegisterRequest>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ValidationException(validationFailures));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _authService.RegisterAsync(request, CancellationToken.None));

            _userRepository.Verify(r => r.ExistsByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_WhenEmailAlreadyExists_ThrowsConflictException()
        {
            var request = new RegisterRequest("existing@domain.com", "User1", "Password123!");

            _userRepository
                .Setup(r => r.ExistsByEmailAsync("existing@domain.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await Assert.ThrowsAsync<ConflictException>(() =>
                _authService.RegisterAsync(request, CancellationToken.None));

            _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
            _passwordHasher.Verify(h => h.HashPassword(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenCredentialsAreValid_ReturnsAuthResponse()
        {
            var request = new LoginRequest(" USER@PresetShare.com ", "ValidPassword123!");
            const string normalizedEmail = "user@presetshare.com";
            const string expectedToken = "jwt_access_token";

            var existingUser = new User
            {
                Id = Guid.Parse("7e787239-8f51-46a3-aeb9-8b3e657d4d6a"),
                Email = normalizedEmail,
                UserName = "SoundMaster",
                UserRole = UserRoles.User,
                PasswordHash = "existing_valid_hash"
            };

            _userRepository
                .Setup(r => r.GetByEmailAsync(normalizedEmail, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingUser);

            _passwordHasher
                .Setup(h => h.VerifyHashedPassword(existingUser, existingUser.PasswordHash, request.Password))
                .Returns(PasswordVerificationResult.Success);

            _jwtTokenGenerator
                .Setup(g => g.GenerateAccessToken(existingUser))
                .Returns(expectedToken);

            var result = await _authService.LoginAsync(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(existingUser.Id.ToString(), result.UserId);
            Assert.Equal(existingUser.Email, result.Email);
            Assert.Equal(existingUser.UserRole, result.UserRole);
            Assert.Equal(expectedToken, result.AccessToken);

            _userRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenUserNotFound_ThrowsUnauthorizedException()
        {
            var request = new LoginRequest("unknown@user.com", "Password123!");

            _userRepository
                .Setup(r => r.GetByEmailAsync("unknown@user.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            var exception = await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _authService.LoginAsync(request, CancellationToken.None));

            Assert.Equal("Invalid email or password.", exception.Message);
            _passwordHasher.Verify(h => h.VerifyHashedPassword(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenPasswordIsIncorrect_ThrowsUnauthorizedException()
        {
            var request = new LoginRequest("user@presetshare.com", "WrongPassword!");
            var user = new User
            {
                Email = "user@presetshare.com",
                PasswordHash = "real_hash"
            };

            _userRepository
                .Setup(r => r.GetByEmailAsync("user@presetshare.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _passwordHasher
                .Setup(h => h.VerifyHashedPassword(user, user.PasswordHash, request.Password))
                .Returns(PasswordVerificationResult.Failed);

            var exception = await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _authService.LoginAsync(request, CancellationToken.None));

            Assert.Equal("Invalid email or password.", exception.Message);
            _jwtTokenGenerator.Verify(g => g.GenerateAccessToken(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenPasswordVerificationRequiresRehash_RehashesPasswordAndSavesChanges()
        {
            var request = new LoginRequest("user@presetshare.com", "ValidPassword123!");
            const string oldHash = "old_algorithm_hash";
            const string newUpgradedHash = "new_argon2_or_v3_hash";

            var user = new User
            {
                Id = Guid.Parse("105d6687-ca2f-4850-aa16-3f1e6f686b2e"),
                Email = "user@presetshare.com",
                UserName = "User",
                UserRole = UserRoles.User,
                PasswordHash = oldHash
            };

            _userRepository
                .Setup(r => r.GetByEmailAsync("user@presetshare.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(user);

            _passwordHasher
                .Setup(h => h.VerifyHashedPassword(user, oldHash, request.Password))
                .Returns(PasswordVerificationResult.SuccessRehashNeeded);

            _passwordHasher
                .Setup(h => h.HashPassword(user, request.Password))
                .Returns(newUpgradedHash);

            _jwtTokenGenerator
                .Setup(g => g.GenerateAccessToken(user))
                .Returns("new_token");

            var result = await _authService.LoginAsync(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(newUpgradedHash, user.PasswordHash);

            _passwordHasher.Verify(h => h.HashPassword(user, request.Password), Times.Once);
            _userRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _jwtTokenGenerator.Verify(g => g.GenerateAccessToken(user), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_WhenValidationFails_ThrowsValidationExceptionAndStopsExecution()
        {
            var request = new LoginRequest("", "");
            var failures = new List<ValidationFailure>
            {
                new("Email", "Email is required.")
            };

            _loginValidator
                .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<LoginRequest>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ValidationException(failures));

            await Assert.ThrowsAsync<ValidationException>(() =>
                _authService.LoginAsync(request, CancellationToken.None));

            _userRepository.Verify(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
