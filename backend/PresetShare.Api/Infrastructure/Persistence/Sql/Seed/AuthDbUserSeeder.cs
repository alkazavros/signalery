using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Seed
{
    public class AuthDbUserSeeder
    {
        private readonly AuthDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public const string SeedUserId = "11111111-1111-1111-1111-111111111111";
        private const string SeedPassword = "SuperSecretPassword12345";

        public AuthDbUserSeeder(
            AuthDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            var ifUsersExist = await _context.Users.AnyAsync(cancellationToken);
            if (ifUsersExist) return;

            var user = CreateSeedingUser();
            user.PasswordHash = _passwordHasher.HashPassword(user, SeedPassword);

            await _context.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        private static User CreateSeedingUser()
        {
            return new User
            {
                Id = Guid.Parse(SeedUserId),
                Email = "test_user@presetshare.com",
                CreatedAt = DateTime.UtcNow,
                UserName = "test_user"
            };
        }
    }
}
