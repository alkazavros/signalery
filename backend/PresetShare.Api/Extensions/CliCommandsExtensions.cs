using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

namespace PresetShare.Api.Extensions
{
    public static class CliCommandsExtensions
    {
        public static async Task<bool> ExecuteCliCommandsAsync(this WebApplication app, string[] args)
        {
            if (args.Length == 0)
            {
                return false;
            }

            var command = args[0].ToLowerInvariant();

            return command switch
            {
                "--seed-device-catalog" => await app.ExecuteDeviceCatalogSeedingAsync(),
                "--seed-admin" => await app.ExecuteAdminSeedingAsync(),
                _ when command.StartsWith("--seed-") => app.UnknownCliCommand(args[0]),
                _ => app.UnknownCliCommand(args[0])
            };
        }

        private static async Task<bool> ExecuteDeviceCatalogSeedingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                logger.LogInformation("--> [CLI] Syncing device catalog...");

                var indexInitializer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
                await indexInitializer.InitializeAsync();

                var deviceCatalogSeeder = scope.ServiceProvider.GetRequiredService<MongoDeviceCatalogSeeder>();
                await deviceCatalogSeeder.SeedAsync();

                logger.LogInformation("--> [CLI] Device catalog sync finished.");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "--> [CLI] Seed failed.");
                Environment.ExitCode = 1;
                return true;
            }
        }

        private static async Task<bool> ExecuteAdminSeedingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            try
            {
                logger.LogInformation("--> [CLI] Seeding Admin User record...");

                var email = configuration["ADMIN_EMAIL"];
                var password = configuration["ADMIN_PASSWORD"];
                var userName = configuration["ADMIN_USERNAME"] ?? "admin";

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    logger.LogCritical(" --> [CLI] Cannot create admin: ADMIN_EMAIL or ADMIN_PASSWORD environment variable is missing.");
                    Environment.ExitCode = 1;
                    return true;
                }

                var adminSeeder = scope.ServiceProvider.GetRequiredService<AuthDbAdminSeeder>();
                await adminSeeder.SeedAdminAsync(email, password, userName);

                logger.LogInformation("--> [CLI] Admin seeding finished.");
                return true;
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "--> [CLI] Seed failed.");
                Environment.ExitCode = 1;
                return true;
            }
        }

        private static bool UnknownCliCommand(this WebApplication app, string command)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();

            logger.LogCritical("--> [CLI] {command} is not recognized.", command);
            Environment.ExitCode = 1;
            return true;
        }
    }
}
