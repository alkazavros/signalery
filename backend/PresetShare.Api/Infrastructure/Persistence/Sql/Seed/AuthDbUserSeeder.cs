using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Seed
{
    public sealed class AuthDbUserSeeder
    {
        private readonly AuthDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public const string SeedUserId = "11111111-1111-1111-1111-111111111111";
        private const string SeedPassword = "SuperSecretPassword12345";


        public AuthDbUserSeeder(
            AuthDbContext context,
            IPasswordHasher<User> passwordHasher
            )
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var ifSeedUserExists = await _context.Users.AnyAsync(u => u.Id == Guid.Parse(SeedUserId), cancellationToken);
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
