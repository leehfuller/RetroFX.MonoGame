using System.Numerics;
using System.Security.Cryptography;
using RetroFX;
using RetroFX.Presets;
using RetroFX.Particles;
using RetroFX.Animation;
using RetroFX.Serialization;
using RetroFX.Raster;
using RetroFX.Shaders;

int passed = 0, failed = 0;
void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
void Test(string name, Action action) { try { action(); passed++; Console.WriteLine("PASS " + name); } catch (Exception e) { failed++; Console.Error.WriteLine("FAIL " + name + ": " + e.Message); } }
void Throws<T>(Action a) where T : Exception { try { a(); } catch (T) { return; } throw new Exception("Expected " + typeof(T).Name); }
var registry = BuiltInCatalog.Create();
string Hash(PixelCanvas canvas)
{ uint[] outp = new uint[canvas.Color.Length]; canvas.Composite(outp); return Convert.ToHexString(SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(outp.AsSpan()))); }
Test("Registry rejects duplicate and unknown IDs", () => { Throws<ArgumentException>(() => registry.Register(registry.Definitions.First())); Throws<KeyNotFoundException>(() => registry.Get("not-a-real-port")); });
Test("Source inventory keeps every distinct identity", () => { Check(BuiltInCatalog.Sources.Count >= 438, "Incomplete inventory"); Check(BuiltInCatalog.Sources.Select(s => s.Repository + "/" + s.SourceId).Distinct().Count() == BuiltInCatalog.Sources.Count, "Duplicate inventory ID"); Check(BuiltInCatalog.Sources.All(s => s.Commit.Length == 40), "Missing commit"); });
Test("Mulberry32 known JavaScript sequence", () => { var r = new SeededRandom(1); Check(Math.Abs(r.Next() - .6270739405881613) < 1e-15, "Wrong first value"); Check(Math.Abs(r.Next() - .002735721180215478) < 1e-15, "Wrong second value"); });
Test("Fixed clock independent of input partition", () => { var a = new FixedClock(); var b = new FixedClock(); for (int i = 0; i < 30; i++) a.Advance(1.0 / 30, _ => {}); for (int i = 0; i < 144; i++) b.Advance(1.0 / 144, _ => {}); Check(a.Ticks == 120 && b.Ticks == 120, "Tick drift"); });
Test("Fixed clock bounded catchup preserves backlog", () => { var c = new FixedClock(120, 10); c.Advance(1, _ => {}); Check(c.Ticks == 10 && c.Backlog > .9, "Backlog dropped"); for (int i = 0; i < 11; i++) c.Advance(0, _ => {}); Check(c.Ticks == 120, "Catchup failed"); Throws<ArgumentOutOfRangeException>(() => c.Advance(double.NaN, _ => {})); });
Test("Particle simulation replay and frame-rate independence", () => {
    var d = registry.Get("particles/fire"); using var a = (ParticleInstance)d.Create(new() { Seed = 82 }); using var b = (ParticleInstance)d.Create(new() { Seed = 82 });
    for (int i = 0; i < 60; i++) a.Update(1.0 / 60); for (int i = 0; i < 30; i++) b.Update(1.0 / 30);
    Check(a.ParticleCount == b.ParticleCount && a.ParticleCount > 0, "Particle count mismatch");
    Check(a.Particles.SequenceEqual(b.Particles), "Particle state mismatch"); b.Seek(1); Check(a.Particles.SequenceEqual(b.Particles), "Replay mismatch");
});
Test("Particle budget and invalid path", () => { var d = new ParticleDefinition("test", "test", new() { Capacity = 3, Burst = 3, Rate = 10000 }, [0xffffffff]); using var p = d.Create(new()); p.Update(.1); Check(p.ParticleCount <= 3, "Capacity exceeded"); Throws<ArgumentException>(() => new EmitterSettings { Shape = EmissionShape.Path }.Validate()); });
Test("Following emitter leaves existing particles in world space", () =>
{
    Vector2 target = new(10, 10);
    var d = new ParticleDefinition("follow", "follow", new() { Rate = 0, Burst = 1, Speed = 0, Turbulence = 0, Drag = 0, Size = 1, Glow = 0 }, [0xffffffff]);
    using var p = (ParticleInstance)d.Create(new() { Position = new(10, 10), FollowTarget = () => target });
    var c = new PixelCanvas(60, 30); p.Render(c); string before = Hash(c); target = new(40, 10); c.Clear(); p.Render(c);
    Check(Hash(c) == before, "Existing particles incorrectly follow the moving origin");
});
Test("Pause, seek and stop lifecycle", () => { using var e = registry.Get("procedural/explosion").Create(new()); e.IsPaused = true; e.Update(.5); Check(e.Time == 0, "Pause moved time"); e.Seek(.3); Check(e.Time == .3, "Seek failed"); e.Stop(); Check(!e.IsAlive, "Stop failed"); Throws<ArgumentOutOfRangeException>(() => e.Seek(-1)); });
Test("Composite markers fire once across boundaries", () => { using var e = (CompositeInstance)registry.Get("combat/charged-plasma").Create(new()); var markers = new List<string>(); e.Marker += m => markers.Add(m.Name); e.Update(.8); e.Update(.8); Check(markers.Count(x => x == "Fired") == 1 && markers.Count(x => x == "Impact") == 1, "Lost or duplicate markers"); e.Seek(.1); Check(markers.Count == 5, "Seek emitted gameplay events"); });
Test("Recursive composites fail before allocation", () => { var r = new EffectRegistry(); var d = new CompositeDefinition("recursive", "recursive", 1, false, r, [new("recursive", 0, 1)]); r.Register(d); Throws<InvalidOperationException>(() => d.Create(new())); });
Test("Curves interpolate and clamp", () => { var c = new Curve([new(0, 0), new(1, 10)]); Check(c.Evaluate(.5f) == 5 && c.Evaluate(-1) == 0 && c.Evaluate(2) == 10, "Curve mismatch"); Throws<ArgumentException>(() => new Curve([new(0, 0), new(0, 1)])); });
Test("Preset JSON roundtrip and version rejection", () => { var p = new EffectPreset { EffectId = "particles/fire", Seed = 42, Palette = ["#fff", "#003366"], Parameters = new() { ["rate"] = 2 } }; string json = System.Text.Json.JsonSerializer.Serialize(p, PresetJson.Settings); var q = System.Text.Json.JsonSerializer.Deserialize<EffectPreset>(json, PresetJson.Settings)!; Check(q.ToOptions().Seed == 42 && q.ToOptions().Palette!.Length == 2, "Preset mismatch"); Throws<InvalidDataException>(() => (p with { Version = 9 }).ToOptions()); Throws<ArgumentOutOfRangeException>(() => (p with { Scale = -1 }).ToOptions()); });
Test("Raster mosaic maps blocks exactly and rejects aliasing", () => { uint[] input = Enumerable.Range(0, 64).Select(i => (uint)i | 0xff000000).ToArray(), output = new uint[64]; RasterProcessor.Apply(input, output, 8, 8, 0, new() { Mode = RasterMode.Mosaic, MosaicSize = 2 }); Check(output[0] == output[1] && output[0] == output[8] && output[2] == input[2], "Mosaic mismatch"); Throws<ArgumentException>(() => RasterProcessor.Apply(input, input, 8, 8, 0, new())); });
Test("Dithering remains quantized", () => { uint[] input = Enumerable.Repeat(0xff808080u, 64).ToArray(), output = new uint[64]; PostProcessReference.Apply(input, output, 8, 8, 0, new() { Mode = PostProcessMode.BayerDither, Levels = 2 }); Check(output.All(c => c == 0xff000000 || c == 0xffffffff) && output.Distinct().Count() == 2, "Dither levels invalid"); });
Test("Separate light channel preserves transparent black", () => { var c = new PixelCanvas(4, 4); uint[] output = new uint[16]; c.Composite(output); Check(output.All(x => x == 0), "Clear canvas not transparent"); c.Place(2, 2); c.Glow(0, 0, 2, 0xffffffff); c.Composite(output); Check(output.Any(x => x >> 24 != 0) && c.Color.All(x => x == 0), "Light composition failed"); });
Test("SpriteFX classic cadence preserves holds and simulation ticks", () =>
{
    var timeline = SpriteFxTimelineImporter.Import("""{"fps":30,"style":"classic","phases":[{"name":"flash","ticks":3,"fast":true,"events":["hit"]},{"name":"fade","ticks":5,"hold":2}],"layers":[{"kind":"field"}]}""");
    Check(timeline.Frames.Length == 6 && timeline.TotalTicks == 10, "Frame cadence or hold incorrect");
    Check(timeline.Phases[1].StartTick == 3 && timeline.Frames[^1].Ticks == 3, "Hold altered simulation clock");
    Check(timeline.UnsupportedLayerKinds.SequenceEqual(new[] { "field" }), "Unsupported renderer hidden");
    Check(timeline.LayerProgress(["fade"], 4) == .2 && timeline.LayerProgress(["fade"], 2) == null, "Layer span incorrect");
});
foreach (var definition in registry.Definitions)
{
    Test("Catalog deterministic/nonempty: " + definition.Id, () => {
        var a = new PixelCanvas(160, 90); var b = new PixelCanvas(160, 90); using var x = definition.Create(new() { Position = new(80,45), Seed = 1234 }); using var y = definition.Create(new() { Position = new(80,45), Seed = 1234 });
        bool any = false;
        foreach (double fraction in new[] { .1, .4, .7 }) {
            a.Clear(); b.Clear(); double time = definition.Duration * fraction;
            if (definition.Metadata.Kind is EffectKind.Shader or EffectKind.Raster) { TestScene.Render(a, time); TestScene.Render(b, time); }
            x.Seek(time); y.Seek(time); x.Render(a); y.Render(b); Check(Hash(a) == Hash(b), "Nondeterministic pixels"); any |= a.Color.Any(c => c != 0) || a.Light.Any(c => c != 0);
        }
        Check(any, "All sampled frames empty");
    });
}
foreach (var sourceId in new[] { "laser-bolt", "arrow" })
if (Directory.Exists("artifacts/parity/" + sourceId)) Test(sourceId + " source comparison at six times", () =>
{
    var reports = new List<object>(); int mismatch = 0;
    foreach (double t in new[] { 0, .05, .1, .2, .35, .49 })
    {
        int width = sourceId == "arrow" ? 112 : 128, origin = sourceId == "arrow" ? 92 : 108;
        var c = new PixelCanvas(width, 32); using var e = registry.Get("pixelfx/projectiles/" + sourceId).Create(new() { Position = new(origin, 16), Seed = 1234 }); e.Seek(t); e.Render(c);
        string name = t.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var expectedColor = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(File.ReadAllBytes($"artifacts/parity/{sourceId}/source-{name}.color"));
        var expectedLight = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(File.ReadAllBytes($"artifacts/parity/{sourceId}/source-{name}.light"));
        int colorDiff = 0, lightDiff = 0; for (int i = 0; i < c.Color.Length; i++) { if (c.Color[i] != expectedColor[i]) colorDiff++; if (c.Light[i] != expectedLight[i]) lightDiff++; }
        reports.Add(new { time = t, colorMismatches = colorDiff, lightMismatches = lightDiff, totalPixels = c.Color.Length }); mismatch += colorDiff + lightDiff;
        var rgba = new uint[c.Color.Length]; c.Composite(rgba); PngWriter.Save($"artifacts/parity/{sourceId}/native-{name}.png", width, 32, rgba);
    }
    File.WriteAllText($"artifacts/parity/{sourceId}/comparison.json", System.Text.Json.JsonSerializer.Serialize(reports, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
    Check(mismatch == 0, $"{mismatch} differing color/light pixels. Inspect comparison.json.");
});
Console.WriteLine($"{passed} passed, {failed} failed."); return failed == 0 ? 0 : 1;
