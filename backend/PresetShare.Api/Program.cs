using PresetShare.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

CultureConfiguration.ConfigureInvariantCulture();

builder.Services
    .AddApiServices()
    .AddApplicationServices()
    .AddInfrastructure(builder.Environment)
    .AddApiCors()
    .AddApiAuthentication()
    .AddApiAuthorization()
    .AddSwaggerDocumentation();

var app = builder.Build();

await app.InitializeApplicationAsync();

if (await app.ExecuteCliCommandsAsync(args))
{
    return;
}

app.UseApiPipeline();

app.Run();
