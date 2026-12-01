# Integration

Use .NET 10 and MonoGame DesktopGL 3.8.6.1. Reference the MonoGame facade project or local package; upstream checkouts and tools are optional.

```powershell
dotnet add YourGame.csproj reference F:/RetroFX/src/RetroFX.MonoGame/RetroFX.MonoGame.csproj
# Alternative after scripts/build.ps1 -Pack:
dotnet nuget add source F:/RetroFX/artifacts/packages --name RetroFXLocal
dotnet add YourGame.csproj package RetroFX.MonoGame --version 0.1.0
```

```csharp
using RetroFX;
// LoadContent:
fx = new RetroFxSystem(GraphicsDevice, Content, 1280, 720);
fx.LoadBuiltInCatalog();
fx.Play("pixelfx/projectiles/laser-bolt", new EffectOptions {
    Position = new System.Numerics.Vector2(300, 200), Seed = 1234 });
var trail = fx.Play("particles/rocket-exhaust", new EffectOptions {
    Loop = true,
    FollowTarget = () => new System.Numerics.Vector2(ship.X, ship.Y) });
// Update:
fx.Update(gameTime);
// Draw, with spriteBatch not already begun:
fx.DrawWorld(spriteBatch);
fx.DrawForeground(spriteBatch);
fx.DrawScreenSpace(spriteBatch);
// UnloadContent:
fx.Dispose();
```

Canvas size is fixed at construction. Choose world coordinates/camera accordingly. World/Foreground draw methods accept an optional XNA Matrix. Positions/follow functions use System.Numerics. Stop ends a handle immediately. Loop=null uses the definition default. IsPaused controls individual instances. Exceeding MaxActiveEffects throws rather than evicting an existing instance.

Draw your scene into a caller-owned target, restore the intended destination, then apply GPU processing:

```csharp
fx.PostProcessing.Enable("shaders/crt", new RetroFX.Shaders.CrtSettings {
    ScanlineStrength = .25f, Curvature = .05f });
Texture2D result = fx.PostProcessing.Apply(sceneTarget, elapsedSeconds);
spriteBatch.Begin(samplerState: SamplerState.PointClamp);
spriteBatch.Draw(result, destinationRectangle, Color.White);
spriteBatch.End();
```

The returned target is pipeline-owned (or the original input when disabled). Do not dispose it or feed an internal target back as the next source. Move(from,to) orders passes; Disable/Clear removes them. See ARCHITECTURE.md for graphics-state boundaries.

RasterProcessor.Apply transforms distinct packed RGBA source/destination spans with RasterSettings. The facade currently has no Raster.Play region controller. Compiled HLSL is embedded for DesktopGL; DirectX is not packaged. After shader changes install the matching compiler and run:

```powershell
dotnet tool install dotnet-mgfxc --tool-path .tools --version 3.8.6.1
./scripts/build-shaders.ps1
```

`content/shaders/Content.mgcb` gives a standard MonoGame pipeline equivalent. Ordinary builds use included bytecode and require no MGCB build.

Transfer examples: Centaurian II can follow a ship transform with exhaust and consume camera markers itself; Marble Muddle can play particles/sparks at collision positions; Fighting Front can play combat/missile-impact at artillery hits. Sample.Physics uses custom collision math. No existing game repositories were changed.
