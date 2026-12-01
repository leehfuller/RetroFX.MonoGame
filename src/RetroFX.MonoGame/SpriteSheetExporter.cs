using System.Text.Json;
using Microsoft.Xna.Framework.Graphics;
namespace RetroFX;

public static class SpriteSheetExporter
{
    public static void Export(GraphicsDevice device, IEffectDefinition definition, EffectOptions options, string output, int fps = 30, double duration = 2, int width = 128, int height = 128)
        => Export(definition, options, output, fps, duration, width, height);
    /// <summary>Bakes using shared native CPU renderers; shader entries use the documented CPU reference.</summary>
    public static void Export(IEffectDefinition definition, EffectOptions options, string output, int fps = 30, double duration = 2, int width = 128, int height = 128)
    {
        if (fps < 1 || fps > 240 || duration <= 0 || !double.IsFinite(duration) || duration > 60) throw new ArgumentOutOfRangeException(nameof(duration));
        int count = checked((int)Math.Ceiling(fps * duration)), cols = (int)Math.Ceiling(Math.Sqrt(count)), rows = (count + cols - 1) / cols;
        long total = (long)width * height * cols * rows;
        if (width < 1 || height < 1 || total > 64_000_000) throw new ArgumentOutOfRangeException(nameof(width), "Sheet budget is 64 million pixels.");
        int sw = checked(width * cols), sh = checked(height * rows);
        uint[] sheet = new uint[(int)total], light = new uint[(int)total], rgba = new uint[width * height]; var canvas = new PixelCanvas(width, height);
        var frameMetadata = new List<object>(); using var instance = definition.Create(options);
        for (int frame = 0; frame < count; frame++)
        {
            double time = (double)frame / fps; canvas.Clear();
            if (definition.Metadata.Kind is EffectKind.Raster or EffectKind.Shader) TestScene.Render(canvas, time);
            instance.Seek(time); instance.Render(canvas); canvas.Composite(rgba);
            int ox = frame % cols * width, oy = frame / cols * height;
            for (int y = 0; y < height; y++)
            { rgba.AsSpan(y * width, width).CopyTo(sheet.AsSpan((oy + y) * sw + ox)); canvas.Light.AsSpan(y * width, width).CopyTo(light.AsSpan((oy + y) * sw + ox)); }
            frameMetadata.Add(new { index = frame, time, x = ox, y = oy, width, height, pivot = new { x = options.Position.X, y = options.Position.Y } });
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
        PngWriter.Save(output + ".png", sw, sh, sheet); PngWriter.Save(output + ".light.png", sw, sh, light);
        File.WriteAllText(output + ".json", JsonSerializer.Serialize(new { version = 1, effect = definition.Id, fps, duration, seed = options.Seed, loop = options.Loop ?? definition.Loop, width = sw, height = sh, implementation = definition.Metadata.Kind == EffectKind.Shader ? "CPU reference" : "native runtime", frames = frameMetadata }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
