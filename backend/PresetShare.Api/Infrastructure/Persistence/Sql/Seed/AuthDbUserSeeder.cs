using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Seed
{
    public sealed class AuthDbUserSeeder
    {
        private readonly AuthDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly AuthDbAdminSeederOptions _adminSeederOptions;

        public const string SeedUserId = "11111111-1111-1111-1111-111111111111";
        private const string SeedPassword = "SuperSecretPassword12345";

        public const string SeedAdminId = "0c93531c-5bfc-409f-b285-22e230fde151";

        public AuthDbUserSeeder(
            AuthDbContext context,
            IPasswordHasher<User> passwordHasher,
            IOptions<AuthDbAdminSeederOptions> adminSeederOptions
            )
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _adminSeederOptions = adminSeederOptions.Value;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var ifSeedUserExists = await _context.Users.AnyAsync(u => u.Id == Guid.Parse(SeedUserId), cancellationToken);
            var ifSeedAdminExists = await _context.Users.AnyAsync(u => u.Id == Guid.Parse(SeedAdminId), cancellationToken);
            var hasChanges = false;

            if (!ifSeedUserExists)
            {
                var user = CreateUser
                (
                    id: Guid.Parse(SeedUserId),
                    email: "test_user@presetshare.com",
                    userName: "test_user",
                    role: UserRoles.User,
                    password: SeedPassword
                );

                await _context.AddAsync(user, cancellationToken);
                hasChanges = true;
            }

            if (!ifSeedAdminExists)
            {
                var admin = CreateUser
                (
                    id: Guid.Parse(SeedAdminId),
                    email: _adminSeederOptions.Email,
                    userName: _adminSeederOptions.UserName,
                    role: UserRoles.Admin,
                    password: _adminSeederOptions.Password
                );

                await _context.AddAsync(admin, cancellationToken);
                hasChanges = true;
            }

            if (hasChanges)
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        private User CreateUser(
            Guid id,
            string email,
            string userName,
            string role,
            string password)
        {
            var user = new User
            {
                Id = id,
                Email = email.Trim().ToLowerInvariant(),
                UserName = userName.Trim(),
                CreatedAt = DateTime.UtcNow,
                UserRole = role
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            return user;
        }
    }
}
