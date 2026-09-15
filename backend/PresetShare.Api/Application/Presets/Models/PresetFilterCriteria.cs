namespace PresetShare.Api.Application.Presets.Models
{
    public sealed record PresetFilterCriteria(
        string? Search,
        string? DeviceId,
        string? UserId,
        bool? IsPublished,
        string? Tag,
        string? SortBy,
        bool SortDescending,
        int Skip,
        int Take
    );
}
