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
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IHostEnvironment environment)
        {
            services.AddMongoInfrastructure();
            services.AddPostgresInfrastructure();
            services.AddRepositories();
            services.AddBootstrapSeeders();

            if (environment.IsDevelopment())
            {
                services.AddDevelopmentSeeders();
            }

            return services;
        }

        private static IServiceCollection AddMongoInfrastructure(this IServiceCollection services)
        {
            MongoMappings.Register();

            services.AddOptions<MongoDbOptions>()
                .BindConfiguration(MongoDbOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IMongoClient>(serviceProvider =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<MongoDbOptions>>().Value;
                var connectionString = options.ConnectionString;

                return new MongoClient(connectionString);
            });

            services.AddSingleton<MongoDbContext>();

            services.AddScoped<MongoIndexInitializer>();

            return services;
        }

        private static IServiceCollection AddPostgresInfrastructure(this IServiceCollection services)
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

        private static IServiceCollection AddDevelopmentSeeders(this IServiceCollection services)
        {
            services.AddScoped<MongoDeviceSeeder>();

            services.AddScoped<MongoPresetSeeder>();

            services.AddScoped<AuthDbUserSeeder>();

            return services;
        }

        private static IServiceCollection AddBootstrapSeeders(this IServiceCollection services)
        {
            services.AddScoped<MongoDeviceCatalogSeeder>();

            services.AddScoped<AuthDbAdminSeeder>();

            return services;
        }
    }
}
