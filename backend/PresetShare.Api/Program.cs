using System.Globalization;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using PresetShare.Api.Application.Auth.Interfaces;
using PresetShare.Api.Application.Auth.Services;
using PresetShare.Api.Application.Auth.Validation;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Devices.Validation.QueryParametersValidation;
using PresetShare.Api.Application.Devices.Validation.SaveRequestValidation;
using PresetShare.Api.Application.Presets.Interfaces;
using PresetShare.Api.Application.Presets.Services;
using PresetShare.Api.Application.Presets.Validation;
using PresetShare.Api.Application.Presets.Validation.QueryParametersValidation;
using PresetShare.Api.Application.Presets.Validation.SaveRequestValidation;
using PresetShare.Api.Application.Users.Interfaces;
using PresetShare.Api.Domain.Users;
using PresetShare.Api.ErrorHandling;
using PresetShare.Api.Infrastructure.Auth;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using PresetShare.Api.Infrastructure.Persistence.Sql;
using PresetShare.Api.Infrastructure.Persistence.Sql.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Sql.Seed;

var builder = WebApplication.CreateBuilder(args);

// LOCAL
var defaultCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

// WEBAPI
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<UnauthorizedExceptionHandler>();
builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<FluentValidationExceptionHandler>();
builder.Services.AddExceptionHandler<ConflictExceptionHandler>();
builder.Services.AddExceptionHandler<MongoExceptionHandler>();
builder.Services.AddExceptionHandler<PostgresExceptionHandler>();
builder.Services.AddExceptionHandler<ForbiddenExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();

// AUTH
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT section is not set.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtOptions.Issuer,

        ValidateAudience = true,
        ValidAudience = jwtOptions.Audience,

        ValidateLifetime = true,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),

        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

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

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<MongoDeviceSeeder>();

builder.Services.AddScoped<MongoPresetSeeder>();

builder.Services.AddScoped<MongoIndexInitializer>();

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

builder.Services.AddOptions<AuthDbAdminSeederOptions>()
    .BindConfiguration(AuthDbAdminSeederOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// APPLICATION SERVICES
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddScoped<IDeviceService, DeviceService>();

builder.Services.AddScoped<IPresetService, PresetService>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IPresetConsistencyValidator, PresetConsistencyValidator>();

builder.Services.AddValidatorsFromAssemblyContaining<DeviceSaveRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<DeviceQueryParametersValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<PresetSaveRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<BasePresetQueryParametersValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");

// DOCUMENTATION
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Input your token in format: Bearer {your_JWT_token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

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

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// STARTUP TASKS
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var deviceSeeder = scope.ServiceProvider.GetRequiredService<MongoDeviceSeeder>();
    var presetSeeder = scope.ServiceProvider.GetRequiredService<MongoPresetSeeder>();
    var userSeeder = scope.ServiceProvider.GetRequiredService<AuthDbUserSeeder>();
    var indexInitializer = scope.ServiceProvider.GetRequiredService<MongoIndexInitializer>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await deviceSeeder.SeedAsync();
        await presetSeeder.SeedAsync();
        await userSeeder.SeedAsync();
        await indexInitializer.InitializeAsync();
    }

    catch (Exception ex)
    {
        logger.LogError(ex, "Initial seeding failed");
    }
}

app.Run();
