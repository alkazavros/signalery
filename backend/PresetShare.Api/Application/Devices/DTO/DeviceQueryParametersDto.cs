namespace PresetShare.Api.Application.Devices.DTO
{
    public sealed record DeviceQueryParameters(
        string? Search,

        string? Brand,
        string? Model,
        string? Type,
        string? FormFactor,

        int PageNumber = 1,
        int PageSize = 20,
        string? SortBy = "Model",
        bool SortDescending = false
    );
}
