using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Devices.DTO
{
    public sealed record DeviceCreateRequest(
        string Brand,
        string Model,
        string? Description,
        string Type,
        string FormFactor,
        IReadOnlyCollection<DeviceParameterCreateRequest> Parameters
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterCreateRequest), "number")]
    [JsonDerivedType(typeof(BoolParameterCreateRequest), "boolean")]
    [JsonDerivedType(typeof(EnumParameterCreateRequest), "enum")]
    public abstract record DeviceParameterCreateRequest(
        string Key,
        string Name
    );

    public sealed record EnumParameterCreateRequest(
        string Key,
        string Name,
        IReadOnlyCollection<string> Options,
        string DefaultValue
    ) : DeviceParameterCreateRequest(Key, Name);

    public sealed record BoolParameterCreateRequest(
        string Key,
        string Name,
        bool DefaultValue,
        string TrueLabel,
        string FalseLabel
    ) : DeviceParameterCreateRequest(Key, Name);

    public sealed record NumberParameterCreateRequest(
        string Key,
        string Name,
        double MinValue,
        double MaxValue,
        double DefaultValue,
        double Step,
        string Unit
    ) : DeviceParameterCreateRequest(Key, Name);
}
