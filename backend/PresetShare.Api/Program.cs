using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Devices.Validation.CreateRequestValidation;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Application.Presets.Validation;
using PresetShare.Api.Application.Presets.Validation.SaveRequestValidation;
using PresetShare.Api.Domain.Users;
using PresetShare.Api.ErrorHandling;
using PresetShare.Api.Infrastructure.Auth;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

var builder = WebApplication.CreateBuilder(args);

// LOCAL
var defaultCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

// WEBAPI
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<FluentValidationExceptionHandler>();
builder.Services.AddExceptionHandler<ConflictExceptionHandler>();
builder.Services.AddExceptionHandler<DatabaseExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();

// AUTH
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
// PERSISTENCE
MongoMappings.Register();

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection(MongoDbSettings.SectionName));

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var options = serviceProvider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    var connectionString = options.ConnectionString;

    return new MongoClient(connectionString);
});

builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();

builder.Services.AddScoped<IPresetRepository, PresetRepository>();

builder.Services.AddScoped<MongoDeviceSeeder>();

builder.Services.AddScoped<MongoPresetSeeder>();

builder.Services.AddOptions<AuthDbOptions>()
    .BindConfiguration(AuthDbOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddDbContext<AuthDbContext>((serviceProvider, options) =>
{
    var authDbOptions = serviceProvider.GetRequiredService<IOptions<AuthDbOptions>>().Value;

    options.UseNpgsql(authDbOptions.BuildConnectionString())
        .UseSnakeCaseNamingConvention();
});

builder.Services.AddScoped<AuthDbUserSeeder>();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// APPLICATION SERVICES
builder.Services.AddScoped<IDeviceService, DeviceService>();

builder.Services.AddScoped<IPresetService, PresetService>();

builder.Services.AddScoped<IPresetConsistencyValidator, PresetConsistencyValidator>();

builder.Services.AddValidatorsFromAssemblyContaining<DeviceCreateRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<PresetSaveRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");

// DOCUMENTATION
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// APP BUILD
var app = builder.Build();

// HTTP REQUEST PIPELINE
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// STARTUP TASKS
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var deviceSeeder = scope.ServiceProvider.GetRequiredService<MongoDeviceSeeder>();
    var presetSeeder = scope.ServiceProvider.GetRequiredService<MongoPresetSeeder>();
    var userSeeder = scope.ServiceProvider.GetRequiredService<AuthDbUserSeeder>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await deviceSeeder.SeedAsync();
        await presetSeeder.SeedAsync();
        await userSeeder.SeedAsync();
    }

    catch (Exception ex)
    {
        logger.LogError(ex, "Initial seeding failed");
    }
}

app.Run();
