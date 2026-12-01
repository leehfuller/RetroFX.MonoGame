using RetroFX;
using RetroFX.Presets;
using RetroFX.Serialization;
using System.Globalization;

try
{
    var arguments = new Dictionary<string, string>();
    for (int i = 0; i < args.Length; i++)
    {
        if (args[i] is "--all" or "--help") arguments[args[i]] = "true";
        else if (args[i].StartsWith("--") && i + 1 < args.Length) arguments[args[i]] = args[++i];
        else throw new ArgumentException("Expected --name value.");
    }
    string Get(string key, string fallback) => arguments.GetValueOrDefault("--" + key, fallback);
    if (arguments.ContainsKey("--help")) { Console.WriteLine("Baker --effect ID | --all [--group PREFIX] [--fps 30] [--duration 2] [--seed 1234] [--width 128] [--height 128] [--output exports] [--preset FILE]"); return 0; }
    int fps = int.Parse(Get("fps", "30")), width = int.Parse(Get("width", "128")), height = int.Parse(Get("height", "128"));
    double duration = double.Parse(Get("duration", "2"), CultureInfo.InvariantCulture); uint seed = uint.Parse(Get("seed", "1234"));
    var registry = BuiltInCatalog.Create(); var preset = arguments.TryGetValue("--preset", out var file) ? PresetJson.Load(file) : null;
    var definitions = arguments.ContainsKey("--all") || arguments.ContainsKey("--group") ? registry.Definitions.Where(d => d.Id.StartsWith(Get("group", ""), StringComparison.Ordinal)) : [registry.Get(preset?.EffectId ?? Get("effect", "procedural/explosion"))];
    int count = 0;
    foreach (var d in definitions)
    {
        var options = preset?.ToOptions(new(width / 2f, height / 2f)) ?? new EffectOptions { Position = new(width / 2f, height / 2f), Seed = seed };
        SpriteSheetExporter.Export(d, options, Path.Combine(Get("output", "exports"), d.Id.Replace('/', '-')), fps, duration, width, height);
        Console.WriteLine("Baked " + d.Id); count++;
    }
    if (count == 0) throw new ArgumentException("No matching effects.");
    return 0;
}
catch (Exception e) when (e is ArgumentException or IOException or FormatException or KeyNotFoundException or OverflowException)
{ Console.Error.WriteLine(e.Message); return 1; }
