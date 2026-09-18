using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;
using PresetShare.Api.Infrastructure.Cors;

namespace PresetShare.Api.Extensions
{
    public static class CorsExtensions
    {
        public const string PolicyName = "PresetShareCorsPolicy";

        public static IServiceCollection AddApiCors(this IServiceCollection services)
        {
            services.AddOptions<CorsPoliciesOptions>()
                .BindConfiguration(CorsPoliciesOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddCors();

            services.AddOptions<CorsOptions>()
                .Configure<IOptions<CorsPoliciesOptions>>((corsOptions, policiesOptions) =>
                {
                    var allowedOrigins = policiesOptions.Value.AllowedOrigins;

                    corsOptions.AddPolicy(PolicyName, policy =>
                    {
                        policy
                            .WithOrigins(allowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .WithExposedHeaders();
                    });
                });

            return services;
        }

        public static WebApplication UseApiCors(this WebApplication app)
        {
            app.UseCors(PolicyName);

            return app;
        }
    }
}
