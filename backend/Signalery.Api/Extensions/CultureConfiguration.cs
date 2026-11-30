using System.Globalization;

namespace Signalery.Api.Extensions
{
    public static class CultureConfiguration
    {
        public static void ConfigureInvariantCulture()
        {
            var defaultCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
            CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;
        }
    }
}
