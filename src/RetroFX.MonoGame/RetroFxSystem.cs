using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RetroFX.Presets;
namespace RetroFX;

/// <summary>Owns its texture and CPU buffers. Draw methods require an idle SpriteBatch and restore device state.</summary>
public sealed class RetroFxSystem : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly List<IEffectInstance> active = [];
    private readonly PixelCanvas canvas;
    private readonly uint[] output;
    private readonly Texture2D texture;
    public EffectRegistry Registry { get; } = new();
    public int ActiveCount => active.Count;
    public int ParticleCount => active.Sum(e => e.ParticleCount);
    public int MaxActiveEffects { get; set; } = 256;
    public GpuPostProcessing PostProcessing { get; }
    public RetroFxSystem(GraphicsDevice graphicsDevice, ContentManager content, int width = 320, int height = 180)
    {
        ArgumentNullException.ThrowIfNull(content); device = graphicsDevice;
        canvas = new(width, height); output = new uint[width * height]; texture = new(device, width, height);
        PostProcessing = new(device);
    }
    public void LoadBuiltInCatalog() => BuiltInCatalog.Register(Registry);
    public IEffectInstance Play(string id, EffectOptions? options = null)
    {
        if (active.Count >= MaxActiveEffects) throw new InvalidOperationException("Effect budget exceeded.");
        var instance = Registry.Get(id).Create(options ?? new()); active.Add(instance); return instance;
    }
    public void Update(GameTime gameTime)
    {
        for (int i = active.Count - 1; i >= 0; i--) { var e = active[i]; e.Update(gameTime.ElapsedGameTime.TotalSeconds); if (!e.IsAlive) { e.Dispose(); active.RemoveAt(i); } }
    }
    public void Clear() { foreach (var e in active) e.Dispose(); active.Clear(); }
    public void DrawWorld(SpriteBatch batch, Matrix? camera = null) => DrawLayer(batch, EffectLayer.World, camera);
    public void DrawForeground(SpriteBatch batch, Matrix? camera = null) => DrawLayer(batch, EffectLayer.Foreground, camera);
    public void DrawScreenSpace(SpriteBatch batch) => DrawLayer(batch, EffectLayer.Screen, null);
    private void DrawLayer(SpriteBatch batch, EffectLayer layer, Matrix? camera)
    {
        canvas.Clear(); foreach (var e in active) if (e.Options.Layer == layer) e.Render(canvas);
        canvas.Composite(output); texture.SetData(output);
        using var state = new GraphicsState(device);
        batch.Begin(blendState: BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp, transformMatrix: camera);
        batch.Draw(texture, Vector2.Zero, Color.White); batch.End();
    }
    public void Dispose() { Clear(); PostProcessing.Dispose(); texture.Dispose(); }
}

internal sealed class GraphicsState : IDisposable
{
    private readonly GraphicsDevice d;
    private readonly BlendState blend;
    private readonly DepthStencilState depth;
    private readonly RasterizerState raster;
    private readonly SamplerState sampler;
    private readonly Texture? texture;
    public GraphicsState(GraphicsDevice d) { this.d = d; blend = d.BlendState; depth = d.DepthStencilState; raster = d.RasterizerState; sampler = d.SamplerStates[0]; texture = d.Textures[0]; }
    public void Dispose() { d.BlendState = blend; d.DepthStencilState = depth; d.RasterizerState = raster; d.SamplerStates[0] = sampler; d.Textures[0] = texture; }
}
