using PresetShare.Api.Domain.Devices;

namespace PresetShare.Api.Application.Devices.Models
{
    public sealed record DeviceFilterCriteria(
        string? Search,
        string? Brand,
        string? Model,
        DeviceType? Type,
        DeviceFormFactor? FormFactor,
        string? SortBy,
        bool SortDescending,
        int Skip,
        int Take
    );
}
