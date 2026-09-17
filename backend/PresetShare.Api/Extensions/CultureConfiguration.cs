using System.Globalization;

namespace PresetShare.Api.Extensions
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
