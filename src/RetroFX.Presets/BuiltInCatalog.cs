using System.Text.Json;
using RetroFX.Particles;
using RetroFX.Procedural;
using RetroFX.Combat;
using RetroFX.Raster;
using RetroFX.Shaders;
namespace RetroFX.Presets;

public sealed record SourceEntry
{
    public string Repository { get; init; } = "";
    public string SourceId { get; init; } = "";
    public string? NativeId { get; init; }
    public string Name { get; init; } = "";
    public string Category { get; init; } = "";
    public string? Description { get; init; }
    public string SourcePath { get; init; } = "";
    public string Commit { get; init; } = "";
    public string License { get; init; } = "";
    public string Status { get; init; } = "";
    public string Validation { get; init; } = "";
    public string[] Tags { get; init; } = [];
}
public static class BuiltInCatalog
{
    public static IReadOnlyList<SourceEntry> Sources { get; } = LoadSources();
    private static SourceEntry[] LoadSources()
    {
        using var stream = typeof(BuiltInCatalog).Assembly.GetManifestResourceStream("RetroFX.SourceInventory.json")!;
        return JsonSerializer.Deserialize<SourceEntry[]>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
    public static EffectRegistry Create() { var r = new EffectRegistry(); Register(r); return r; }
    public static void Register(EffectRegistry registry)
    {
        void Recipe(string id, string name, string category, double duration, bool loop, ProceduralRenderer renderer) => registry.Register(new ProceduralDefinition("procedural/" + id, new(name, category, EffectKind.Procedural), duration, loop, renderer));
        Recipe("explosion", "Layered fire explosion", "explosions", 2.4, false, Recipes.Explosion);
        Recipe("lightning", "Forked electric arc", "electricity", 1, true, Recipes.Lightning);
        Recipe("plasma", "Plasma field", "plasma", 6, true, Recipes.Plasma);
        Recipe("shield", "Energy shield", "magic", 6, true, Recipes.Shield);
        Recipe("water-ripples", "Pond ripple rings", "water", 2, true, Recipes.Water);
        Recipe("snow", "Layered snowfall", "weather", 8, true, Recipes.Snow);
        Recipe("rain", "Rain and splashes", "weather", 8, true, Recipes.Rain);
        Recipe("portal", "Summoning portal", "magic", 6, true, Recipes.Portal);
        Recipe("beam", "Energy beam", "lasers", 2, true, Recipes.Beam);
        Recipe("dissolve", "Noise dissolve wipe", "transitions", 3, true, Recipes.Transition);
        registry.Register(PixelFxLaser.Definition);
        registry.Register(PixelFxArrow.Definition);
        void Particle(string id, string name, EmitterSettings s, uint[]? palette = null, bool loop = true, double duration = 3) => registry.Register(new ParticleDefinition("particles/" + id, name, s, palette ?? Recipes.Fire, loop, duration));
        Particle("fire", "Rising flame", new() { Rate = 100, Speed = 28, Lifetime = 1.2f, Spread = .3f, Size = 6, Glow = .12f, Gravity = new(0, -10), Shape = EmissionShape.Line });
        Particle("smoke", "Billowing smoke", new() { Rate = 28, Speed = 13, Lifetime = 3, Size = 12, Soft = true, Glow = 0, Turbulence = 6, Gravity = new(1, -7) }, [0xff24201d, 0xff544d48, 0xff8f8479, 0xffc2b7ac]);
        Particle("sparks", "Impact sparks", new() { Rate = 0, Burst = 180, Speed = 90, Lifetime = 1, Size = 1.5f, Gravity = new(0, 90), Shape = EmissionShape.RadialBurst, Floor = 60, Drag = .8f }, null, false, 2);
        Particle("rocket-exhaust", "Rocket exhaust", new() { Rate = 180, Direction = MathF.PI, Spread = .2f, Speed = 100, Lifetime = .6f, Size = 4, Glow = .1f });
        Particle("fountain", "Water fountain", new() { Rate = 100, Speed = 80, Spread = .35f, Lifetime = 2.5f, Gravity = new(0, 90), Size = 1.5f, Glow = 0 }, Recipes.Electric);
        Particle("snow", "Snow emitter", new() { Rate = 45, Direction = MathF.PI / 2, Speed = 15, Lifetime = 5, Size = 1.3f, Glow = 0, Shape = EmissionShape.Line, Extents = new(100, 0) }, [0xffd8cbb5, 0xfff8eddb]);
        Particle("vortex", "Arcane vortex", new() { Rate = 90, Shape = EmissionShape.Ring, Radius = 35, Speed = 10, Lifetime = 2, Vortex = 3, Attraction = 25, Glow = .3f }, Recipes.Electric);
        Particle("embers", "Floating embers", new() { Rate = 20, Speed = 13, Lifetime = 4, Size = 1, Shape = EmissionShape.Rectangle, Extents = new(45, 15), Turbulence = 15 });
        foreach (var shape in Enum.GetValues<EmissionShape>())
            Particle("shapes/" + shape.ToString().ToLowerInvariant(), shape + " emitter", new() { Shape = shape, Path = [new(-40, 20), new(0, -30), new(40, 20)], Spread = .6f, Size = 2, Rate = 40 }, Recipes.Electric);
        foreach (var mode in Enum.GetValues<RasterMode>())
        {
            var captured = mode;
            registry.Register(new FilterDefinition("raster/" + Slug(mode.ToString()), new(mode.ToString(), "raster", EffectKind.Raster),
                (src, dst, w, h, t, o) => RasterProcessor.Apply(src, dst, w, h, t, new() { Mode = captured, Strength = o.Parameter("strength", 8), Frequency = o.Parameter("frequency", .1f), Speed = o.Parameter("speed", 2), StartLine = (int)o.Parameter("startLine", 0), EndLine = (int)o.Parameter("endLine", h - 1), MosaicSize = (int)o.Parameter("pixelSize", 6) })));
        }
        foreach (var mode in Enum.GetValues<PostProcessMode>())
        {
            var captured = mode;
            registry.Register(new FilterDefinition("shaders/" + Slug(mode.ToString()), new(mode.ToString(), "post-processing", EffectKind.Shader),
                (src, dst, w, h, t, o) => PostProcessReference.Apply(src, dst, w, h, t, new() { Mode = captured, Strength = o.Parameter("strength", .35f), PixelSize = o.Parameter("pixelSize", 4), Levels = o.Parameter("levels", 5), Curvature = o.Parameter("curvature", .08f) })));
        }
        CombatCatalog.Register(registry);
        registry.Register(new ProceduralDefinition("lighting/point-light", new("Dynamic point light", "lighting", EffectKind.Lighting), 4, true, (p, t, o) => p.Glow(0, 0, o.Parameter("radius", 60), o.Palette?[0] ?? 0xff71b5ff, .65 + .2 * Math.Sin(t * 3))));
    }
    public static string Slug(string name) => System.Text.RegularExpressions.Regex.Replace(name, "([a-z])([A-Z])", "$1-$2").ToLowerInvariant();
}
