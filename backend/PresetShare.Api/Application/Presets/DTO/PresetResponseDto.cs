using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Presets.DTO
{
    public sealed record PresetResponse(
        string Id,
        string UserId,
        string Name,
        string? Description,
        bool IsPublished,
        IReadOnlyCollection<PresetDeviceResponse> Devices,
        DateTime CreatedAt,
        DateTime LastUpdatedAt,
        IReadOnlyCollection<string> Tags
    );

    public sealed record PresetDeviceResponse(
        string Id,
        string DeviceId,
        int Position,
        IReadOnlyCollection<ParameterValueResponse> Values
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterValueResponse), "number")]
    [JsonDerivedType(typeof(BoolParameterValueResponse), "boolean")]
    [JsonDerivedType(typeof(EnumParameterValueResponse), "enum")]
    public abstract record ParameterValueResponse(
        string Key
    );

    public sealed record NumberParameterValueResponse(
        string Key,
        double Value
    ) : ParameterValueResponse(Key);

    public sealed record BoolParameterValueResponse(
        string Key,
        bool Value
    ) : ParameterValueResponse(Key);

    public sealed record EnumParameterValueResponse(
        string Key,
        string Value
    ) : ParameterValueResponse(Key);  
}