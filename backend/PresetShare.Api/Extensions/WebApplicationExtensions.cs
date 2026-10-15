using Microsoft.EntityFrameworkCore;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

namespace PresetShare.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task InitializeApplicationAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var services = scope.ServiceProvider;

            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var sqlContext = services.GetRequiredService<AuthDbContext>();
                logger.LogInformation("Applying PostgreSQL migrations...");
                await sqlContext.Database.MigrateAsync();
                logger.LogInformation("PostgreSQL migrations applied successfully.");

                var indexInitializer = services.GetRequiredService<MongoIndexInitializer>();
                logger.LogInformation("MongoDb Indexes initializing...");
                await indexInitializer.InitializeAsync();
                logger.LogInformation("MongoDb Indexes initialized successfully.");

                if (app.Environment.IsDevelopment())
                {
                    var userSeeder = services.GetRequiredService<AuthDbUserSeeder>();
                    var deviceSeeder = services.GetRequiredService<MongoDeviceSeeder>();
                    var presetSeeder = services.GetRequiredService<MongoPresetSeeder>();

                    logger.LogInformation("Seeding development data...");
                    await userSeeder.SeedAsync();
                    await deviceSeeder.SeedAsync();
                    await presetSeeder.SeedAsync();
                    logger.LogInformation("Development data seeded successfully.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Application startup initialization failed.");

                throw;
            }
        }
    }
}
