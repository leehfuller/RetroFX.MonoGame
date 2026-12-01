using RetroFX;
using RetroFX.Presets;
using System.Text.Json;
var registry = BuiltInCatalog.Create(); var reports = new List<object>(); int failed = 0;
Directory.CreateDirectory("artifacts/validation");
foreach (var d in registry.Definitions)
{
    try
    {
        var canvas = new PixelCanvas(160, 90); uint[] output = new uint[160 * 90];
        using var instance = d.Create(new() { Position = new(80, 45), Seed = 1234 });
        int occupied = 0, stray = 0;
        foreach (double time in new[] { .05, .2, .5, .9 }.Select(f => f * d.Duration))
        {
            instance.Seek(time); canvas.Clear(); if (d.Metadata.Kind is EffectKind.Shader or EffectKind.Raster) TestScene.Render(canvas, time);
            instance.Render(canvas); canvas.Composite(output); occupied += output.Count(c => c >> 24 != 0);
            for (int y = 1; y < 89; y++) for (int x = 1; x < 159; x++) { int i = y * 160 + x; if (output[i] >> 24 != 0 && output[i - 1] >> 24 == 0 && output[i + 1] >> 24 == 0 && output[i - 160] >> 24 == 0 && output[i + 160] >> 24 == 0) stray++; }
        }
        if (occupied == 0) throw new Exception("All sampled frames empty.");
        reports.Add(new { d.Id, status = "SmokePassed", occupiedPixels = occupied, isolatedPixels = stray, visualParity = "NotCompared", note = "Isolated pixels are diagnostic; sparks and snow intentionally contain them." });
        PngWriter.Save("artifacts/validation/" + d.Id.Replace('/', '-') + ".png", 160, 90, output);
    }
    catch (Exception e) { failed++; reports.Add(new { d.Id, status = "Failed", error = e.Message }); }
}
File.WriteAllText("artifacts/validation/report.json", JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"{reports.Count - failed}/{reports.Count} native effects passed render smoke checks. Visual source parity is not implied.");
return failed == 0 ? 0 : 1;
