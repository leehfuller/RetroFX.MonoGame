// Pixel/color/light buffer and glow operations adapted from PixelFX core/painter.js and fx.js.
// MIT, Copyright (c) 2026 Patch and Hugo Duprez. See THIRD_PARTY_NOTICES.md.
namespace RetroFX;

/// <summary>Reusable straight-alpha RGBA color buffer and separate additive RGB light buffer.</summary>
public sealed class PixelCanvas
{
    public int Width { get; }
    public int Height { get; }
    public uint[] Color { get; }
    public uint[] Light { get; }
    public double OriginX { get; set; }
    public double OriginY { get; set; }
    public double Scale { get; set; } = 1;
    public bool Smooth { get; set; }
    public double Intensity { get; set; } = 1;
    private static readonly int[] Bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
    public PixelCanvas(int width, int height)
    {
        if (width < 1 || height < 1 || (long)width * height > 16_777_216) throw new ArgumentOutOfRangeException(nameof(width));
        Width = width; Height = height; Color = new uint[width * height]; Light = new uint[width * height];
    }
    public void Clear() { Array.Clear(Color); Array.Clear(Light); }
    public void Place(double x, double y, double scale = 1, bool smooth = false, double intensity = 1)
    { OriginX = x; OriginY = y; Scale = scale; Smooth = smooth; Intensity = intensity; }
    public static uint Rgba(int r, int g, int b, int a = 255) => (uint)(Math.Clamp(r, 0, 255) | Math.Clamp(g, 0, 255) << 8 | Math.Clamp(b, 0, 255) << 16 | Math.Clamp(a, 0, 255) << 24);
    public static uint Hex(string value)
    {
        string s = value.TrimStart('#');
        if (s.Length == 3) s = string.Concat(s.SelectMany(c => new[] { c, c }));
        if (s.Length != 6) throw new FormatException("Expected #rrggbb.");
        uint n = Convert.ToUInt32(s, 16); return Rgba((int)(n >> 16), (int)(n >> 8 & 255), (int)(n & 255));
    }
    public static uint Mix(uint a, uint b, double t)
    {
        t = FxMath.Saturate(t);
        return Rgba((int)FxMath.Lerp(a & 255, b & 255, t), (int)FxMath.Lerp(a >> 8 & 255, b >> 8 & 255, t), (int)FxMath.Lerp(a >> 16 & 255, b >> 16 & 255, t));
    }
    public void Pixel(double x, double y, uint color, double alpha = 1)
    {
        if (alpha <= 0 || color == 0) return;
        int sx = (int)Math.Floor(OriginX + Math.Floor(x) * Scale), sy = (int)Math.Floor(OriginY + Math.Floor(y) * Scale);
        int size = Math.Max(1, (int)Math.Ceiling(Scale));
        for (int yy = sy; yy < sy + size; yy++) for (int xx = sx; xx < sx + size; xx++)
        {
            if ((uint)xx >= Width || (uint)yy >= Height) continue;
            if (Smooth) BlendAt(yy * Width + xx, color, alpha);
            else if (alpha >= 1 || alpha > (Bayer[(yy & 3) * 4 + (xx & 3)] + .5) / 16.0) Color[yy * Width + xx] = color;
        }
    }
    public void BlendAt(int i, uint color, double alpha)
    {
        alpha = FxMath.Saturate(alpha * (color >> 24) / 255.0);
        if (alpha <= .004) return;
        uint d = Color[i]; double da = (d >> 24) / 255.0, oa = alpha + da * (1 - alpha), k = alpha / oa;
        Color[i] = Rgba((int)FxMath.Lerp(d & 255, color & 255, k), (int)FxMath.Lerp(d >> 8 & 255, color >> 8 & 255, k), (int)FxMath.Lerp(d >> 16 & 255, color >> 16 & 255, k), (int)(oa * 255));
    }
    public void Line(double x0, double y0, double x1, double y1, uint color, double alpha = 1)
    {
        int n = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0))));
        if (n > 65536) throw new ArgumentOutOfRangeException(nameof(x1));
        for (int i = 0; i <= n; i++) { double t = (double)i / n; Pixel(FxMath.Lerp(x0, x1, t), FxMath.Lerp(y0, y1, t), color, alpha); }
    }
    public void Disc(double x, double y, double radius, uint color, double alpha = 1, bool soft = false)
    {
        if (radius <= 0) return;
        int x0 = Math.Max(0, (int)Math.Floor(OriginX + (x - radius) * Scale)), x1 = Math.Min(Width - 1, (int)Math.Ceiling(OriginX + (x + radius) * Scale));
        int y0 = Math.Max(0, (int)Math.Floor(OriginY + (y - radius) * Scale)), y1 = Math.Min(Height - 1, (int)Math.Ceiling(OriginY + (y + radius) * Scale));
        for (int yy = y0; yy <= y1; yy++) for (int xx = x0; xx <= x1; xx++)
        {
            double dx = (xx + .5 - OriginX) / Scale - x, dy = (yy + .5 - OriginY) / Scale - y, d = Math.Sqrt(dx * dx + dy * dy) / radius;
            double a = alpha * (soft ? Math.Max(0, 1 - d) : Smooth ? FxMath.Saturate((1 - d) * radius * Scale) : d <= 1 ? 1 : 0);
            if (a <= 0) continue;
            if (soft || Smooth) BlendAt(yy * Width + xx, color, a);
            else if (a >= 1 || a > (Bayer[(yy & 3) * 4 + (xx & 3)] + .5) / 16.0) Color[yy * Width + xx] = color;
        }
    }
    public void Ring(double x, double y, double radius, uint color, double alpha = 1, double sy = 1, double thickness = 1)
    {
        if (radius <= 0) return;
        int n = Math.Max(12, (int)(FxMath.Tau * radius * 2));
        for (int j = 0; j < Math.Max(1, (int)thickness); j++) for (int i = 0; i < n; i++)
        { double a = FxMath.Tau * i / n; Pixel(x + Math.Cos(a) * (radius + j), y + Math.Sin(a) * (radius + j) * sy, color, alpha); }
    }
    public void Glow(double x, double y, double radius, uint color, double strength = .5)
    {
        radius *= Scale; x = OriginX + x * Scale; y = OriginY + y * Scale;
        if (radius <= 0 || strength <= 0) return;
        for (int yy = Math.Max(0, (int)Math.Floor(y - radius)); yy <= Math.Min(Height - 1, Math.Ceiling(y + radius)); yy++)
        for (int xx = Math.Max(0, (int)Math.Floor(x - radius)); xx <= Math.Min(Width - 1, Math.Ceiling(x + radius)); xx++)
        {
            double dx = xx + .5 - x, dy = yy + .5 - y, d2 = (dx * dx + dy * dy) / (radius * radius);
            if (d2 >= 1) continue;
            double f = 1 - Math.Sqrt(d2), k = f * f * strength * Intensity;
            if (k <= .004) continue;
            int i = yy * Width + xx; uint c = Light[i];
            Light[i] = Rgba((int)((c & 255) + (color & 255) * k), (int)((c >> 8 & 255) + (color >> 8 & 255) * k), (int)((c >> 16 & 255) + (color >> 16 & 255) * k));
        }
    }
    public void Composite(Span<uint> destination, int channel = 0)
    {
        if (destination.Length < Color.Length) throw new ArgumentException("Output too small.");
        for (int i = 0; i < Color.Length; i++)
        {
            uint c = Color[i], l = Light[i];
            if (channel == 1) { destination[i] = c; continue; }
            if (channel == 2) { destination[i] = (l & 0xffffff) == 0 ? 0 : l; continue; }
            double a = (c >> 24) / 255.0, la = Math.Max(l & 255, Math.Max(l >> 8 & 255, l >> 16 & 255)) / 255.0;
            double na = Math.Max(a, la);
            destination[i] = na == 0 ? 0 : Rgba((int)(((c & 255) * a + (l & 255)) / na), (int)(((c >> 8 & 255) * a + (l >> 8 & 255)) / na), (int)(((c >> 16 & 255) * a + (l >> 16 & 255)) / na), (int)(na * 255));
        }
    }
}
