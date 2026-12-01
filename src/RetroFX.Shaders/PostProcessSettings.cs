// This Source Code Form is subject to the Mozilla Public License, v. 2.0.
// See licenses/MPL-2.0.txt. VesperaFX-informed CPU reference, converted for RetroFX.
namespace RetroFX.Shaders;

public enum PostProcessMode { Pixelation, PaletteRemap, BayerDither, Quantization, Crt, Scanlines, ColorSeparation, Vhs, Warp, Banding, Vignette, Sharpen }
public record PostProcessSettings
{
    public PostProcessMode Mode { get; init; }
    public float Strength { get; init; } = .35f;
    public float PixelSize { get; init; } = 4;
    public float Levels { get; init; } = 5;
    public float Curvature { get; init; } = .08f;
}
public sealed record CrtSettings : PostProcessSettings
{
    public CrtSettings() { Mode = PostProcessMode.Crt; }
    public float ScanlineStrength { get => Strength; init => Strength = value; }
}
/// <summary>CPU reference used by the headless validator and baker. GPU execution is provided by RetroFX.MonoGame.</summary>
public static class PostProcessReference
{
    private static readonly int[] Bayer = [0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5];
    public static void Apply(ReadOnlySpan<uint> input, Span<uint> output, int w, int h, double time, PostProcessSettings s)
    {
        if (w <= 0 || h <= 0 || input.Length < (long)w * h || output.Length < (long)w * h || input.Overlaps(output)) throw new ArgumentException("Invalid post-process buffers.");
        if (!float.IsFinite(s.Strength) || !float.IsFinite(s.PixelSize) || !float.IsFinite(s.Levels) || !float.IsFinite(s.Curvature)) throw new ArgumentException("Settings must be finite.");
        int levels = Math.Clamp((int)s.Levels, 2, 256), block = Math.Clamp((int)s.PixelSize, 1, 128);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
        {
            int sx = x, sy = y;
            if (s.Mode == PostProcessMode.Pixelation) { sx = x / block * block; sy = y / block * block; }
            if (s.Mode is PostProcessMode.Crt or PostProcessMode.Warp)
            {
                double u = (double)x / w - .5, v = (double)y / h - .5, r2 = u * u + v * v;
                sx = (int)((u * (1 + s.Curvature * r2) + .5) * w); sy = (int)((v * (1 + s.Curvature * r2) + .5) * h);
                if ((uint)sx >= w || (uint)sy >= h) { output[y * w + x] = 0; continue; }
            }
            if (s.Mode == PostProcessMode.Vhs) sx = Math.Clamp(x + (int)(Math.Sin(y * .1 + time * 12) * 5 * s.Strength), 0, w - 1);
            uint c = input[sy * w + sx]; double r = c & 255, g = c >> 8 & 255, b = c >> 16 & 255;
            switch (s.Mode)
            {
                case PostProcessMode.ColorSeparation: case PostProcessMode.Vhs:
                    int offset = Math.Max(1, (int)(s.Strength * 12)); r = input[sy * w + Math.Min(w - 1, sx + offset)] & 255; b = input[sy * w + Math.Max(0, sx - offset)] >> 16 & 255; break;
                case PostProcessMode.PaletteRemap:
                    double luma = .299 * r + .587 * g + .114 * b; r = Math.Floor(luma / 255 * 4) * 255 / 4 * .7; g = Math.Floor(luma / 255 * 4) * 255 / 4; b = Math.Floor(luma / 255 * 4) * 255 / 4 * .8; break;
                case PostProcessMode.BayerDither:
                    double d = ((Bayer[(y & 3) * 4 + (x & 3)] + .5) / 16.0 - .5) * 255 / (levels - 1); r += d; g += d; b += d; goto case PostProcessMode.Quantization;
                case PostProcessMode.Quantization: case PostProcessMode.Banding:
                    double step = 255.0 / (levels - 1); r = Math.Floor(r / step + .5) * step; g = Math.Floor(g / step + .5) * step; b = Math.Floor(b / step + .5) * step; break;
                case PostProcessMode.Crt: case PostProcessMode.Scanlines:
                    double k = y % 2 == 0 ? 1 - s.Strength : 1; r *= k; g *= k; b *= k; break;
                case PostProcessMode.Vignette:
                    double dx = (double)x / w - .5, dy = (double)y / h - .5, v = 1 - s.Strength * (dx * dx + dy * dy) * 2; r *= v; g *= v; b *= v; break;
                case PostProcessMode.Sharpen:
                    uint n = input[Math.Max(0, y - 1) * w + x], south = input[Math.Min(h - 1, y + 1) * w + x], e = input[y * w + Math.Min(w - 1, x + 1)], west = input[y * w + Math.Max(0, x - 1)];
                    r += (r * 4 - ((n & 255) + (south & 255) + (e & 255) + (west & 255))) * s.Strength;
                    g += (g * 4 - ((n >> 8 & 255) + (south >> 8 & 255) + (e >> 8 & 255) + (west >> 8 & 255))) * s.Strength;
                    b += (b * 4 - ((n >> 16 & 255) + (south >> 16 & 255) + (e >> 16 & 255) + (west >> 16 & 255))) * s.Strength; break;
            }
            output[y * w + x] = PixelCanvas.Rgba((int)r, (int)g, (int)b, (int)(c >> 24));
        }
    }
}
