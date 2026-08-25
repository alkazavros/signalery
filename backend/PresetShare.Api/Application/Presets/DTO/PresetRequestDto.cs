using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Presets.DTO
{
    public sealed record PresetSaveRequest(
        string UserId,
        string Name,
        string? Description,
        bool IsPublished,
        IReadOnlyCollection<PresetDeviceSaveRequest> Devices,
        IReadOnlyCollection<string>? Tags
    )
    {
        public IReadOnlyCollection<string> Tags { get; init; } = Tags ?? [];
    }

    public sealed record PresetDeviceSaveRequest(
        string DeviceId,
        int Position,
        IReadOnlyCollection<ParameterValueSaveRequest> Values
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterValueSaveRequest), "number")]
    [JsonDerivedType(typeof(BoolParameterValueSaveRequest), "boolean")]
    [JsonDerivedType(typeof(EnumParameterValueSaveRequest), "enum")]
    public abstract record ParameterValueSaveRequest(
        string Key
    );

    public sealed record NumberParameterValueSaveRequest(
        string Key,
        double Value
    ) : ParameterValueSaveRequest(Key);

    public sealed record BoolParameterValueSaveRequest(
        string Key,
        bool Value
    ) : ParameterValueSaveRequest(Key);

    public sealed record EnumParameterValueSaveRequest(
        string Key,
        string Value
    ) : ParameterValueSaveRequest(Key);
}
