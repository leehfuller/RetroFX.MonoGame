namespace RetroFX.Raster;

public enum RasterMode { HorizontalWave, VerticalWave, WaterReflection, HeatShimmer, RasterBars, CopperGradient, Mosaic, LineScale, ColumnScroll, ScanlineTransition, PaletteCycle, PaletteTransition }
public sealed record RasterSettings
{
    public RasterMode Mode { get; init; }
    public double Strength { get; init; } = 8;
    public double Frequency { get; init; } = .1;
    public double Speed { get; init; } = 2;
    public double Offset { get; init; }
    public int StartLine { get; init; }
    public int EndLine { get; init; } = int.MaxValue;
    public int MosaicSize { get; init; } = 6;
}
/// <summary>Native scanline/column techniques informed by Tilengine's documented raster model; no tile engine dependency.</summary>
public static class RasterProcessor
{
    public static void Apply(ReadOnlySpan<uint> source, Span<uint> target, int width, int height, double time, RasterSettings s)
    {
        if (width <= 0 || height <= 0 || source.Length < (long)width * height || target.Length < (long)width * height) throw new ArgumentException("Invalid raster dimensions.");
        if (source.Overlaps(target)) throw new ArgumentException("Raster processing requires distinct buffers.");
        if (!double.IsFinite(time) || !double.IsFinite(s.Strength) || !double.IsFinite(s.Frequency) || !double.IsFinite(s.Speed)) throw new ArgumentException("Raster parameters must be finite.");
        int Wrap(int n, int m) => (n % m + m) % m;
        for (int y = 0; y < height; y++) for (int x = 0; x < width; x++)
        {
            int sx = x, sy = y, i = y * width + x;
            if (y < s.StartLine || y > s.EndLine) { target[i] = source[i]; continue; }
            double phase = time * s.Speed + s.Offset;
            switch (s.Mode)
            {
                case RasterMode.HorizontalWave: sx += (int)(Math.Sin(y * s.Frequency + phase) * s.Strength); break;
                case RasterMode.VerticalWave: sy += (int)(Math.Sin(x * s.Frequency + phase) * s.Strength); break;
                case RasterMode.ColumnScroll: sy += (int)(Math.Sin(x / 8 * s.Frequency * 8 + phase) * s.Strength); break;
                case RasterMode.HeatShimmer: sx += (int)(Math.Sin(y * s.Frequency + phase * 3) * s.Strength * (1 - (double)y / height)); break;
                case RasterMode.WaterReflection: if (y > height / 2) { sy = height - y; sx += (int)(Math.Sin(y * s.Frequency - phase) * s.Strength * y / height); } break;
                case RasterMode.Mosaic: int block = Math.Clamp(s.MosaicSize, 1, 256); sx = x / block * block; sy = y / block * block; break;
                case RasterMode.LineScale: double scale = 1 + .45 * Math.Sin(y * s.Frequency + phase); sx = (int)((x - width / 2) / scale + width / 2); break;
                case RasterMode.ScanlineTransition: if ((double)x / width < FxMath.Wrap(time / 3 + Math.Sin(y * .07) * .1, 1)) { target[i] = 0; continue; } break;
            }
            uint c = source[Wrap(sy, height) * width + Wrap(sx, width)];
            if (s.Mode is RasterMode.RasterBars or RasterMode.CopperGradient)
            {
                double v = s.Mode == RasterMode.RasterBars ? Math.Pow(Math.Max(0, Math.Sin(y * .08 + phase)), 5) : (double)y / height;
                c = PixelCanvas.Mix(c, PixelCanvas.Rgba((int)(128 + 127 * Math.Sin(phase + y * .03)), (int)(128 + 127 * Math.Sin(phase + y * .03 + 2)), (int)(128 + 127 * Math.Sin(phase + y * .03 + 4))), v * .8);
            }
            if (s.Mode == RasterMode.PaletteCycle)
            { int r = (int)(c & 255), g = (int)(c >> 8 & 255), b = (int)(c >> 16 & 255); double k = .5 + .5 * Math.Sin(phase); c = PixelCanvas.Mix(c, PixelCanvas.Rgba(g, b, r, (int)(c >> 24)), k); }
            if (s.Mode == RasterMode.PaletteTransition) c = PixelCanvas.Mix(c, PixelCanvas.Rgba((int)(c >> 16 & 255), (int)(c & 255), (int)(c >> 8 & 255)), .5 + .5 * Math.Sin(phase));
            target[i] = c;
        }
    }
}
