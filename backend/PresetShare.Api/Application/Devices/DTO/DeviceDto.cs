using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Devices.DTO
{
    public sealed record DeviceResponse(
        string Id,
        string Brand,
        string Model,
        string? Description,
        string Type,
        IReadOnlyCollection<DeviceParameterResponse> Parameters
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterResponse), "number")]
    [JsonDerivedType(typeof(BoolParameterResponse), "boolean")]
    [JsonDerivedType(typeof(EnumParameterResponse), "enum")]
    public abstract record DeviceParameterResponse(
        string Key,
        string Name
    );

    public record EnumParameterResponse(
        string Type,
        string Key,
        string Name,
        IReadOnlyCollection<string> Options,
        string DefaultValue
    ) : DeviceParameterResponse (Key, Name);

    public record BoolParameterResponse(
        string Type,
        string Key,
        string Name,
        bool DefaultValue,
        string TrueLabel,
        string FalseLabel
    ) : DeviceParameterResponse(Key, Name);

    public record NumberParameterResponse(
        string Type,
        string Key,
        string Name,
        double MinValue,
        double MaxValue,
        double DefaultValue,
        double Step,
        string? Unit
    ) : DeviceParameterResponse(Key, Name);
}
