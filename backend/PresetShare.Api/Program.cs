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

if (await app.ExecuteCliCommandsAsync(args))
{
    return;
}

await app.InitializeApplicationAsync();

app.UseApiPipeline();

app.Run();
