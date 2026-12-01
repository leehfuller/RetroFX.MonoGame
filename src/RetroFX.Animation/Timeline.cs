namespace RetroFX.Animation;

public sealed record EffectTrack(string EffectId, double Start, double Duration, EffectOptions? Options = null, string? Condition = null);
public sealed record EventMarker(double Time, string Name, float Value = 1);
public sealed class CompositeDefinition : IEffectDefinition
{
    public string Id { get; }
    public EffectMetadata Metadata { get; }
    public double Duration { get; }
    public bool Loop { get; }
    public IReadOnlyList<EffectTrack> Tracks { get; }
    public IReadOnlyList<EventMarker> Markers { get; }
    private readonly EffectRegistry registry;
    public CompositeDefinition(string id, string name, double duration, bool loop, EffectRegistry registry, IEnumerable<EffectTrack> tracks, IEnumerable<EventMarker>? markers = null)
    {
        if (duration <= 0 || !double.IsFinite(duration)) throw new ArgumentOutOfRangeException(nameof(duration));
        Id = id; Duration = duration; Loop = loop; this.registry = registry; Tracks = tracks.ToArray(); Markers = (markers ?? []).OrderBy(m => m.Time).ToArray();
        if (Tracks.Any(t => t.Start < 0 || t.Duration <= 0 || !double.IsFinite(t.Start) || !double.IsFinite(t.Duration) || t.Start + t.Duration > duration + 1e-8)) throw new ArgumentException("Invalid track interval.");
        if (Markers.Any(m => !double.IsFinite(m.Time) || m.Time < 0 || m.Time > duration)) throw new ArgumentException("Invalid marker time.");
        Metadata = new(name, "composite", EffectKind.Composite, Tags: ["timeline", "combat", "events"]);
    }
    public void ValidateGraph(HashSet<string>? path = null)
    {
        path ??= new(StringComparer.Ordinal);
        if (!path.Add(Id)) throw new InvalidOperationException("Recursive composite definition: " + Id);
        if (path.Count > 16) throw new InvalidOperationException("Composite nesting exceeds 16.");
        foreach (var track in Tracks) if (registry.Get(track.EffectId) is CompositeDefinition c) c.ValidateGraph(path);
        path.Remove(Id);
    }
    public IEffectInstance Create(EffectOptions options) { options.Validate(); ValidateGraph(); return new CompositeInstance(this, options, registry); }
}
public sealed class CompositeInstance : EffectInstance
{
    private readonly CompositeDefinition definition;
    private readonly IEffectInstance[] children;
    public Func<string, bool>? Condition { get; set; }
    public event Action<EventMarker>? Marker;
    public event Action? Completed;
    public double PlaybackSpeed { get; set; } = 1;
    public override int ParticleCount => children.Sum(c => c.ParticleCount);
    public CompositeInstance(CompositeDefinition d, EffectOptions o, EffectRegistry registry) : base(d, o)
    {
        definition = d;
        children = d.Tracks.Select((t, i) => registry.Get(t.EffectId).Create((t.Options ?? o) with { Position = o.Position + (t.Options?.Position ?? default), Seed = o.Seed + (uint)i, Scale = o.Scale * (t.Options?.Scale ?? 1), FollowTarget = o.FollowTarget })).ToArray();
    }
    public override void Update(double deltaTime)
    {
        if (deltaTime < 0 || !double.IsFinite(deltaTime) || PlaybackSpeed < 0 || !double.IsFinite(PlaybackSpeed)) throw new ArgumentOutOfRangeException(nameof(deltaTime));
        if (!IsAlive || IsPaused) return;
        double before = Time; base.Update(deltaTime * PlaybackSpeed);
        double end = Looping ? Time : Math.Min(Time, Definition.Duration);
        for (long cycle = (long)(before / Definition.Duration); cycle <= (long)(end / Definition.Duration); cycle++)
        {
            if (!Looping && cycle > 0) break;
            foreach (var marker in definition.Markers)
            {
                double at = cycle * Definition.Duration + marker.Time;
                if ((at > before || before == 0 && at == 0) && at <= end) Marker?.Invoke(marker);
            }
        }
        Evaluate(LocalTime);
        if (!IsAlive) Completed?.Invoke();
    }
    private void Evaluate(double local, bool seek = false)
    {
        for (int i = 0; i < children.Length; i++)
        {
            var t = definition.Tracks[i];
            if (local >= t.Start && local < t.Start + t.Duration)
            {
                double at = local - t.Start;
                if (seek || at < children[i].Time || !children[i].IsAlive) children[i].Seek(at);
                else children[i].Update(at - children[i].Time);
            }
        }
    }
    public override void Seek(double time) { base.Seek(time); Evaluate(LocalTime, true); }
    public override void Render(PixelCanvas canvas)
    {
        if (!IsAlive) return;
        double local = LocalTime;
        for (int i = 0; i < children.Length; i++)
        {
            var track = definition.Tracks[i];
            if (local >= track.Start && local < track.Start + track.Duration && (track.Condition == null || Condition?.Invoke(track.Condition) == true)) children[i].Render(canvas);
        }
    }
    public override void Dispose() { foreach (var child in children) child.Dispose(); base.Dispose(); }
}
