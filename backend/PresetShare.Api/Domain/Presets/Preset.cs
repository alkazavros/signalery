namespace PresetShare.Api.Domain.Presets
{
    /// <summary>
    /// Represents a user-created preset based on a configured device chain.
    /// A preset is the root document that stores metadata, publication state,
    /// tags, and the full chain configuration.
    /// </summary>
    public class Preset
    {
        public string Id { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public bool IsPublished { get; set; }

        /// <summary>
        /// Represents an ordered chain of configured devices inside a preset.
        /// The chain is embedded into the preset and does not have its own identity.
        /// </summary>
        public List<PresetDevice> Devices { get; set; } = [];

        public DateTime CreatedAt { get; set; }

        public DateTime LastUpdatedAt { get; set; }

        public List<string> Tags { get; set; } = [];
    }
}
