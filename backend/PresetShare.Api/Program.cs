using PresetShare.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

CultureConfiguration.ConfigureInvariantCulture();

builder.Services
    .AddApiServices()
    .AddApplicationServices()
    .AddInfrastructure()
    .AddApiAuthentication()
    .AddApiAuthorization()
    .AddSwaggerDocumentation();

var app = builder.Build();

await app.InitializeApplicationAsync();

app.UseApiPipeline();

app.Run();
