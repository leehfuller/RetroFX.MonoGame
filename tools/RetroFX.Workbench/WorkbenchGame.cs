using System.Diagnostics;
using System.Numerics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using RetroFX.Presets;
using RetroFX.Serialization;
using RetroFX.Shaders;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace RetroFX.Workbench;

public sealed class WorkbenchGame : Game
{
    private readonly GraphicsDeviceManager graphics;
    private readonly EffectRegistry registry = BuiltInCatalog.Create();
    private SpriteBatch batch = null!;
    private Texture2D pixel = null!, previewTexture = null!;
    private BitmapFont font = null!;
    private PixelCanvas canvas = new(320, 180);
    private uint[] rgba = new uint[320 * 180];
    private GpuPostProcessing gpu = null!;
    private readonly List<Entry> all = [], visible = [];
    private readonly List<IEffectInstance> overlays = [];
    private IEffectInstance? instance;
    private Entry? selected;
    private KeyboardState oldKeys;
    private MouseState oldMouse;
    private string search = "", category = "all", source = "all", message = "Ready. Select an effect to test.";
    private bool editingSearch, paused, loop = true, smooth, grid = true, onlyPlayable = true, favoritesOnly, particleEditor;
    private readonly HashSet<string> favorites = [];
    private int selection, scroll, paletteIndex, channel, background, resolutionIndex, frame;
    private uint seed = 1234;
    private float speed = 1, scale = 1, strength = .35f, rate = 1, frequency = .1f, pixelSize = 4, levels = 5;
    private float velocityMultiplier = 1, sizeMultiplier = 1, particleDrag = .5f, turbulence = 8, gravity;
    private double playhead, fps, updateMs, drawMs;
    private long allocated;
    private readonly bool smoke;
    private readonly string? initialEffect;
    private readonly List<(Rectangle Bounds, Action Action)> buttons = [];
    private Rectangle previewBounds = new(352, 134, 640, 360);
    private readonly uint[][] palettes = [[], [0xff281230,0xff623870,0xffd366cf,0xffe9b5f8,0xffffffff], [0xff2b1906,0xff5e4212,0xff67a532,0xff91e3aa,0xffffffff], [0xff261b0b,0xff73491c,0xffc4873b,0xffe9d0a1,0xffffffff]];
    private sealed record Entry(string Id, string Name, string Category, string Source, string Status, string Validation, string[] Tags, IEffectDefinition? Definition);
    public WorkbenchGame(string[] args)
    {
        smoke = args.Contains("--smoke"); int e = Array.IndexOf(args, "--effect"); if (e >= 0 && e + 1 < args.Length) initialEffect = args[e + 1];
        graphics = new(this) { PreferredBackBufferWidth = 1320, PreferredBackBufferHeight = 820, SynchronizeWithVerticalRetrace = true };
        IsMouseVisible = true; Window.Title = "RetroFX Workbench - Native effect test rig";
        Window.TextInput += (_, a) => { if (editingSearch && !char.IsControl(a.Character)) { search += a.Character; Filter(); } };
    }
    protected override void LoadContent()
    {
        batch = new(GraphicsDevice); pixel = new(GraphicsDevice, 1, 1); pixel.SetData(new[] { Color.White }); font = new(pixel);
        previewTexture = new(GraphicsDevice, canvas.Width, canvas.Height); gpu = new(GraphicsDevice);
        foreach (var d in registry.Definitions) all.Add(new(d.Id, d.Metadata.Name, d.Metadata.Category, d.Metadata.Source, d.Metadata.Status, d.Metadata.Validation, d.Metadata.Tags ?? [], d));
        foreach (var s in BuiltInCatalog.Sources) if (s.NativeId == null || !registry.Contains(s.NativeId))
            all.Add(new(s.NativeId ?? s.Repository + "/" + s.SourceId, s.Name, s.Category, s.Repository, s.Status, s.Validation, s.Tags, null));
        all.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
        if (File.Exists("workbench-favorites.json")) try { foreach (var id in System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadAllText("workbench-favorites.json")) ?? []) favorites.Add(id); } catch (System.Text.Json.JsonException) { message = "Favorites file is invalid."; }
        Filter();
        if (initialEffect != null) { int i = visible.FindIndex(e => e.Id == initialEffect); if (i >= 0) Select(i); }
        if (smoke) { Select(visible.FindIndex(e => e.Id == "procedural/explosion")); playhead = .4; instance?.Seek(playhead); paused = true; }
    }
    private void Filter()
    {
        visible.Clear(); visible.AddRange(all.Where(e => (!onlyPlayable || e.Definition != null) && (category == "all" || e.Category == category) && (source == "all" || e.Source == source) && (!favoritesOnly || favorites.Contains(e.Id)) && (e.Id + " " + e.Name + " " + string.Join(' ', e.Tags)).Contains(search, StringComparison.OrdinalIgnoreCase)));
        scroll = 0; Select(0);
    }
    private EffectOptions Options()
    {
        var parameters = new Dictionary<string, float> { ["strength"] = strength, ["frequency"] = frequency, ["rate"] = rate, ["pixelSize"] = pixelSize, ["levels"] = levels, ["trails"] = 1, ["velocity"] = velocityMultiplier, ["size"] = sizeMultiplier };
        if (particleEditor) { parameters["drag"] = particleDrag; parameters["turbulence"] = turbulence; parameters["gravity"] = gravity; }
        return new() { Position = new System.Numerics.Vector2(canvas.Width * .5f, canvas.Height * .52f), Seed = seed, Scale = scale, Intensity = 1, Smooth = smooth, Loop = loop, Palette = paletteIndex == 0 ? null : palettes[paletteIndex], Parameters = parameters };
    }
    private void Select(int i)
    {
        instance?.Dispose(); instance = null; gpu.Clear(); playhead = 0;
        if (visible.Count == 0) { selected = null; return; }
        selection = Math.Clamp(i, 0, visible.Count - 1); selected = visible[selection];
        if (selected.Definition != null)
        {
            instance = selected.Definition.Create(Options());
            if (selected.Definition.Metadata.Kind == EffectKind.Shader) SetGpu();
            message = "Testing " + selected.Id;
        }
        else message = "NOT PORTED: native preview unavailable. Source entry retained.";
    }
    private void SetGpu()
    {
        gpu.Clear();
        if (selected == null) return;
        var mode = Enum.GetValues<PostProcessMode>().First(m => "shaders/" + BuiltInCatalog.Slug(m.ToString()) == selected.Id);
        gpu.Enable(selected.Id, new() { Mode = mode, Strength = strength, PixelSize = pixelSize, Levels = levels });
    }
    private void Recreate()
    { double t = playhead; Select(selection); playhead = t; instance?.Seek(t); }
    private bool Press(Keys key, KeyboardState k) => k.IsKeyDown(key) && oldKeys.IsKeyUp(key);
    protected override void Update(GameTime gameTime)
    {
        var watch = Stopwatch.StartNew(); long before = GC.GetAllocatedBytesForCurrentThread();
        var k = Keyboard.GetState(); var m = Mouse.GetState();
        if (Press(Keys.Escape, k)) { if (editingSearch) editingSearch = false; else Exit(); }
        if (editingSearch)
        {
            if (Press(Keys.Back, k) && search.Length > 0) { search = search[..^1]; Filter(); }
            if (Press(Keys.Enter, k)) editingSearch = false;
        }
        else
        {
            if (Press(Keys.OemQuestion, k)) editingSearch = true;
            if (Press(Keys.Down, k)) { Select(selection + 1); if (selection >= scroll + 20) scroll = selection - 19; }
            if (Press(Keys.Up, k)) { Select(selection - 1); if (selection < scroll) scroll = selection; }
            if (Press(Keys.Space, k)) paused = !paused;
            if (Press(Keys.R, k)) Select(selection);
            if (Press(Keys.N, k)) { paused = true; Advance(1.0 / 120); }
            if (Press(Keys.L, k)) { loop = !loop; Recreate(); }
            if (Press(Keys.F5, k)) RunCatalogTest();
            if (Press(Keys.F6, k)) ExportFrame();
            if (Press(Keys.F7, k)) SavePreset();
            if (Press(Keys.F8, k)) ExportSheet();
        }
        if (m.LeftButton == ButtonState.Pressed && oldMouse.LeftButton == ButtonState.Released)
        {
            var point = new Point(m.X, m.Y); bool clicked = false;
            foreach (var button in buttons.ToArray()) if (button.Bounds.Contains(point)) { button.Action(); clicked = true; break; }
            if (!clicked && new Rectangle(352, 664, 640, 22).Contains(point) && instance != null)
            { paused = true; playhead = Math.Clamp((m.X - 352) / 640.0, 0, .99999) * instance.Definition.Duration; instance.Seek(playhead); }
            if (!clicked && previewBounds.Contains(point) && selected?.Definition != null)
            { var opts = Options() with { Position = new((m.X - previewBounds.X) * canvas.Width / (float)previewBounds.Width, (m.Y - previewBounds.Y) * canvas.Height / (float)previewBounds.Height), Loop = false }; overlays.Add(selected.Definition.Create(opts)); }
        }
        int wheel = m.ScrollWheelValue - oldMouse.ScrollWheelValue;
        if (m.X < 336 && wheel != 0) scroll = Math.Clamp(scroll - Math.Sign(wheel) * 3, 0, Math.Max(0, visible.Count - 20));
        if (!paused && !smoke) Advance(gameTime.ElapsedGameTime.TotalSeconds * speed);
        if (gameTime.ElapsedGameTime.TotalSeconds > .0001) fps = .9 * fps + .1 / gameTime.ElapsedGameTime.TotalSeconds;
        oldKeys = k; oldMouse = m; updateMs = watch.Elapsed.TotalMilliseconds; allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        base.Update(gameTime);
    }
    private void Advance(double dt)
    {
        playhead += dt; instance?.Update(dt);
        for (int i = overlays.Count - 1; i >= 0; i--) { overlays[i].Update(dt); if (!overlays[i].IsAlive) { overlays[i].Dispose(); overlays.RemoveAt(i); } }
    }
    private void ResizePreview()
    {
        resolutionIndex = (resolutionIndex + 1) % 3; int w = new[] { 320, 640, 160 }[resolutionIndex];
        canvas = new(w, w * 9 / 16); rgba = new uint[canvas.Width * canvas.Height]; previewTexture.Dispose(); previewTexture = new(GraphicsDevice, canvas.Width, canvas.Height);
        foreach (var e in overlays) e.Dispose(); overlays.Clear(); Recreate();
    }
    private void RenderPreview()
    {
        canvas.Clear();
        if (selected?.Definition?.Metadata.Kind is EffectKind.Raster or EffectKind.Shader) TestScene.Render(canvas, playhead);
        if (selected?.Definition?.Metadata.Kind != EffectKind.Shader) instance?.Render(canvas);
        foreach (var e in overlays) e.Render(canvas);
        canvas.Composite(rgba, channel); previewTexture.SetData(rgba);
    }
    protected override void Draw(GameTime gameTime)
    {
        var watch = Stopwatch.StartNew(); RenderPreview();
        Texture2D preview = selected?.Definition?.Metadata.Kind == EffectKind.Shader ? gpu.Apply(previewTexture, playhead) : previewTexture;
        GraphicsDevice.Clear(new Color(12, 17, 25)); buttons.Clear();
        batch.Begin(blendState: BlendState.NonPremultiplied, samplerState: smooth ? SamplerState.LinearClamp : SamplerState.PointClamp);
        Rect(0, 0, 1320, 58, new(24, 32, 47)); Text("RETROFX", 20, 20, new(91, 224, 201), 3); Text("EFFECT WORKBENCH / NATIVE TEST RIG", 178, 25, Color.LightGray);
        Rect(12, 74, 320, 654, new(20, 27, 39)); Rect(1012, 74, 296, 654, new(20, 27, 39));
        Text("CATALOG " + visible.Count, 24, 88, Color.White);
        Button(24, 112, 296, "SEARCH: " + search + (editingSearch ? "_" : ""), () => editingSearch = true);
        Button(24, 146, 144, onlyPlayable ? "RUNNABLE" : "ALL SOURCES", () => { onlyPlayable = !onlyPlayable; Filter(); });
        Button(176, 146, 144, favoritesOnly ? "FAVORITES" : "ALL STARS", () => { favoritesOnly = !favoritesOnly; Filter(); });
        Button(24, 180, 296, "CATEGORY: " + category, () => { var values = new[] { "all" }.Concat(all.Select(e => e.Category).Distinct().Order()).ToArray(); category = values[(Array.IndexOf(values, category) + 1) % values.Length]; Filter(); });
        Button(24, 214, 296, "SOURCE: " + source, () => { var values = new[] { "all" }.Concat(all.Select(e => e.Source).Distinct().Order()).ToArray(); source = values[(Array.IndexOf(values, source) + 1) % values.Length]; Filter(); });
        for (int row = 0; row < 20 && row + scroll < visible.Count; row++)
        {
            int index = row + scroll; var e = visible[index]; int y = 255 + row * 22;
            if (index == selection) Rect(18, y - 3, 308, 22, new(41, 68, 78));
            Text((favorites.Contains(e.Id) ? "* " : "") + e.Name, 26, y, e.Definition != null ? new(180, 220, 216) : new(137, 141, 154), 1, 292);
            buttons.Add((new(20, y - 3, 300, 22), () => Select(index)));
        }
        Text("MOUSE WHEEL / UP / DOWN", 26, 710, Color.Gray, 1);
        Text(selected?.Name ?? "No matching effects", 352, 88, Color.White, 2, 640);
        Text(selected?.Id ?? "", 352, 114, new(101, 191, 190), 1, 640);
        for (int yy = previewBounds.Y; yy < previewBounds.Bottom; yy += 16) for (int xx = previewBounds.X; xx < previewBounds.Right; xx += 16)
        { var c = background == 0 ? ((xx / 16 + yy / 16) % 2 == 0 ? new Color(31, 36, 44) : new Color(40, 46, 54)) : background == 1 ? Color.Black : new Color(198, 202, 208); Rect(xx, yy, 16, 16, c); }
        if (selected?.Definition != null) batch.Draw(preview, previewBounds, Color.White);
        else { Text("SOURCE EFFECT NOT PORTED", 386, 280, new(255, 179, 103)); Text("No substitute is displayed.", 386, 310, Color.Gray); }
        if (grid)
        {
            for (int x = previewBounds.X; x < previewBounds.Right; x += 32) Rect(x, previewBounds.Y, 1, previewBounds.Height, new(80, 115, 125, 65));
            for (int y = previewBounds.Y; y < previewBounds.Bottom; y += 32) Rect(previewBounds.X, y, previewBounds.Width, 1, new(80, 115, 125, 65));
            Rect(668, 306, 9, 1, Color.Orange); Rect(672, 302, 1, 9, Color.Orange);
        }
        Button(352, 512, 150, grid ? "GRID: ON" : "GRID: OFF", () => grid = !grid);
        Button(510, 512, 150, "BACKGROUND", () => background = (background + 1) % 3);
        Button(668, 512, 150, "CHANNEL: " + new[] { "ALL", "COLOR", "LIGHT" }[channel], () => channel = (channel + 1) % 3);
        Button(826, 512, 166, "RES " + canvas.Width, ResizePreview);
        Text("STATUS: " + (selected?.Status ?? "-"), 352, 558, Color.LightGray, 1);
        Text("SOURCE: " + (selected?.Source ?? "-") + " / VISUAL: " + (selected?.Validation ?? "-"), 352, 576, Color.Gray, 1);
        Text("CLICK PREVIEW TO SPAWN ANOTHER INSTANCE", 352, 604, new(102, 159, 177), 1);
        Text("PLAYBACK / TIMELINE", 352, 638, Color.White);
        double progress = instance == null ? 0 : (loop ? playhead % instance.Definition.Duration : Math.Min(playhead, instance.Definition.Duration)) / instance.Definition.Duration;
        Rect(352, 664, 640, 22, new(38, 49, 63)); Rect(352, 664, (int)(640 * progress), 22, new(46, 129, 126));
        Text(playhead.ToString("F3") + " S", 360, 671, Color.White, 1);
        Button(352, 698, 116, paused ? "PLAY" : "PAUSE", () => paused = !paused);
        Button(476, 698, 116, "STEP", () => { paused = true; Advance(1.0 / 120); });
        Button(600, 698, 116, "RESTART", () => Select(selection));
        Button(724, 698, 116, loop ? "LOOP ON" : "LOOP OFF", () => { loop = !loop; Recreate(); });
        Button(848, 698, 144, "SPEED " + speed.ToString("F2"), () => speed = speed >= 2 ? .25f : speed * 2);
        Button(1028, 82, 264, particleEditor ? "PARTICLES / SWITCH PANEL" : "PROPERTIES / SWITCH PANEL", () => { particleEditor = !particleEditor; Recreate(); });
        Button(1028, 120, 264, "SEED " + seed, () => { seed++; Recreate(); });
        Button(1028, 154, 264, smooth ? "SMOOTH MODE" : "PIXEL MODE", () => { smooth = !smooth; Recreate(); });
        Button(1028, 188, 264, "PALETTE " + paletteIndex, () => { paletteIndex = (paletteIndex + 1) % palettes.Length; Recreate(); });
        if (particleEditor)
        {
            ValueControl("VELOCITY", velocityMultiplier, 230, .25f, 0, 4, v => velocityMultiplier = v);
            ValueControl("SIZE", sizeMultiplier, 278, .25f, .25f, 4, v => sizeMultiplier = v);
            ValueControl("EMIT RATE", rate, 326, .25f, 0, 4, v => rate = v);
            ValueControl("GRAVITY Y", gravity, 374, 10, -200, 200, v => gravity = v);
            ValueControl("DRAG", particleDrag, 422, .25f, 0, 5, v => particleDrag = v);
            ValueControl("TURBULENCE", turbulence, 470, 2, 0, 40, v => turbulence = v);
        }
        else
        {
            ValueControl("SCALE", scale, 230, .25f, .25f, 4, v => scale = v);
            ValueControl("STRENGTH", strength, 278, .1f, 0, 1, v => strength = v);
            ValueControl("EMIT RATE", rate, 326, .25f, 0, 4, v => rate = v);
            ValueControl("FREQUENCY", frequency, 374, .02f, .01f, .5f, v => frequency = v);
            ValueControl("PIXEL SIZE", pixelSize, 422, 1, 1, 32, v => pixelSize = v);
            ValueControl("LEVELS", levels, 470, 1, 2, 32, v => levels = v);
        }
        Button(1028, 518, 264, "STAR / UNSTAR", () => { if (selected != null) { if (!favorites.Add(selected.Id)) favorites.Remove(selected.Id); File.WriteAllText("workbench-favorites.json", System.Text.Json.JsonSerializer.Serialize(favorites)); } });
        Button(1028, 552, 264, "F5 TEST ALL", RunCatalogTest);
        Button(1028, 586, 264, "F6 PNG FRAME", ExportFrame);
        Button(1028, 620, 264, "F7 SAVE JSON", SavePreset);
        Button(1028, 654, 264, "F8 SPRITE SHEET", ExportSheet);
        Text($"{registry.Definitions.Count()} RUNNABLE / {BuiltInCatalog.Sources.Count} SOURCE ITEMS", 24, 752, new(91, 224, 201), 1);
        Text($"FPS {fps:F0}  UPDATE {updateMs:F2}MS  DRAW {drawMs:F2}MS  PARTICLES {instance?.ParticleCount ?? 0}  EXTRA {overlays.Count}  ALLOC {allocated} B", 352, 752, Color.LightGray, 1);
        Text(message, 24, 784, new(209, 184, 129), 1, 1270);
        batch.End(); drawMs = watch.Elapsed.TotalMilliseconds;
        if (smoke && ++frame == 4)
        {
            Directory.CreateDirectory("artifacts"); var pixels = new Color[1320 * 820]; GraphicsDevice.GetBackBufferData(pixels);
            using var screenshot = new Texture2D(GraphicsDevice, 1320, 820); screenshot.SetData(pixels);
            using (var file = File.Create("artifacts/workbench.png")) screenshot.SaveAsPng(file, 1320, 820);
            RunGpuSmoke(); Exit();
        }
        base.Draw(gameTime);
    }
    private void RunGpuSmoke()
    {
        var result = new List<string>();
        foreach (var mode in Enum.GetValues<PostProcessMode>()) { gpu.Clear(); gpu.Enable("shaders/" + BuiltInCatalog.Slug(mode.ToString()), new() { Mode = mode }); var tex = gpu.Apply(previewTexture, .4); var data = new uint[tex.Width * tex.Height]; tex.GetData(data); if (!data.Any(c => c != 0)) throw new Exception("Empty GPU output: " + mode); result.Add(mode + ": rendered/readback OK"); }
        File.WriteAllLines("artifacts/gpu-smoke.txt", result);
        if (Directory.Exists("artifacts/batch"))
        {
            int decoded = 0;
            foreach (var file in Directory.EnumerateFiles("artifacts/batch", "*.png"))
            {
                using var image = Texture2D.FromFile(GraphicsDevice, file);
                if (image.Width != 128 || image.Height != 64) throw new Exception("Unexpected batch sheet dimensions: " + file);
                decoded++;
            }
            File.WriteAllText("artifacts/png-decode.txt", $"Decoded {decoded} batch color/light PNGs using MonoGame. Dimensions verified.");
        }
    }
    private void ValueControl(string label, float value, int y, float step, float min, float max, Action<float> set)
    {
        Text(label + " " + value.ToString("F2"), 1028, y, Color.LightGray, 1);
        Button(1028, y + 14, 124, "-", () => { set(Math.Clamp(value - step, min, max)); Recreate(); });
        Button(1160, y + 14, 132, "+", () => { set(Math.Clamp(value + step, min, max)); Recreate(); });
    }
    private void Text(string s, int x, int y, Color c, int size = 2, int max = int.MaxValue) => font.Draw(batch, s, x, y, c, size, max);
    private void Rect(int x, int y, int w, int h, Color color) => batch.Draw(pixel, new Rectangle(x, y, w, h), color);
    private void Button(int x, int y, int width, string label, Action action)
    { var r = new Rectangle(x, y, width, 28); Rect(x, y, width, 28, r.Contains(Mouse.GetState().Position) ? new(49, 78, 85) : new(33, 46, 61)); Text(label, x + 8, y + 10, Color.LightGray, 1, width - 16); buttons.Add((r, action)); }
    private void RunCatalogTest()
    {
        int count = 0; var test = new PixelCanvas(160, 90);
        foreach (var d in registry.Definitions) { using var e = d.Create(new() { Position = new(80, 45), Seed = seed }); e.Seek(Math.Min(.4, d.Duration * .5)); test.Clear(); if (d.Metadata.Kind is EffectKind.Shader or EffectKind.Raster) TestScene.Render(test); e.Render(test); count++; }
        message = $"Catalog smoke test passed: {count} native effects. Unported source effects excluded.";
    }
    private void ExportFrame()
    { try { Directory.CreateDirectory("exports"); RenderPreview(); var tex = selected?.Definition?.Metadata.Kind == EffectKind.Shader ? gpu.Apply(previewTexture, playhead) : previewTexture; using var file = File.Create("exports/frame.png"); tex.SaveAsPng(file, tex.Width, tex.Height); message = "Saved exports/frame.png"; } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { message = e.Message; } }
    private void SavePreset()
    {
        if (selected?.Definition == null) return; Directory.CreateDirectory("exports");
        PresetJson.Save("exports/preset.json", new() { EffectId = selected.Id, Seed = seed, Scale = scale, Smooth = smooth, Loop = loop, Palette = paletteIndex == 0 ? null : palettes[paletteIndex].Select(c => $"#{c & 255:x2}{c >> 8 & 255:x2}{c >> 16 & 255:x2}").ToArray(), Parameters = Options().Parameters.ToDictionary() }); message = "Saved exports/preset.json";
    }
    private void ExportSheet()
    {
        if (selected?.Definition == null) return; Directory.CreateDirectory("exports");
        SpriteSheetExporter.Export(GraphicsDevice, selected.Definition, Options(), "exports/" + selected.Id.Replace('/', '-'), fps: 16, duration: Math.Min(3, selected.Definition.Duration), width: canvas.Width, height: canvas.Height);
        message = "Saved sprite sheet, light map and JSON in exports/.";
    }
    protected override void UnloadContent() { instance?.Dispose(); foreach (var e in overlays) e.Dispose(); gpu.Dispose(); previewTexture.Dispose(); pixel.Dispose(); batch.Dispose(); base.UnloadContent(); }
}
