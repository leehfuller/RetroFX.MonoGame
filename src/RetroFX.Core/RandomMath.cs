namespace RetroFX;

// Adapted from PixelFX src/core/math.js, MIT, Copyright 2026 Patch and Hugo Duprez.
public struct SeededRandom(uint seed)
{
    private uint state = seed == 0 ? 1 : seed;
    public double Next()
    {
        unchecked
        {
            uint t = state += 0x6d2b79f5;
            t = (t ^ (t >> 15)) * (t | 1);
            t ^= t + (t ^ (t >> 7)) * (t | 61);
            return (t ^ (t >> 14)) / 4294967296.0;
        }
    }
    public double Range(double a, double b) => a + (b - a) * Next();
    public int Int(int a, int b) => (int)Math.Floor(Range(a, b + 1));
    public static uint Hash(params int[] values)
    {
        unchecked
        {
            uint h = 0x9e3779b9;
            foreach (int n in values) { h = (h ^ (uint)n) * 0x85ebca6b; h ^= h >> 13; h *= 0xc2b2ae35; h ^= h >> 16; }
            return h;
        }
    }
    private static uint Fold(uint h, int n)
    { unchecked { h = (h ^ (uint)n) * 0x85ebca6b; h ^= h >> 13; h *= 0xc2b2ae35; return h ^ (h >> 16); } }
    public static uint Hash(int a, int b) => Fold(Fold(0x9e3779b9, a), b);
    public static uint Hash(int a, int b, int c) => Fold(Fold(Fold(0x9e3779b9, a), b), c);
    public static double Value(int a, int b = 0, int c = 0) => Hash(a, b, c) / 4294967296.0;
    public static double Noise(double x, double y, int seed)
    {
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
        double fx = x - ix, fy = y - iy, u = fx * fx * (3 - 2 * fx), v = fy * fy * (3 - 2 * fy);
        return FxMath.Lerp(FxMath.Lerp(Value(ix, iy, seed), Value(ix + 1, iy, seed), u),
            FxMath.Lerp(Value(ix, iy + 1, seed), Value(ix + 1, iy + 1, seed), u), v) * 2 - 1;
    }
}
public static class FxMath
{
    public const double Tau = Math.PI * 2;
    public static double Lerp(double a, double b, double t) => a + (b - a) * t;
    public static double Wrap(double x, double m) => (x % m + m) % m;
    public static double Saturate(double x) => Math.Clamp(x, 0, 1);
    public static double Smooth(double t) { t = Saturate(t); return t * t * (3 - 2 * t); }
    public static double OutCubic(double t) => 1 - Math.Pow(1 - Saturate(t), 3);
}
public enum CurveInterpolation { Linear, Step, SmoothStep, Cubic }
public readonly record struct CurveKey(float Time, float Value);
public sealed class Curve
{
    public CurveKey[] Keys { get; }
    public CurveInterpolation Interpolation { get; }
    public Curve(IEnumerable<CurveKey> keys, CurveInterpolation interpolation = CurveInterpolation.Linear)
    {
        Keys = keys.OrderBy(k => k.Time).ToArray(); Interpolation = interpolation;
        if (Keys.Length == 0 || Keys.Any(k => !float.IsFinite(k.Time) || !float.IsFinite(k.Value)) || Keys.Zip(Keys.Skip(1)).Any(k => k.First.Time == k.Second.Time)) throw new ArgumentException("Curve keys must be finite and unique.");
    }
    public float Evaluate(float time)
    {
        if (time <= Keys[0].Time) return Keys[0].Value;
        for (int i = 1; i < Keys.Length; i++) if (time < Keys[i].Time)
        {
            float t = (time - Keys[i - 1].Time) / (Keys[i].Time - Keys[i - 1].Time);
            t = Interpolation switch { CurveInterpolation.Step => 0, CurveInterpolation.SmoothStep => t * t * (3 - 2 * t), CurveInterpolation.Cubic => t * t * t, _ => t };
            return float.Lerp(Keys[i - 1].Value, Keys[i].Value, t);
        }
        return Keys[^1].Value;
    }
}
