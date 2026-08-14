using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Presets.DTO
{
    public sealed record PresetCreateRequest(
        string UserId,
        string Name,
        string? Description,
        bool IsPublished,
        IReadOnlyCollection<PresetDeviceCreateRequest> Devices,
        IReadOnlyCollection<string>? Tags
    )
    {
        public IReadOnlyCollection<string> Tags { get; init; } = Tags ?? [];
    }

    public sealed record PresetDeviceCreateRequest(
        string DeviceId,
        int Position,
        IReadOnlyCollection<ParameterValueCreateRequest> Values
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterValueCreateRequest), "number")]
    [JsonDerivedType(typeof(BoolParameterValueCreateRequest), "boolean")]
    [JsonDerivedType(typeof(EnumParameterValueCreateRequest), "enum")]
    public abstract record ParameterValueCreateRequest(
        string Key
    );

    public sealed record NumberParameterValueCreateRequest(
        string Key,
        double Value
    ) : ParameterValueCreateRequest(Key);

    public sealed record BoolParameterValueCreateRequest(
        string Key,
        bool Value
    ) : ParameterValueCreateRequest(Key);

    public sealed record EnumParameterValueCreateRequest(
        string Key,
        string Value
    ) : ParameterValueCreateRequest(Key);

    public sealed record PresetUpdateRequest(
        string UserId,
        string Name,
        string? Description,
        bool IsPublished,
        IReadOnlyCollection<PresetDeviceUpdateRequest> Devices,
        IReadOnlyCollection<string>? Tags
    )
    {
        public IReadOnlyCollection<string> Tags { get; init; } = Tags ?? [];
    }

    public sealed record PresetDeviceUpdateRequest(
        string DeviceId,
        int Position,
        IReadOnlyCollection<ParameterValueUpdateRequest> Values
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterValueUpdateRequest), "number")]
    [JsonDerivedType(typeof(BoolParameterValueUpdateRequest), "boolean")]
    [JsonDerivedType(typeof(EnumParameterValueUpdateRequest), "enum")]
    public abstract record ParameterValueUpdateRequest(
        string Key
    );

    public sealed record NumberParameterValueUpdateRequest(
        string Key,
        double Value
    ) : ParameterValueUpdateRequest(Key);

    public sealed record BoolParameterValueUpdateRequest(
        string Key,
        bool Value
    ) : ParameterValueUpdateRequest(Key);

    public sealed record EnumParameterValueUpdateRequest(
        string Key,
        string Value
    ) : ParameterValueUpdateRequest(Key);
}