using Microsoft.AspNetCore.HttpOverrides;

namespace PresetShare.Api.Extensions
{
    public static class ForwardedHeadersConfigurationExtensions
    {
        public static IServiceCollection AddForwardedHeadersConfiguration(
            this IServiceCollection services)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto;
            });

            return services;
        }
    }
}
