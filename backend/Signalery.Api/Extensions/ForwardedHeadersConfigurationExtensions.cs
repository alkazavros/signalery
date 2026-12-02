using Microsoft.AspNetCore.HttpOverrides;

namespace Signalery.Api.Extensions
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

                options.ForwardLimit = 1;

                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });

            return services;
        }
    }
}
