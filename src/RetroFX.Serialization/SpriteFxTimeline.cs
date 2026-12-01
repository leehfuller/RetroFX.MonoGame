// Timeline semantics adapted from SpriteFX fx/timeline.py, MIT. Copyright (c) 2026 Long Nguyen.
using System.Text.Json;
namespace RetroFX.Serialization;

public sealed record SpriteFxPhase(string Name, int StartTick, int Ticks, int Hold, bool Fast, string[] Events);
public sealed record SpriteFxFrame(int Index, int Tick, int Ticks, string Phase, double Progress);
public sealed record SpriteFxTimeline(int Fps, bool Loop, SpriteFxPhase[] Phases, SpriteFxFrame[] Frames, string[] UnsupportedLayerKinds)
{
    public int TotalTicks => Frames.Sum(f => f.Ticks);
    public double Duration => (double)TotalTicks / Fps;
    public double? LayerProgress(IEnumerable<string> during, double simulationTick)
    {
        var names = during.ToHashSet(); var phases = Phases.Where(p => names.Count == 0 || names.Contains(p.Name)).ToArray();
        if (phases.Length == 0 || !phases.Any(p => simulationTick >= p.StartTick && simulationTick < p.StartTick + p.Ticks)) return null;
        int start = phases.Min(p => p.StartTick), end = phases.Max(p => p.StartTick + p.Ticks);
        return (simulationTick - start) / (end - start);
    }
}
/// <summary>Ports SpriteFX phase/tick/classic cadence and hold semantics. Layer rendering is not silently approximated.</summary>
public static class SpriteFxTimelineImporter
{
    public static SpriteFxTimeline Import(string json)
    {
        using var doc = JsonDocument.Parse(json); var root = doc.RootElement;
        int fps = root.TryGetProperty("fps", out var f) ? f.GetInt32() : 30;
        if (fps < 1 || fps > 240) throw new InvalidDataException("SpriteFX fps must be 1..240.");
        string style = root.TryGetProperty("style", out var st) ? st.GetString() ?? "smooth" : "smooth";
        if (style is not ("smooth" or "classic")) throw new InvalidDataException("Unsupported SpriteFX style.");
        var phases = new List<SpriteFxPhase>(); var frames = new List<SpriteFxFrame>(); int tick = 0;
        foreach (var p in root.GetProperty("phases").EnumerateArray())
        {
            string name = p.GetProperty("name").GetString() ?? throw new InvalidDataException("Missing phase name.");
            int ticks = p.GetProperty("ticks").GetInt32(), hold = p.TryGetProperty("hold", out var h) ? h.GetInt32() : 0;
            bool fast = p.TryGetProperty("fast", out var ft) && ft.GetBoolean();
            int each = p.TryGetProperty("each", out var e) ? e.GetInt32() : style == "smooth" || fast ? 1 : 2;
            if (ticks < 1 || ticks > 100000 || hold < 0 || each < 1 || phases.Any(p => p.Name == name)) throw new InvalidDataException("Invalid or duplicate SpriteFX phase.");
            string[] events = p.TryGetProperty("events", out var ev) ? ev.EnumerateArray().Select(v => v.GetString()!).ToArray() : [];
            phases.Add(new(name, tick, ticks, hold, fast, events));
            for (int t = 0; t < ticks; t += each) frames.Add(new(frames.Count, tick + t, Math.Min(each, ticks - t), name, ticks > 1 ? (double)t / (ticks - 1) : 0));
            if (hold > 0) frames[^1] = frames[^1] with { Ticks = frames[^1].Ticks + hold };
            tick = checked(tick + ticks);
        }
        if (phases.Count == 0) throw new InvalidDataException("At least one phase is required.");
        string[] unsupported = root.TryGetProperty("layers", out var layers) ? layers.EnumerateArray().Select(l => l.GetProperty("kind").GetString()!).Distinct().ToArray() : [];
        bool loop = root.TryGetProperty("loop", out var lp) && lp.ValueKind == JsonValueKind.True;
        return new(fps, loop, phases.ToArray(), frames.ToArray(), unsupported);
    }
}
