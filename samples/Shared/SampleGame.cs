using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RetroFX;
using RetroFX.Presets;
using RetroFX.Shaders;
using Vector2 = System.Numerics.Vector2;

public sealed class SampleGame : Game
{
    private readonly string scenario;
    private readonly bool smoke;
    private readonly GraphicsDeviceManager graphics;
    private readonly EffectRegistry registry = BuiltInCatalog.Create();
    private readonly List<IEffectInstance> effects = [];
    private SpriteBatch batch = null!;
    private Texture2D texture = null!, pixel = null!;
    private BitmapFont font = null!;
    private GpuPostProcessing gpu = null!;
    private readonly PixelCanvas canvas = new(320, 180);
    private readonly uint[] rgba = new uint[320 * 180];
    private Vector2 position = new(80, 90), ball = new(100, 50), velocity = new(60, 42);
    private KeyboardState previous;
    private double time;
    private int frame, index;
    private string[] filters = [];
    public SampleGame(string scenario, string[] args)
    {
        this.scenario = scenario; smoke = args.Contains("--smoke");
        graphics = new(this) { PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 540 };
        Window.Title = "RetroFX " + scenario + " sample"; IsMouseVisible = true;
    }
    protected override void LoadContent()
    {
        batch = new(GraphicsDevice); texture = new(GraphicsDevice, 320, 180); pixel = new(GraphicsDevice, 1, 1); pixel.SetData(new[] { Color.White }); font = new(pixel); gpu = new(GraphicsDevice);
        if (scenario == "Raster") filters = registry.Definitions.Where(d => d.Metadata.Kind == EffectKind.Raster).Select(d => d.Id).ToArray();
        else if (scenario == "PostProcessing") filters = registry.Definitions.Where(d => d.Metadata.Kind == EffectKind.Shader).Select(d => d.Id).ToArray();
        if (filters.Length > 0) SetFilter();
        else if (scenario == "Shooter") Add("particles/rocket-exhaust", position, true, () => position - new Vector2(8,0));
        else if (scenario == "Basic") { Add("particles/fire", new(70, 115), true); Add("procedural/lightning", new(195, 65), true); Add("procedural/water-ripples", new(200, 140), true); }
    }
    private void Add(string id, Vector2 pos, bool loop = false, Func<Vector2>? follow = null) => effects.Add(registry.Get(id).Create(new() { Position = pos, Loop = loop, FollowTarget = follow, Seed = (uint)(time * 1000 + 42) }));
    private void SetFilter()
    {
        foreach (var e in effects) e.Dispose(); effects.Clear(); gpu.Clear();
        if (scenario == "Raster") Add(filters[index], default, true);
        else { var mode = Enum.GetValues<PostProcessMode>().First(m => "shaders/" + BuiltInCatalog.Slug(m.ToString()) == filters[index]); gpu.Enable(filters[index], new() { Mode = mode }); }
    }
    protected override void Update(GameTime gameTime)
    {
        double dt = Math.Min(.1, gameTime.ElapsedGameTime.TotalSeconds); time += dt; var keys = Keyboard.GetState();
        if (keys.IsKeyDown(Keys.Escape)) Exit();
        if (filters.Length > 0 && keys.IsKeyDown(Keys.Right) && previous.IsKeyUp(Keys.Right)) { index = (index + 1) % filters.Length; SetFilter(); }
        if (scenario == "Shooter")
        {
            var direction = new Vector2((keys.IsKeyDown(Keys.Right) ? 1 : 0) - (keys.IsKeyDown(Keys.Left) ? 1 : 0), (keys.IsKeyDown(Keys.Down) ? 1 : 0) - (keys.IsKeyDown(Keys.Up) ? 1 : 0));
            position = Vector2.Clamp(position + direction * (float)dt * 80, new(20, 20), new(300, 160));
            if (keys.IsKeyDown(Keys.Space) && previous.IsKeyUp(Keys.Space)) { Add("combat/charged-plasma", position + new Vector2(100,0)); Add("particles/sparks", position + new Vector2(110,0)); }
        }
        if (scenario == "Physics")
        {
            ball += velocity * (float)dt;
            if (ball.X < 10 || ball.X > 310) { velocity.X *= -1; ball.X = Math.Clamp(ball.X,10,310); Add("particles/sparks",ball); }
            if (ball.Y < 20 || ball.Y > 170) { velocity.Y *= -1; ball.Y = Math.Clamp(ball.Y,20,170); Add("particles/sparks",ball); }
        }
        if (scenario == "Basic" && keys.IsKeyDown(Keys.Space) && previous.IsKeyUp(Keys.Space)) Add("combat/missile-impact",new(150,90));
        for (int i = effects.Count - 1; i >= 0; i--) { effects[i].Update(dt); if (!effects[i].IsAlive) { effects[i].Dispose(); effects.RemoveAt(i); } }
        previous = keys; base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
        canvas.Clear();
        if (filters.Length > 0) TestScene.Render(canvas, time);
        else if (scenario == "Shooter") { canvas.Place(position.X,position.Y); canvas.Line(-8,-5,8,0,0xfff0d6a2); canvas.Line(8,0,-8,5,0xfff0d6a2); }
        else if (scenario == "Physics") { canvas.Place(ball.X,ball.Y); canvas.Disc(0,0,5,0xffefe1a9); }
        foreach (var e in effects) e.Render(canvas); canvas.Composite(rgba); texture.SetData(rgba);
        var result = gpu.Apply(texture,time); GraphicsDevice.Clear(new Color(10,16,27));
        batch.Begin(blendState: BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp); batch.Draw(result,new Rectangle(0,0,960,540),Color.White);
        font.Draw(batch,"RETROFX / " + scenario + " / " + (filters.Length > 0 ? filters[index] : "SPACE: ATTACK  ARROWS: MOVE"),12,12,Color.White,1); batch.End();
        if (smoke && ++frame == 5) Exit(); base.Draw(gameTime);
    }
    protected override void UnloadContent() { foreach(var e in effects)e.Dispose(); gpu.Dispose(); pixel.Dispose(); texture.Dispose(); batch.Dispose(); }
}
