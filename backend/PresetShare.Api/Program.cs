using FluentValidation;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Application.Devices.Services;
using PresetShare.Api.Application.Devices.Validation;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// WEBAPI
builder.Services.AddControllers();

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

builder.Services.AddScoped<MongoDeviceSeeder>();

// APPLICATION SERVICES
builder.Services.AddScoped<IDeviceService, DeviceService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateDeviceRequestValidator>();
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("en");

// DOCUMENTATION
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// APP BUILD
var app = builder.Build();

// HTTP REQUEST PIPELINE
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
    var seeder = scope.ServiceProvider.GetRequiredService<MongoDeviceSeeder>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await seeder.SeedAsync();
    }

    catch (Exception ex)
    {
        logger.LogError(ex, "Initial MongoDB Device seeding failed");
    }
}

app.Run();
