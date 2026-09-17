namespace PresetShare.Api.Application.Common.Helpers
{
    public static class QueryParameterHelpers
    {
        public static string? NormalizeOptionalString(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        public static T? ParseEnumOrNull<T>(string? value) where T : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return Enum.TryParse<T>(value.Trim(), ignoreCase: true, out var result)
                ? result
                : null;
        }
    }
}
