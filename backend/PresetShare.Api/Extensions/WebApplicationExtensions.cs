using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

namespace PresetShare.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task InitializeApplicationAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                var indexInitializer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
                await indexInitializer.InitializeAsync();

                if (app.Environment.IsDevelopment())
                {
                    var userSeeder = scope.ServiceProvider.GetRequiredService<AuthDbUserSeeder>();
                    var deviceSeeder = scope.ServiceProvider.GetRequiredService<MongoDeviceSeeder>();
                    var presetSeeder = scope.ServiceProvider.GetRequiredService<MongoPresetSeeder>();

                    await userSeeder.SeedAsync();
                    await deviceSeeder.SeedAsync();
                    await presetSeeder.SeedAsync();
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
