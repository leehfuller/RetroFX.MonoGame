namespace RetroFX.Procedural;

public delegate void ProceduralRenderer(PixelCanvas canvas, double time, EffectOptions options);
public sealed class ProceduralDefinition(string id, EffectMetadata metadata, double duration, bool loop, ProceduralRenderer renderer) : IEffectDefinition
{
    public string Id { get; } = id;
    public EffectMetadata Metadata { get; } = metadata;
    public double Duration { get; } = duration > 0 ? duration : throw new ArgumentOutOfRangeException(nameof(duration));
    public bool Loop { get; } = loop;
    public IEffectInstance Create(EffectOptions options) { options.Validate(); return new Instance(this, options, renderer); }
    private sealed class Instance(ProceduralDefinition d, EffectOptions o, ProceduralRenderer renderer) : EffectInstance(d, o)
    {
        public override void Render(PixelCanvas canvas)
        {
            if (!IsAlive) return;
            var pos = Position; canvas.Place(pos.X, pos.Y, Options.Scale, Options.Smooth, Options.Intensity);
            renderer(canvas, LocalTime, Options);
        }
    }
}

/// <summary>Original RetroFX recipes, deliberately separate from unported source effect IDs.</summary>
public static class Recipes
{
    public static readonly uint[] Fire = [0xff100b1f, 0xff18114a, 0xff1c1d8c, 0xff1a3acc, 0xff1f70f2, 0xff35aeff, 0xff7ae2ff, 0xffd6f8ff];
    public static readonly uint[] Electric = [0xff2e0f0a, 0xff782a17, 0xffd05025, 0xffff8c3f, 0xffffc87c, 0xfffff0c8, 0xffffffff];
    public static uint Pick(EffectOptions o, double t, uint[]? fallback = null)
    { var p = o.Palette ?? fallback ?? Fire; return p[Math.Clamp((int)(t * p.Length), 0, p.Length - 1)]; }
    public static void Explosion(PixelCanvas p, double t, EffectOptions o)
    {
        double u = t / 2.4, envelope = Math.Pow(1 - Math.Min(1, u), 2), radius = 5 + 55 * FxMath.OutCubic(u * 2);
        if (t < .09) { p.Disc(0, 0, 9 + t * 120, 0xffffffff); p.Glow(0, 0, 100, Pick(o, .8), 1 - t / .09); }
        for (int i = 0; i < 18; i++)
        {
            double a = SeededRandom.Value(i, (int)o.Seed) * FxMath.Tau, r = radius * (.25 + .7 * SeededRandom.Value(i, (int)o.Seed, 2));
            double x = Math.Cos(a) * r, y = Math.Sin(a) * r - t * 10, size = (8 + 10 * SeededRandom.Value(i, 3)) * Math.Sin(Math.Min(1, t * 4) * Math.PI / 2) * envelope;
            if (t > .15) p.Disc(x, y, Math.Max(0, size + t * 4), 0xff4b3e43, envelope * .5, true);
            p.Disc(x - 1, y - 2, size, Pick(o, envelope * (.5 + SeededRandom.Value(i, 8) * .5)), envelope);
            p.Glow(x, y, size * 2, Pick(o, .6), envelope * .13);
        }
        p.Ring(0, 0, radius * 1.45, Pick(o, .8), envelope, .55);
        for (int i = 0; i < 45; i++)
        {
            double a = SeededRandom.Value(i, (int)o.Seed, 4) * FxMath.Tau, v = 30 + 100 * SeededRandom.Value(i, 5), x = Math.Cos(a) * v * t, y = Math.Sin(a) * v * t + 40 * t * t;
            p.Line(x, y, x - Math.Cos(a) * 5 * envelope, y - Math.Sin(a) * 5 * envelope, Pick(o, .9), envelope);
        }
    }
    public static void Lightning(PixelCanvas p, double t, EffectOptions o)
    {
        int seed = (int)o.Seed + (int)(t * 12); double lastX = -70, lastY = 0;
        for (int i = 1; i <= 18; i++)
        {
            double x = -70 + i * 8, y = i == 18 ? 0 : (SeededRandom.Value(i, seed) - .5) * 26;
            p.Line(lastX, lastY - 1, x, y - 1, Pick(o, .55, Electric)); p.Line(lastX, lastY, x, y, 0xffffffff);
            p.Glow(x, y, 18, Pick(o, .6, Electric), .45);
            if (i % 4 == 0) p.Line(x, y, x + 10, y - 20 * SeededRandom.Value(i, seed, 3), Pick(o, .6, Electric));
            lastX = x; lastY = y;
        }
    }
    public static void Plasma(PixelCanvas p, double t, EffectOptions o)
    {
        for (int y = -36; y <= 36; y++) for (int x = -36; x <= 36; x++)
        {
            double r = Math.Sqrt(x * x + y * y); if (r > 35) continue;
            double v = Math.Sin(x * .15 + t * 3) + Math.Sin(y * .2 - t * 2) + Math.Sin(r * .3 - t * 5);
            p.Pixel(x, y, Pick(o, .5 + v / 6, Electric), FxMath.Saturate((35 - r) / 5));
        }
        p.Glow(0, 0, 65, Pick(o, .6, Electric), .3);
    }
    public static void Shield(PixelCanvas p, double t, EffectOptions o)
    {
        double r = o.Parameter("radius", 40);
        for (int i = 0; i < 100; i++)
        {
            double a = i * FxMath.Tau / 100, k = .4 + .6 * Math.Pow(Math.Max(0, Math.Sin(a * 4 - t * 3)), 2);
            p.Pixel(Math.Cos(a) * r, Math.Sin(a) * r, Pick(o, k, Electric), k); p.Glow(Math.Cos(a) * r, Math.Sin(a) * r, 6, Pick(o, .6, Electric), k * .2);
        }
        p.Ring(0, 0, r - 3, Pick(o, .5, Electric), .4);
    }
    public static void Water(PixelCanvas p, double t, EffectOptions o)
    {
        for (int i = 0; i < 5; i++)
        {
            double u = FxMath.Wrap(t / 2 - i * .2, 1), r = 3 + 65 * FxMath.OutCubic(u);
            p.Ring(0, 0, r, Pick(o, 1 - u * .6, Electric), Math.Pow(1 - u, 1.5), .3);
        }
        p.Glow(0, 0, 20, Pick(o, .6, Electric), .2);
    }
    public static void Snow(PixelCanvas p, double t, EffectOptions o)
    {
        for (int i = 0; i < 100; i++)
        {
            double depth = .3 + SeededRandom.Value(i, 1) * .7, x = -150 + FxMath.Wrap(SeededRandom.Value(i, (int)o.Seed) * 300 + Math.Sin(t + i) * 10 + t * 8 * depth, 300), y = -85 + FxMath.Wrap(SeededRandom.Value(i, 5) * 170 + t * 22 * depth, 170);
            p.Disc(x, y, depth * 1.8, 0xfff8ecdb, depth);
        }
    }
    public static void Rain(PixelCanvas p, double t, EffectOptions o)
    {
        for (int i = 0; i < 140; i++)
        {
            double z = .3 + SeededRandom.Value(i, 4) * .7, y = -85 + FxMath.Wrap(SeededRandom.Value(i, (int)o.Seed) * 170 + t * 220 * z, 170), x = -150 + FxMath.Wrap(SeededRandom.Value(i, 2) * 300 - t * 32 * z, 300);
            p.Line(x, y, x + 2 * z, y - 9 * z, 0xffdbac75, z);
            if (y > 76) p.Ring(x, 80, (y - 76) * z, 0xffd6a05c, .5, .25);
        }
    }
    public static void Portal(PixelCanvas p, double t, EffectOptions o)
    {
        for (int i = 0; i < 70; i++)
        {
            double a = i * .4 + t * 2, r = 34 + Math.Sin(i * 3 + t * 5) * 5;
            p.Disc(Math.Cos(a) * r, Math.Sin(a) * r, 2, Pick(o, .3 + .7 * (i % 7) / 7.0, Electric));
            p.Glow(Math.Cos(a) * r, Math.Sin(a) * r, 9, Pick(o, .6, Electric), .12);
        }
        p.Ring(0, 0, 31, Pick(o, .9, Electric), .6);
    }
    public static void Beam(PixelCanvas p, double t, EffectOptions o)
    {
        double width = 4 + 2 * Math.Sin(t * 13);
        for (int x = -120; x < 120; x++)
        { p.Disc(x, Math.Sin(x * .1 - t * 8), width, Pick(o, .6, Electric)); p.Line(x, -1, x, 1, 0xffffffff); if (x % 8 == 0) p.Glow(x, 0, 18, Pick(o, .5, Electric), .3); }
    }
    public static void Transition(PixelCanvas p, double t, EffectOptions o)
    {
        double progress = FxMath.Wrap(t / 3, 1);
        for (int y = -90; y < 90; y++) for (int x = -160; x < 160; x++)
        { double threshold = (x + 160) / 320.0 + SeededRandom.Value(x / 4, y / 4, (int)o.Seed) * .2; if (threshold < progress * 1.2) p.Pixel(x, y, Pick(o, (y + 90) / 180.0, Electric)); }
    }
}
