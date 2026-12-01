using System.Text.Json;
using System.Text.Json.Serialization;
using System.Numerics;
namespace RetroFX.Serialization;

public sealed record EffectPreset
{
    public int Version { get; init; } = 1;
    public string EffectId { get; init; } = "";
    public uint Seed { get; init; } = 1;
    public float Scale { get; init; } = 1;
    public float Intensity { get; init; } = 1;
    public bool? Loop { get; init; }
    public bool Smooth { get; init; }
    public string[]? Palette { get; init; }
    public Dictionary<string, float> Parameters { get; init; } = [];
    public EffectOptions ToOptions(Vector2 position = default)
    {
        if (Version != 1 || string.IsNullOrWhiteSpace(EffectId)) throw new InvalidDataException("Unsupported preset version or missing effect ID.");
        var options = new EffectOptions { Position = position, Seed = Seed, Scale = Scale, Intensity = Intensity, Loop = Loop, Smooth = Smooth, Parameters = Parameters, Palette = Palette?.Select(PixelCanvas.Hex).ToArray() };
        options.Validate(); return options;
    }
}
public static class PresetJson
{
    public static JsonSerializerOptions Settings { get; } = new() { WriteIndented = true, PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
    public static EffectPreset Load(string path)
    { var p = JsonSerializer.Deserialize<EffectPreset>(File.ReadAllText(path), Settings) ?? throw new InvalidDataException("Empty preset."); p.ToOptions(); return p; }
    public static void Save(string path, EffectPreset preset)
    { preset.ToOptions(); File.WriteAllText(path, JsonSerializer.Serialize(preset, Settings)); }
}
