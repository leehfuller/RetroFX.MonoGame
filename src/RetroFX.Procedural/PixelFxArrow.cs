namespace RetroFX.Procedural;

// Native port of PixelFX projectiles/arrow.js, MIT, Copyright 2026 Patch and Hugo Duprez.
// Includes only the authored arrow and its source wind/glint algorithms; no gallery assets.
public static class PixelFxArrow
{
    private static readonly uint[] Palette = new[] { "#7a1f2c", "#b8323c", "#e8e2d6", "#ffffff" }.SelectHex();
    private static readonly uint[] Wood = new[] { "#3a2414", "#6e4422", "#a8723c", "#d8a868" }.SelectHex();
    private static readonly uint[] Steel = new[] { "#2e3648", "#5a6680", "#9aa6ba", "#dfe7f2" }.SelectHex();
    private static readonly string[] Head = ["..LL....", "..sLLL..", "bbsSSSSW", "..dDDD..", "..DD...."];
    private static readonly string[][] Fletch = [
        ["AAa.........", ".aAAa.......", "..aaAAa.....", "nkkkkkkkkkkk", "..cCCc......", ".cCCc.......", "CCc........."],
        [".AAa........", "..aAAa......", "..aaAAAa....", "nkkkkkkkkkkk", "..cCCCc.....", "..cCCc......", ".CCc........"],
        ["AAAa........", "aAAa........", ".aaAAa......", "nkkkkkkkkkkk", "..ccCc......", "cCCc........", "CCc........."] ];
    public static IEffectDefinition Definition => new ProceduralDefinition("pixelfx/projectiles/arrow", new("Arrow", "projectiles", EffectKind.Procedural, "pixelfx", "projectiles/arrow", ["arrow", "bow", "medieval", "loop"], EffectCapabilities.Seek | EffectCapabilities.Pixel | EffectCapabilities.Light, "Ported", "SampledBufferMatch"), .6, true, Draw);
    private static uint[] SelectHex(this string[] colors) => colors.Select(PixelCanvas.Hex).ToArray();
    public static void Draw(PixelCanvas p, double t, EffectOptions o)
    {
        var input = o.Palette ?? Palette;
        uint PL(int i) => input[(int)Math.Floor(i * (input.Length - 1) / 3.0 + .5)];
        uint wind = 0xffe8c8b8; int S = (int)o.Seed, fr = (int)Math.Floor(t * 30 + 1e-6); double ph = t / .6;
        for (int i = 0; i < 9; i++)
        {
            var lr = new SeededRandom(SeededRandom.Hash(S, i, 911)); double life = lr.Range(.14, .26);
            for (double age = FxMath.Wrap(t - i * .6 / 9 + 1e-7, .6); age < life; age += .6)
            {
                var r = new SeededRandom(SeededRandom.Hash(S, i)); double k = age / life, top = r.Next() < .5 ? -1 : 1, from = r.Next() < .6 ? -3 : -30;
                double x0 = from - age * r.Range(160, 240), len = r.Range(8, 16) * (.5 + k), y = .5 + top * (r.Range(3, 5) + k * r.Range(1, 2.5));
                if (x0 - len < -90) continue;
                uint c = k < .4 ? wind : PixelCanvas.Mix(wind, 0xff40252a, (k - .4) * 1.2);
                PixelFxLaser.SourceLine(p, x0, y, x0 - len, y, u => u < .25 && k < .4 ? PixelCanvas.Mix(wind, 0xffffffff, .5) : c, u => u < .65 ? 1 : (1 - u) / .35);
            }
        }
        for (int i = 0; i < 6; i++)
        {
            var lr = new SeededRandom(SeededRandom.Hash(S + 3, i, 911)); double life = lr.Range(.15, .25);
            for (double age = FxMath.Wrap(t - i * .6 / 6 + 1e-7, .6); age < life; age += .6)
            {
                var r = new SeededRandom(SeededRandom.Hash(S + 3, i)); double k = age / life, cx = -38 - age * r.Range(100, 150), cy = .5 + (r.Next() < .5 ? -1 : 1) * r.Range(2, 4), a = age * 30 + r.Range(0, FxMath.Tau), rr = 1.2 + k * 1.5;
                if (cx < -86) continue;
                for (int j = 0; j < 4; j++) p.Pixel(cx + Math.Cos(a + j * .5) * rr, cy + Math.Sin(a + j * .5) * rr, wind, (1 - k) * (1 - j * .2));
            }
        }
        PixelFxLaser.SourceLine(p, -25, 0, -7, 0, _ => Wood[2]); for (int x = -22; x < -8; x += 6) p.Pixel(x, 0, Wood[3]);
        var pose = Fletch[(int)Math.Floor(SeededRandom.Hash(fr, S) / 4294967296.0 * 3)];
        for (int y = 0; y < pose.Length; y++) for (int x = 0; x < pose[y].Length; x++)
        {
            uint c = pose[y][x] switch { 'a' => PL(2), 'A' => PL(3), 'c' => PL(0), 'C' => PL(1), 'k' => Wood[1], 'n' => Wood[0], _ => 0 };
            p.Pixel(-36 + x, -3 + y, c);
        }
        for (int y = 0; y < Head.Length; y++) for (int x = 0; x < Head[y].Length; x++)
        {
            uint c = Head[y][x] switch { 'L' => Steel[3], 's' or 'S' => Steel[2], 'd' => Steel[0], 'D' => Steel[1], 'b' => Wood[0], 'W' => 0xffffffff, _ => 0 };
            p.Pixel(-7 + x, -2 + y, c);
        }
        double g = ph * 2 % 1;
        if (g < .25) PixelFxLaser.Sparkle(p, -5 + g * 16, -1, 1 + Math.Floor(2 * Math.Sin(g / .25 * Math.PI) + .5), 0xffffffff, Steel[3], .25);
    }
}


