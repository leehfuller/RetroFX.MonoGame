using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RetroFX.Shaders;
namespace RetroFX;

public sealed class GpuPostProcessing : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly SpriteBatch batch;
    private readonly Effect effect;
    private readonly List<(string Id, PostProcessSettings Settings)> passes = [];
    private RenderTarget2D? ping, pong;
    public int PassCount => passes.Count;
    public GpuPostProcessing(GraphicsDevice device)
    {
        this.device = device; batch = new(device);
        using var stream = typeof(GpuPostProcessing).Assembly.GetManifestResourceStream("RetroFX.PostProcess.mgfxo") ?? throw new InvalidOperationException("Compile shaders with scripts/build-shaders.ps1 first.");
        using var bytes = new MemoryStream(); stream.CopyTo(bytes); effect = new(device, bytes.ToArray());
    }
    public void Enable(string id, PostProcessSettings settings)
    {
        string expected = "shaders/" + Presets.BuiltInCatalog.Slug(settings.Mode.ToString());
        if (id != expected) throw new ArgumentException($"Settings mode requires ID '{expected}'.");
        Disable(id); passes.Add((id, settings));
    }
    public void Disable(string id) => passes.RemoveAll(p => p.Id == id);
    public void Clear() => passes.Clear();
    public void Move(int from, int to) { var pass = passes[from]; passes.RemoveAt(from); passes.Insert(to, pass); }
    /// <summary>Returns an owned cached target, valid until next Apply/Dispose. Source must be distinct from internal targets.</summary>
    public Texture2D Apply(Texture2D source, double time)
    {
        if (passes.Count == 0) return source;
        if (ReferenceEquals(source, ping) || ReferenceEquals(source, pong)) throw new ArgumentException("Source cannot be an internal post-processing target.");
        if (ping == null || ping.Width != source.Width || ping.Height != source.Height)
        { ping?.Dispose(); pong?.Dispose(); ping = new(device, source.Width, source.Height); pong = new(device, source.Width, source.Height); }
        var previous = device.GetRenderTargets(); var viewport = device.Viewport;
        using var state = new GraphicsState(device);
        Texture2D input = source;
        try
        {
            for (int i = 0; i < passes.Count; i++)
            {
                var target = i % 2 == 0 ? ping : pong; var s = passes[i].Settings;
                device.SetRenderTarget(target); device.Clear(Color.Transparent);
                effect.Parameters["Resolution"].SetValue(new Vector2(source.Width, source.Height));
                effect.Parameters["Time"].SetValue((float)time); effect.Parameters["Mode"].SetValue((float)s.Mode);
                effect.Parameters["Strength"].SetValue(s.Strength); effect.Parameters["PixelSize"].SetValue(s.PixelSize);
                effect.Parameters["Levels"].SetValue(s.Levels); effect.Parameters["Curvature"].SetValue(s.Curvature);
                batch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, effect);
                batch.Draw(input, new Rectangle(0, 0, source.Width, source.Height), Color.White); batch.End(); input = target!;
            }
            return input;
        }
        finally { device.SetRenderTargets(previous); device.Viewport = viewport; }
    }
    public void Dispose() { ping?.Dispose(); pong?.Dispose(); effect.Dispose(); batch.Dispose(); }
}
