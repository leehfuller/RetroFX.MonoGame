namespace RetroFX.Procedural;

// Port of PixelFX src/fx/projectiles/laser-bolt.js and required painter/beat/sparkle operations.
// Copyright (c) 2026 Patch; Copyright (c) 2026 Hugo Duprez. MIT. See THIRD_PARTY_NOTICES.md.
// Source commit: 5294518ce7c72e48b6100a744596e0acf57f2826. No visual-parity claim.
public static class PixelFxLaser
{
    public static readonly uint[] Palette = new[] { "#2a0610", "#5c0d1c", "#9a1428", "#d8243a", "#ff4d5e", "#ff8a94", "#ffd0d4", "#ffffff" }.Select(PixelCanvas.Hex).ToArray();
    public static IEffectDefinition Definition => new ProceduralDefinition("pixelfx/projectiles/laser-bolt",
        new("Laser bolt", "projectiles", EffectKind.Procedural, "pixelfx", "projectiles/laser-bolt", ["laser", "energy", "loop"], EffectCapabilities.Seek | EffectCapabilities.Pixel | EffectCapabilities.Light, "Ported", "SampledBufferMatch"), .5, true, Draw);
    public static void Draw(PixelCanvas p, double t, EffectOptions o)
    {
        var input = o.Palette ?? Palette;
        uint C(int i) => input[(int)Math.Floor(i * (input.Length - 1) / 7.0 + .5)];
        double L = o.Parameter("length", 40), ph = t / .5; int S = (int)o.Seed, fr = (int)Math.Floor(t * 30 + 1e-6);
        for (int i = 0; i < 14; i++)
        {
            var lifeRandom = new SeededRandom(SeededRandom.Hash(S, i, 911)); double life = lifeRandom.Range(.18, .3);
            for (double age = FxMath.Wrap(t - i * .5 / 14 + 1e-7, .5); age < life; age += .5)
            {
                var r = new SeededRandom(SeededRandom.Hash(S, i));
                double k = age / life, x0 = -L * .8 - age * r.Range(150, 230), len = r.Range(3, 7) * (1 - k * .5), y = .5 + Math.Sin(x0 * .25 + ph * FxMath.Tau * 2) * (.5 + k * 1.5) + r.Range(-.6, .6) * k;
                if (x0 - len < -106 || Random(fr, r.Int(0, 999)) < k * .5) continue;
                SourceLine(p, x0, y, x0 - len, y, _ => k < .3 ? C(5) : k < .6 ? C(4) : C(3));
                if (k < .4) p.Glow(x0 - len / 2, y, 4, C(4), .3 * (1 - k));
            }
        }
        // Evaluate the source shader at pixel centers.
        for (int yy = -5; yy <= 6; yy++) for (int xx = (int)Math.Floor(-L - 1); xx <= 4; xx++)
        {
            double x = xx + .5, y = yy + .5, d = -x + 3, u = d / (L + 3);
            if (u < 0 || u > 1) continue;
            double head = d < 3 ? Math.Sqrt(Math.Max(0, 1 - Math.Pow((3 - d) / 3, 2))) : 1;
            double w = (3.4 * Math.Pow(1 - u, .9) + .5) * head * (1 + .08 * Math.Sin(d * .9 - ph * FxMath.Tau * 4)), v = Math.Abs(y - .5) / w;
            if (v > 1.2 || v > 1 && (u > .5 || Random((int)Math.Floor(x), fr) > .6)) continue;
            int pulse = FxMath.Wrap(d * .05 - ph * 3, 1) < .12 ? 1 : 0;
            int lvl = v < .22 ? u < .6 ? 7 : 6 : v < .45 ? 6 - (u > .5 ? 1 : 0) : v < .72 ? 4 : v <= 1 ? 3 : 2;
            p.Pixel(xx, yy, C(Math.Min(7, lvl + (v < .72 ? pulse : 0))));
        }
        foreach (double s in new[] { 0.0, Math.PI }) for (double d = 2; d < L * .7; d++)
        {
            double a = d * .45 - ph * FxMath.Tau * 3 + s, y = .5 + Math.Sin(a) * (2.2 * (1 - d / L) + .6);
            if (Math.Cos(a) > .3) p.Pixel(-d, y, Math.Cos(a) > .8 ? 0xffffffff : C(6));
        }
        double g = .75 + .25 * Math.Sin(ph * FxMath.Tau * 2);
        Sparkle(p, 1, .5, 3 + Math.Floor(g * 2 + .5), C(6), C(4), .5);
        GlowLine(p, 1, .5, -L, .5, 9, C(3), .4);
        p.Glow(-2, .5, 20, C(3), .5 * g); p.Glow(1, .5, 6, 0xffffffff, .25);
    }
    private static double Random(int a, int b) => SeededRandom.Hash(a, b) / 4294967296.0;
    internal static void SourceLine(PixelCanvas p, double x0, double y0, double x1, double y1, Func<double, uint> color, Func<double, double>? alpha = null)
    {
        int x = (int)Math.Floor(x0), y = (int)Math.Floor(y0), ex = (int)Math.Floor(x1), ey = (int)Math.Floor(y1);
        int dx = Math.Abs(ex - x), dy = -Math.Abs(ey - y), sx = x < ex ? 1 : -1, sy = y < ey ? 1 : -1, err = dx + dy, n = Math.Max(1, Math.Max(dx, -dy)), i = 0;
        while (true) { double u = (double)i++ / n; p.Pixel(x, y, color(u), alpha?.Invoke(u) ?? 1); if (x == ex && y == ey) break; int e2 = 2 * err; if (e2 >= dy) { err += dy; x += sx; } if (e2 <= dx) { err += dx; y += sy; } }
    }
    internal static void Sparkle(PixelCanvas p, double x, double y, double r, uint core, uint edge, double glow)
    {
        int n = (int)Math.Floor(r + .5), X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
        if (n < 1) return;
        for (int i = 1; i <= n; i++) { uint c = i > n * .6 ? edge : core; p.Pixel(X + i, Y, c); p.Pixel(X - i, Y, c); p.Pixel(X, Y + i, c); p.Pixel(X, Y - i, c); }
        for (int dx = -1; dx <= 1; dx += 2) for (int dy = -1; dy <= 1; dy += 2)
        { if (n >= 3) p.Pixel(X + dx, Y + dy, core); if (n >= 6) p.Pixel(X + dx * 2, Y + dy * 2, edge); }
        p.Pixel(X, Y, 0xffffffff);
        p.Glow(x, y, 4 + n * 2, core, glow);
    }
    internal static void GlowLine(PixelCanvas p, double ax, double ay, double bx, double by, double radius, uint color, double strength)
    {
        ax = p.OriginX + ax * p.Scale; ay = p.OriginY + ay * p.Scale;
        bx = p.OriginX + bx * p.Scale; by = p.OriginY + by * p.Scale; radius *= p.Scale;
        double dx = bx - ax, dy = by - ay, len = Math.Max(1e-9, dx * dx + dy * dy);
        for (int y = Math.Max(0, (int)Math.Floor(Math.Min(ay, by) - radius)); y <= Math.Min(p.Height - 1, Math.Ceiling(Math.Max(ay, by) + radius)); y++)
        for (int x = Math.Max(0, (int)Math.Floor(Math.Min(ax, bx) - radius)); x <= Math.Min(p.Width - 1, Math.Ceiling(Math.Max(ax, bx) + radius)); x++)
        {
            double u = FxMath.Saturate(((x + .5 - ax) * dx + (y + .5 - ay) * dy) / len), ex = ax + dx * u - x - .5, ey = ay + dy * u - y - .5, d = Math.Sqrt(ex * ex + ey * ey) / radius;
            if (d >= 1) continue;
            int i = y * p.Width + x; uint c = p.Light[i]; double k = (1 - d) * (1 - d) * strength * p.Intensity;
            if (k <= .004) continue;
            p.Light[i] = PixelCanvas.Rgba((int)((c & 255) + (color & 255) * k), (int)((c >> 8 & 255) + (color >> 8 & 255) * k), (int)((c >> 16 & 255) + (color >> 16 & 255) * k));
        }
    }
}


