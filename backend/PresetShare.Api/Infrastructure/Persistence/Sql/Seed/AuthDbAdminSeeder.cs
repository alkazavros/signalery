using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PresetShare.Api.Domain.Users;

namespace PresetShare.Api.Infrastructure.Persistence.Sql.Seed
{
    public sealed class AuthDbAdminSeeder
    {
        private readonly AuthDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ILogger<AuthDbAdminSeeder> _logger;

        public AuthDbAdminSeeder(
            AuthDbContext context,
            IPasswordHasher<User> passwordHasher,
            ILogger<AuthDbAdminSeeder> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task SeedAdminAsync(string email, string password, string userName, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var isAdminExist = await _context.Users.AnyAsync(u => u.UserRole == UserRoles.Admin, cancellationToken);
            var isEmailExist = await _context.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
            if (isAdminExist || isEmailExist)
            {
                _logger.LogWarning("Admin user already exists. Skipping creation.");
                return;
            }

            var admin = new User
            {
                Email = normalizedEmail,
                UserName = userName.Trim(),
                CreatedAt = DateTime.UtcNow,
                UserRole = UserRoles.Admin
            };

            admin.PasswordHash = _passwordHasher.HashPassword(admin, password);

            await _context.Users.AddAsync(admin, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Admin user {Email} created successfully.", email);
        }
    }
}
