using System.Text.Json.Serialization;

namespace PresetShare.Api.Application.Devices.DTO
{
    public sealed record DeviceSaveRequest(
        string Brand,
        string Model,
        string? Description,
        string Type,
        string FormFactor,
        IReadOnlyCollection<DeviceParameterSaveRequest> Parameters
    );

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(NumberParameterSaveRequest), "number")]
    [JsonDerivedType(typeof(BoolParameterSaveRequest), "boolean")]
    [JsonDerivedType(typeof(EnumParameterSaveRequest), "enum")]
    public abstract record DeviceParameterSaveRequest(
        string Key,
        string Name
    );

    public sealed record EnumParameterSaveRequest(
        string Key,
        string Name,
        IReadOnlyCollection<string> Options,
        string DefaultValue
    ) : DeviceParameterSaveRequest(Key, Name);

    public sealed record BoolParameterSaveRequest(
        string Key,
        string Name,
        bool DefaultValue,
        string TrueLabel,
        string FalseLabel
    ) : DeviceParameterSaveRequest(Key, Name);

    public sealed record NumberParameterSaveRequest(
        string Key,
        string Name,
        double MinValue,
        double MaxValue,
        double DefaultValue,
        double Step,
        string Unit
    ) : DeviceParameterSaveRequest(Key, Name);
}
