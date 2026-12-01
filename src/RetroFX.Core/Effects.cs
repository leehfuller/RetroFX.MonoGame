using System.Numerics;

namespace RetroFX;

public enum EffectKind { Procedural, Simulated, SpriteSheet, Raster, Shader, Composite, Lighting }
public enum EffectLayer { World, Foreground, Screen }
[Flags] public enum EffectCapabilities { None = 0, Seek = 1, Pixel = 2, Smooth = 4, Light = 8 }
public sealed record EffectMetadata(string Name, string Category, EffectKind Kind,
    string Source = "RetroFX", string? SourceId = null, string[]? Tags = null,
    EffectCapabilities Capabilities = EffectCapabilities.Seek | EffectCapabilities.Pixel | EffectCapabilities.Smooth,
    string Status = "Implemented", string Validation = "NotCompared");

public sealed record EffectOptions
{
    public Vector2 Position { get; init; }
    public float Scale { get; init; } = 1;
    public float Intensity { get; init; } = 1;
    public uint Seed { get; init; } = 1;
    public bool? Loop { get; init; }
    public bool Smooth { get; init; }
    public EffectLayer Layer { get; init; }
    public Func<Vector2>? FollowTarget { get; init; }
    public uint[]? Palette { get; init; }
    public IReadOnlyDictionary<string, float> Parameters { get; init; } = new Dictionary<string, float>();
    public float Parameter(string name, float fallback) => Parameters.TryGetValue(name, out var v) ? v : fallback;
    public void Validate()
    {
        if (!float.IsFinite(Scale) || Scale <= 0 || Scale > 100 || !float.IsFinite(Intensity) || Intensity < 0 || Intensity > 10
            || !float.IsFinite(Position.X) || !float.IsFinite(Position.Y)) throw new ArgumentOutOfRangeException(nameof(Scale));
        if (Parameters.Any(p => !float.IsFinite(p.Value))) throw new ArgumentException("Parameters must be finite.");
        if (Palette is { Length: 0 }) throw new ArgumentException("Palette cannot be empty.");
    }
}

public interface IEffectDefinition
{
    string Id { get; }
    EffectMetadata Metadata { get; }
    double Duration { get; }
    bool Loop { get; }
    IEffectInstance Create(EffectOptions options);
}
public interface IEffectInstance : IDisposable
{
    IEffectDefinition Definition { get; }
    EffectOptions Options { get; }
    double Time { get; }
    bool IsAlive { get; }
    bool IsPaused { get; set; }
    int ParticleCount { get; }
    void Update(double deltaTime);
    void Seek(double time);
    void Render(PixelCanvas canvas);
    void Stop();
}
public sealed class EffectRegistry
{
    private readonly Dictionary<string, IEffectDefinition> definitions = new(StringComparer.Ordinal);
    public IEnumerable<IEffectDefinition> Definitions => definitions.Values;
    public void Register(IEffectDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (string.IsNullOrWhiteSpace(definition.Id) || !definitions.TryAdd(definition.Id, definition))
            throw new ArgumentException($"Invalid or duplicate effect ID: {definition.Id}");
    }
    public IEffectDefinition Get(string id) => definitions.TryGetValue(id, out var d) ? d : throw new KeyNotFoundException($"Effect '{id}' is unavailable. Inspect source inventory for porting status.");
    public bool Contains(string id) => definitions.ContainsKey(id);
}

public abstract class EffectInstance(IEffectDefinition definition, EffectOptions options) : IEffectInstance
{
    public IEffectDefinition Definition { get; } = definition;
    public EffectOptions Options { get; } = options;
    public double Time { get; protected set; }
    public bool IsAlive { get; protected set; } = true;
    public bool IsPaused { get; set; }
    public virtual int ParticleCount => 0;
    protected bool Looping => Options.Loop ?? Definition.Loop;
    protected double LocalTime => Looping ? Time % Definition.Duration : Math.Min(Time, Definition.Duration);
    protected Vector2 Position => Options.FollowTarget?.Invoke() ?? Options.Position;
    public virtual void Update(double deltaTime)
    {
        if (!double.IsFinite(deltaTime) || deltaTime < 0) throw new ArgumentOutOfRangeException(nameof(deltaTime));
        if (!IsAlive || IsPaused) return;
        Time += deltaTime;
        if (!Looping && Time >= Definition.Duration) IsAlive = false;
    }
    public virtual void Seek(double time)
    {
        if (!double.IsFinite(time) || time < 0) throw new ArgumentOutOfRangeException(nameof(time));
        Time = time; IsAlive = Looping || time < Definition.Duration;
    }
    public abstract void Render(PixelCanvas canvas);
    public virtual void Stop() => IsAlive = false;
    public virtual void Dispose() => Stop();
}

/// <summary>Retains backlog rather than silently dropping elapsed time. Processing is bounded per call.</summary>
public sealed class FixedClock(double frequency = 120, int maxStepsPerCall = 240)
{
    private double accumulator;
    public double Step { get; } = frequency > 0 && double.IsFinite(frequency) ? 1 / frequency : throw new ArgumentOutOfRangeException(nameof(frequency));
    public long Ticks { get; private set; }
    public double Backlog => accumulator;
    public void Advance(double dt, Action<double> step)
    {
        if (dt < 0 || !double.IsFinite(dt)) throw new ArgumentOutOfRangeException(nameof(dt));
        accumulator += dt;
        int n = 0;
        while (accumulator + 1e-10 >= Step && n++ < maxStepsPerCall)
        { step(Step); accumulator -= Step; Ticks++; }
        if (accumulator < 0) accumulator = 0;
    }
    public void Reset() { accumulator = 0; Ticks = 0; }
}
