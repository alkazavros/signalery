namespace PresetShare.Api.Application.Presets.DTO
{
    public abstract record BasePresetQueryParameters
    {
        public string? Search { get; init; }

        public string? Tag { get; init; }
        public string? DeviceId { get; init; }

        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 20;
        public string? SortBy { get; init; } = "LastUpdatedAt";
        public bool SortDescending { get; init; } = true;
    }

    public sealed record PublicPresetQueryParameters : BasePresetQueryParameters
    {
        public string? UserId { get; init; }
    }

    public sealed record MyPresetQueryParameters : BasePresetQueryParameters
    {
        public bool? IsPublished { get; init; }
    }

    public sealed record AdminPresetQueryParameters : BasePresetQueryParameters
    {
        public bool? IsPublished { get; init; }
        public string? UserId { get; init; }
    }
}
