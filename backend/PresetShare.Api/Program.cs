using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PresetShare.Api.Application.Devices.Interfaces;
using PresetShare.Api.Infrastructure.Persistence.Mongo;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Repositories;
using PresetShare.Api.Infrastructure.Persistence.Mongo.Seed;

var builder = WebApplication.CreateBuilder(args);

MongoMappings.Register();

// Add services to the container.

// MongoDb connection options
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

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
   using(var scope = app.Services.CreateScope())
   {
        var seeder = scope.ServiceProvider.GetRequiredService<MongoDeviceSeeder>();

        try
        {
            await seeder.SeedAsync();
        }

        catch(Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            logger.LogError(ex, "Initial MongoDB Device seeding fault");
        }
   }
}

app.Run();
