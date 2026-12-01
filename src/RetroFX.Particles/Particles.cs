using System.Numerics;

namespace RetroFX.Particles;

public enum EmissionShape { Point, Rectangle, Line, Circle, Ring, Arc, Cone, RadialBurst, DirectionalStream, Spiral, Trail, Path }
public sealed record EmitterSettings
{
    public int Capacity { get; init; } = 2048;
    public float Rate { get; init; } = 70;
    public int Burst { get; init; }
    public float Lifetime { get; init; } = 1.4f;
    public float Speed { get; init; } = 35;
    public float Spread { get; init; } = 1;
    public float Direction { get; init; } = -MathF.PI / 2;
    public float Radius { get; init; } = 8;
    public Vector2 Extents { get; init; } = new(12, 8);
    public Vector2 Gravity { get; init; }
    public float Drag { get; init; } = .5f;
    public float Turbulence { get; init; } = 8;
    public float Vortex { get; init; }
    public float Attraction { get; init; }
    public Vector2 Attractor { get; init; }
    public float Size { get; init; } = 3;
    public float Glow { get; init; } = .25f;
    public bool Soft { get; init; }
    public EmissionShape Shape { get; init; }
    public Vector2[] Path { get; init; } = [];
    public Curve SizeOverLife { get; init; } = new([new(0, .4f), new(.2f, 1), new(1, 0)]);
    public Curve OpacityOverLife { get; init; } = new([new(0, 1), new(.7f, .7f), new(1, 0)]);
    public float? Floor { get; init; }
    public float Restitution { get; init; } = .5f;
    public void Validate()
    {
        float[] scalars = [Rate, Lifetime, Speed, Spread, Direction, Radius, Extents.X, Extents.Y, Gravity.X, Gravity.Y, Drag, Turbulence, Vortex, Attraction, Attractor.X, Attractor.Y, Size, Glow, Restitution];
        if (scalars.Any(v => !float.IsFinite(v)) || Capacity < 1 || Capacity > 1_000_000 || Burst < 0 || Burst > Capacity || Rate < 0 || Rate > 100000
            || Lifetime <= 0 || Size < 0 || Radius < 0 || Drag < 0 || Floor is float floor && !float.IsFinite(floor)) throw new ArgumentException("Invalid emitter settings.");
        if (Path.Any(p => !float.IsFinite(p.X) || !float.IsFinite(p.Y))) throw new ArgumentException("Path points must be finite.");
        if (Shape == EmissionShape.Path && Path.Length < 2) throw new ArgumentException("Path emitters require at least two points.");
    }
}
public struct Particle
{
    public Vector2 Position, Previous, Velocity, Acceleration;
    public float Age, Lifetime, Size, Rotation, RotationVelocity, Custom;
    public uint Color;
}
public delegate void ParticleCollision(ref Particle particle, float deltaTime);
public sealed class ParticleDefinition : IEffectDefinition
{
    public string Id { get; }
    public EffectMetadata Metadata { get; }
    public double Duration { get; }
    public bool Loop { get; }
    public EmitterSettings Settings { get; }
    public uint[] Palette { get; }
    public ParticleDefinition(string id, string name, EmitterSettings settings, uint[] palette, bool loop = true, double duration = 3)
    {
        settings.Validate(); if (palette.Length == 0) throw new ArgumentException("Empty palette.");
        Id = id; Settings = settings; Palette = palette; Loop = loop; Duration = duration > 0 ? duration : throw new ArgumentOutOfRangeException(nameof(duration));
        Metadata = new(name, "particles", EffectKind.Simulated, Tags: [settings.Shape.ToString(), "emitter"], Capabilities: EffectCapabilities.Seek | EffectCapabilities.Pixel | EffectCapabilities.Smooth | EffectCapabilities.Light);
    }
    public IEffectInstance Create(EffectOptions options) { options.Validate(); return new ParticleInstance(this, options); }
}
public sealed class ParticleInstance : EffectInstance
{
    private readonly ParticleDefinition definition;
    private readonly Particle[] particles;
    private readonly FixedClock clock = new();
    private SeededRandom random;
    private int count, emitted;
    private double emission, simulationTime;
    private readonly EmitterSettings settings;
    private readonly Action<double> simulate;
    public ParticleCollision? Collision { get; set; }
    public override int ParticleCount => count;
    public ReadOnlySpan<Particle> Particles => particles.AsSpan(0, count);
    public ParticleInstance(ParticleDefinition d, EffectOptions options) : base(d, options)
    {
        definition = d;
        settings = d.Settings with {
            Speed = d.Settings.Speed * options.Parameter("velocity", 1),
            Size = d.Settings.Size * options.Parameter("size", 1),
            Drag = options.Parameter("drag", d.Settings.Drag),
            Turbulence = options.Parameter("turbulence", d.Settings.Turbulence),
            Gravity = new(d.Settings.Gravity.X, options.Parameter("gravity", d.Settings.Gravity.Y)),
            Shape = options.Parameters.ContainsKey("shape") ? (EmissionShape)Math.Clamp((int)options.Parameter("shape", 0), 0, Enum.GetValues<EmissionShape>().Length - 1) : d.Settings.Shape
        };
        settings.Validate();
        float rate = options.Parameter("rate", 1);
        if (rate < 0 || settings.Rate * rate > 100000) throw new ArgumentException("Emission rate must be 0..100000 particles/second.");
        particles = new Particle[settings.Capacity]; simulate = Step; Reset();
    }
    private void Reset()
    { count = emitted = 0; emission = simulationTime = 0; random = new(Options.Seed); clock.Reset(); for (int i = 0; i < settings.Burst; i++) Spawn(); }
    private void Spawn()
    {
        // Drop newest deterministically when at capacity, while consuming the same random stream.
        double a = random.Range(0, FxMath.Tau), r = settings.Radius * Math.Sqrt(random.Next());
        Vector2 pos = settings.Shape switch
        {
            EmissionShape.Rectangle => new((float)random.Range(-settings.Extents.X, settings.Extents.X), (float)random.Range(-settings.Extents.Y, settings.Extents.Y)),
            EmissionShape.Line or EmissionShape.Trail => new((float)random.Range(-settings.Extents.X, settings.Extents.X), 0),
            EmissionShape.Circle => new((float)(Math.Cos(a) * r), (float)(Math.Sin(a) * r)),
            EmissionShape.Ring or EmissionShape.RadialBurst => new((float)Math.Cos(a) * settings.Radius, (float)Math.Sin(a) * settings.Radius),
            EmissionShape.Arc => new(MathF.Cos((float)(a * settings.Spread) + settings.Direction) * settings.Radius, MathF.Sin((float)(a * settings.Spread) + settings.Direction) * settings.Radius),
            EmissionShape.Spiral => new(MathF.Cos(emitted * .35f) * settings.Radius, MathF.Sin(emitted * .35f) * settings.Radius),
            EmissionShape.Path => PathPosition((float)random.Next()),
            _ => Vector2.Zero
        };
        if (Options.FollowTarget != null) pos += (Position - Options.Position) / Options.Scale;
        double angle = settings.Shape == EmissionShape.RadialBurst ? a : settings.Direction + random.Range(-settings.Spread, settings.Spread);
        float speed = settings.Speed * (float)random.Range(.55, 1.4);
        var p = new Particle { Position = pos, Previous = pos, Velocity = new((float)Math.Cos(angle) * speed, (float)Math.Sin(angle) * speed), Lifetime = settings.Lifetime * (float)random.Range(.65, 1.35), Size = settings.Size * (float)random.Range(.6, 1.4), Rotation = (float)a, RotationVelocity = (float)random.Range(-3, 3), Custom = (float)random.Next() };
        emitted++; if (count < particles.Length) particles[count++] = p;
    }
    private Vector2 PathPosition(float t)
    { float x = t * (settings.Path.Length - 1); int i = Math.Min(settings.Path.Length - 2, (int)x); return Vector2.Lerp(settings.Path[i], settings.Path[i + 1], x - i); }
    private void Step(double step)
    {
        float dt = (float)step; simulationTime += step;
        double emitDuration = Looping ? double.PositiveInfinity : Math.Max(0, Definition.Duration - settings.Lifetime * 1.35);
        if (simulationTime <= emitDuration)
        {
            emission += settings.Rate * Options.Parameter("rate", 1) * step;
            while (emission + 1e-9 >= 1) { Spawn(); emission -= 1; }
        }
        for (int i = 0; i < count; i++)
        {
            ref var p = ref particles[i]; p.Age += dt;
            if (p.Age >= p.Lifetime) { particles[i--] = particles[--count]; continue; }
            p.Previous = p.Position;
            var delta = settings.Attractor - p.Position;
            var force = settings.Gravity + p.Acceleration + new Vector2((float)SeededRandom.Noise(p.Custom * 13, simulationTime * 2, (int)Options.Seed), (float)SeededRandom.Noise(p.Custom * 17, simulationTime * 2, (int)Options.Seed + 3)) * settings.Turbulence;
            if (delta.LengthSquared() > .001) force += Vector2.Normalize(delta) * settings.Attraction;
            force += new Vector2(-p.Position.Y, p.Position.X) * settings.Vortex;
            p.Velocity = (p.Velocity + force * dt) * MathF.Exp(-settings.Drag * dt);
            p.Position += p.Velocity * dt; p.Rotation += p.RotationVelocity * dt;
            if (settings.Floor is float floor && p.Position.Y > floor) { p.Position.Y = floor; p.Velocity.Y = -Math.Abs(p.Velocity.Y) * settings.Restitution; }
            Collision?.Invoke(ref p, dt);
        }
    }
    public override void Update(double deltaTime)
    {
        if (!double.IsFinite(deltaTime) || deltaTime < 0) throw new ArgumentOutOfRangeException(nameof(deltaTime));
        if (!IsAlive || IsPaused) return;
        double advance = Looping ? deltaTime : Math.Min(deltaTime, Math.Max(0, Definition.Duration - Time));
        clock.Advance(advance, simulate); base.Update(deltaTime);
    }
    public override void Seek(double time)
    {
        if (time < 0 || !double.IsFinite(time) || time > 3600) throw new ArgumentOutOfRangeException(nameof(time), "Replay seeking supports 0..3600 seconds.");
        Reset(); double remain = Looping ? time : Math.Min(time, Definition.Duration);
        while (remain > 0) { double d = Math.Min(1, remain); clock.Advance(d, simulate); remain -= d; }
        base.Seek(time);
    }
    public override void Render(PixelCanvas canvas)
    {
        if (!IsAlive) return;
        var position = Options.Position; canvas.Place(position.X, position.Y, Options.Scale, Options.Smooth, Options.Intensity);
        var pal = Options.Palette ?? definition.Palette;
        for (int i = 0; i < count; i++)
        {
            ref var p = ref particles[i]; float t = p.Age / p.Lifetime;
            uint color = pal[Math.Clamp((int)((1 - t) * pal.Length), 0, pal.Length - 1)];
            float size = p.Size * settings.SizeOverLife.Evaluate(t), opacity = settings.OpacityOverLife.Evaluate(t) * Options.Intensity;
            canvas.Disc(p.Position.X, p.Position.Y, size, color, opacity, settings.Soft);
            if (Options.Parameter("trails", 0) > 0) canvas.Line(p.Previous.X, p.Previous.Y, p.Position.X, p.Position.Y, color, opacity);
            if (settings.Glow > 0) canvas.Glow(p.Position.X, p.Position.Y, size * 4 + 2, color, settings.Glow * opacity);
        }
    }
}
