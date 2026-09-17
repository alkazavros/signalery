using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Users.Interfaces;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql;
using PresetShare.Api.Infrastructure.Persistence.Sql.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

namespace PresetShare.Api.Extensions
{
    public static class InfrastructureServicesExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMongoInfrastructure(configuration);
            services.AddPostgresInfrastructure(configuration);
            services.AddRepositories();
            services.AddSeeders();

            return services;
        }

        private static IServiceCollection AddMongoInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            MongoMappings.Register();

            services.Configure<MongoDbSettings>(configuration.GetSection(MongoDbSettings.SectionName));

            services.AddSingleton<IMongoClient>(serviceProvider =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
                var connectionString = options.ConnectionString;

                return new MongoClient(connectionString);
            });

            services.AddSingleton<MongoDbContext>();

            services.AddScoped<MongoIndexInitializer>();

            return services;
        }

        private static IServiceCollection AddPostgresInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddOptions<AuthDbOptions>()
                .BindConfiguration(AuthDbOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddDbContext<AuthDbContext>((serviceProvider, options) =>
            {
                var authDbOptions = serviceProvider.GetRequiredService<IOptions<AuthDbOptions>>().Value;

                options.UseNpgsql(authDbOptions.BuildConnectionString())
                    .UseSnakeCaseNamingConvention();
            });

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IDeviceRepository, DeviceRepository>();

            services.AddScoped<IPresetRepository, PresetRepository>();

            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }

        private static IServiceCollection AddSeeders(this IServiceCollection services)
        {
            services.AddScoped<MongoDeviceSeeder>();

            services.AddScoped<MongoPresetSeeder>();

            services.AddScoped<AuthDbUserSeeder>();

            services.AddOptions<AuthDbAdminSeederOptions>()
                .BindConfiguration(AuthDbAdminSeederOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }
    }
}
