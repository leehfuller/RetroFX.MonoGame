# CODEX IMPLEMENTATION PROMPT
# RetroFX.MonoGame — Unified Retro Special Effects Framework

## 1. Project Objective

Create a production-quality, reusable, extensible **C# / MonoGame visual effects framework** incorporating the capabilities, techniques, effect definitions, and relevant algorithms of six existing GitHub repositories.

The framework must serve as a general-purpose special-effects solution for multiple independent games.

**This is a full implementation assignment, not merely a design or research exercise.**

### Primary Technology

- C# with .NET 10.
- Current stable MonoGame 3.8.x release compatible with .NET 10.
- MonoGame DesktopGL as the primary runtime.
- Windows and macOS support.
- Linux support where practical.
- HLSL shaders compiled through the MonoGame content pipeline.
- Native C# implementation of all core runtime functionality.
- No JavaScript, Python, Godot, browser, or Tilengine dependency during gameplay.

External source repositories may use other languages for analysis, conversion, test comparisons, and asset generation.

The actual consuming games must use native C# libraries and standard MonoGame resources.

### Design Goals

Create a framework providing:

1. Procedural pixel-art effects.
2. Configurable particle simulation.
3. Complex, multi-stage animated effects.
4. Explosions, fire, smoke, electricity, plasma and other combat effects.
5. Retro scanline and raster effects.
6. GPU shader effects and post-processing.
7. Palette transformations and color cycling.
8. Dynamic glow and 2D lighting integration.
9. Effect sequencing and composition.
10. A reusable editor and visual effects workbench.
11. Deterministic animation and simulation.
12. Runtime and offline sprite-sheet generation.
13. Data-driven effects and presets.
14. A common integration API for multiple games.

The framework should support both pixel-perfect retro effects and smooth, detailed modern 2D visual effects.

Do not force all output into low-resolution pixel art.

---

## 2. Mandatory Upstream Sources

Inspect and evaluate all six repositories.

### Source A — PixelFX

https://github.com/patch-gg/pixelfx

**Role:** Primary procedural effect catalog.

Analyze and port:

- All effect categories and effect implementations.
- Procedural frame rendering.
- Stateful particle simulation.
- Deterministic randomization.
- Original palettes and color ramps.
- Pixel primitives.
- Color and additive light buffers.
- Animation timing.
- Looped effects.
- Character and attack animations.
- Special-purpose effect algorithms.

Inventory the actual catalog from the checked-out source. Do not assume a fixed effect count.

Every eligible source effect must have a traceable native implementation.

Preserve recognizable source appearance and animation behavior.

### Source B — SpriteFX

https://github.com/HoangLong256/spritefx

**Role:** High-quality pixel-art VFX generation and procedural animation methodology.

Analyze:

- JSON effect specifications.
- Timeline and phase definitions.
- Palette-restricted rendering.
- Explosion construction.
- Smoke and flame simulation.
- Sparks and erosion effects.
- Animation timing.
- Layer composition.
- Hit flashes.
- Sprite-sheet generation.
- Animation anchors.
- Effect tags and events.
- Pixel-art quality audits.

Create a compatible native specification and generation module where technically and legally appropriate.

Support importing or translating eligible SpriteFX JSON definitions.

Replicate the major reusable generation algorithms in C#, avoiding Python at game runtime.

Preserve authored examples as separate effects where licensing permits.

Implement validation inspired by SpriteFX's quality rules:

- Palette consistency.
- Animation continuity.
- Loop seams.
- Stray pixels.
- Flicker.
- Readability.
- Flash sequencing.
- Shape consistency.

These checks should be integrated into the visual workbench and validation tools.

### Source C — Pixel VFX Codex

https://github.com/888wing/pixel-vfx-codex

**Role:** Complex combat effects and multi-stage animations.

Inventory its complete collection of effect definitions and inspect the underlying rendering algorithms.

Areas of interest:

- Projectiles.
- Beams.
- Laser weapons.
- Charged attacks.
- Shockwaves.
- Explosions.
- Summoning sequences.
- Large-scale attacks.
- Enchanted weapons.
- Multi-stage animations.
- Area-of-effect attacks.
- Directional attacks.
- Attack scaling.
- Camera-dependent effects.

Implement reusable C# building blocks and applicable effects from this project.

Support effect phase sequencing:

Charge → Launch → Travel → Impact → Dissipation.

Support:

- Phase-specific timing.
- Particle emitters.
- Light bursts.
- Shocks and impact rings.
- Optional camera shake events.
- Target tracking.
- Effect chaining.
- Screen flashes.
- Event markers.
- Configurable scaling.

Separate visual effects from gameplay mechanics.

An effect may emit an event indicating an impact, but it must not independently apply damage or modify game state.

For original 3D or 2.5D effects that cannot be represented faithfully in a 2D renderer, provide suitable 2D adaptations and document the differences.

### Source D — MonoGame Extended Ember

https://github.com/MonoGame-Extended/Ember

**Role:** Particle editor and emitter architecture reference.

Analyze:

- Emitter configurations.
- Particle modifiers.
- Lifetime interpolation.
- Velocity interpolation.
- Color changes.
- Opacity curves.
- Particle emission shapes.
- Particle textures.
- Visual editing controls.
- Effect serialization.
- Runtime behavior.

Use relevant design patterns in a unified particle engine.

Implement a native visual editor inspired by Ember, integrated into RetroFX.Workbench.

Avoid maintaining two competing particle systems.

Evaluate whether MonoGame.Extended should be an optional integration, but do not require it for the core library unless there is a compelling, documented reason.

Do not embed the Ember application wholesale into the runtime.

### Source E — Tilengine

https://github.com/megamarc/Tilengine

**Role:** Classic retro graphics and raster effects.

Analyze its distinctive hardware-inspired rendering techniques.

Implement native MonoGame equivalents for applicable techniques:

- Horizontal raster displacement.
- Vertical raster displacement.
- Per-scanline scrolling.
- Per-column scrolling.
- Raster bars.
- Sine-wave distortions.
- Palette cycling.
- Palette transitions.
- Mosaic effects.
- Line-based scaling.
- Per-line color modifications.
- Sprite and background distortions.
- Layer transformations.
- Pixel displacement.
- Retro blending.
- Scanline-based transitions.
- Hardware-style graphical effects.

Prioritize techniques associated with classic Atari 8-bit, Atari ST, Amiga, Commodore 64 and arcade graphics.

The framework does not need to reproduce the entire Tilengine tile-map engine.

Extract the relevant special-effects capabilities and implement them using native C# and MonoGame shaders.

Do not introduce a runtime dependency on SDL, Tilengine, or its native binaries.

### Source F — VesperaFX

https://github.com/devkcud/VesperaFX

**Role:** Retro shader and post-processing techniques.

Inspect all available shader effects.

Implement applicable effects using MonoGame-compatible HLSL.

Expected areas include:

- Pixelation.
- Palette remapping.
- Ordered dithering.
- Bayer dithering.
- Color quantization.
- CRT display effects.
- Scanline overlays.
- Color separation.
- VHS distortion.
- Screen warping.
- Retro display degradation.
- Color banding.
- Stylized post-processing.

Preserve relevant shader settings and parameter relationships.

Create independent shader effects with strongly typed settings and serializable presets.

Do not copy Godot-specific shader code into the runtime without converting and validating its behavior.

---

## 3. Legal and Technical Due Diligence

Before porting code, verify the license of each repository and every relevant third-party asset or dependency.

Record:

- Repository URL.
- Commit SHA.
- Source language.
- License.
- Copyright notices.
- Third-party code.
- Third-party assets.
- Font and texture restrictions.
- Required attribution.
- Redistribution obligations.
- Commercial-use implications.
- Permitted integration strategy.

Particular attention is required for MPL-2.0 components, including Tilengine and VesperaFX.

MPL-2.0 is not equivalent to MIT.

If directly adapting MPL-covered source files, follow the applicable file-level source-disclosure and notice obligations. Do not assume compiling into a C# DLL removes those obligations.

Where appropriate, develop an independently authored implementation based on documented algorithms and observed behavior instead of copying source code.

Do not claim a clean-room implementation when the work was derived from inspecting protected source.

Do not incorporate restricted fonts, assets, or incompatible dependencies.

Deliver:

- `docs/SOURCE_AUDIT.md`
- `docs/LICENSE_COMPLIANCE.md`
- `THIRD_PARTY_NOTICES.md`
- `docs/SOURCE_PROVENANCE.md`

Any effect blocked by licensing must be clearly classified and documented rather than silently omitted.

---

## 4. Architecture: One Reusable Solution

Create:

`RetroFX.MonoGame.sln`

Use the following project structure:

```text
RetroFX.MonoGame/
│
├── RetroFX.MonoGame.sln
├── README.md
├── LICENSE
├── THIRD_PARTY_NOTICES.md
├── Directory.Build.props
├── Directory.Packages.props
│
├── src/
│   ├── RetroFX.Core/
│   ├── RetroFX.MonoGame/
│   ├── RetroFX.Particles/
│   ├── RetroFX.Procedural/
│   ├── RetroFX.Combat/
│   ├── RetroFX.Raster/
│   ├── RetroFX.Shaders/
│   ├── RetroFX.Lighting/
│   ├── RetroFX.Animation/
│   ├── RetroFX.Serialization/
│   └── RetroFX.Presets/
│
├── tools/
│   ├── RetroFX.Workbench/
│   ├── RetroFX.Baker/
│   ├── RetroFX.Catalog/
│   └── RetroFX.Validation/
│
├── samples/
│   ├── RetroFX.Sample.Basic/
│   ├── RetroFX.Sample.Shooter/
│   ├── RetroFX.Sample.Physics/
│   ├── RetroFX.Sample.Raster/
│   └── RetroFX.Sample.PostProcessing/
│
├── tests/
│   ├── RetroFX.Core.Tests/
│   ├── RetroFX.Particles.Tests/
│   ├── RetroFX.Procedural.Tests/
│   ├── RetroFX.Raster.Tests/
│   ├── RetroFX.Shaders.Tests/
│   ├── RetroFX.Integration.Tests/
│   └── RetroFX.Visual.Tests/
│
├── benchmarks/
│   └── RetroFX.Benchmarks/
│
├── content/
│   ├── shaders/
│   ├── palettes/
│   └── presets/
│
├── docs/
│   ├── ARCHITECTURE.md
│   ├── EFFECT_CATALOG.md
│   ├── SOURCE_AUDIT.md
│   ├── SOURCE_PROVENANCE.md
│   ├── PORTING_STRATEGY.md
│   ├── API_REFERENCE.md
│   ├── WORKBENCH_GUIDE.md
│   ├── INTEGRATION_GUIDE.md
│   ├── PERFORMANCE.md
│   ├── LICENSE_COMPLIANCE.md
│   └── ROADMAP.md
│
└── external/
    ├── pixelfx/
    ├── spritefx/
    ├── pixel-vfx-codex/
    ├── ember/
    ├── tilengine/
    └── vesperafx/
```

External repositories are reference sources and development dependencies, not required gameplay dependencies.

Use suitable `.gitignore` rules and reproducible source acquisition scripts.

Do not commit enormous generated reference galleries or unnecessary binaries into the main repository.

### Project Responsibilities

**RetroFX.Core**

Engine-independent primitives, timing, randomization, effect context, lifecycle, mathematics and catalogs.

**RetroFX.MonoGame**

MonoGame-specific rendering, GPU integration, resource handling, cameras and public facade.

**RetroFX.Particles**

General-purpose emitter and particle simulation framework.

**RetroFX.Procedural**

Procedural pixel-art rendering, PixelFX ports, SpriteFX-style generation, and common drawing algorithms.

**RetroFX.Combat**

Complex projectile, beam, blast, impact and multi-phase effects.

**RetroFX.Raster**

Retro hardware-inspired scanline, palette and displacement operations.

**RetroFX.Shaders**

Post-processing effects, shader configuration and HLSL integration.

**RetroFX.Lighting**

Glow, additive buffers, light composition and optional 2D dynamic lighting integrations.

**RetroFX.Animation**

Timelines, effect tracks, sequencing, character-anchored effects and event markers.

**RetroFX.Serialization**

JSON serialization, presets, schema validation and versioned data definitions.

**RetroFX.Presets**

Curated example effects, palettes and styles for practical use.

Keep dependencies directional and avoid circular project references.

Do not force every consuming game to reference the workbench, baker, benchmarking tools, or editor dependencies.

---

## 5. Unified Effect Model

All effect types must share a common lifecycle and metadata model.

Distinguish between:

- Procedural effects.
- Stateful simulated effects.
- Sprite-sheet animations.
- Shader effects.
- Raster effects.
- Composited multi-stage effects.

Use explicit capabilities rather than forcing every effect into an unsuitable inheritance hierarchy.

Define concepts equivalent to:

```csharp
public interface IEffectDefinition
{
    string Id { get; }
    EffectMetadata Metadata { get; }
}

public interface IEffectInstance : IDisposable
{
    bool IsAlive { get; }
    bool IsPaused { get; }

    void Update(float deltaTime);
    void Stop();
}
```

Refine these interfaces as necessary.

Effects should be instantiated from registered definitions.

Avoid allocating expensive resources every time an effect is played.

Use consistent IDs and namespaces.

Examples:

```text
pixelfx/explosions/...
spritefx/explosion/...
codex/weapons/...
particles/smoke/...
raster/water-ripple
raster/raster-bars
raster/heat-shimmer
shaders/crt
shaders/palette-remap
shaders/dither
```

Preserve original source IDs in effect metadata.

Prevent accidental ID collisions between source catalogs.

Duplicate effects must not be silently removed.

Where effects overlap, preserve distinct authored variants and expose optional aliases or curated presets.

---

## 6. Public MonoGame API

A consuming game should initialize one coherent service.

Desired usage:

```csharp
using RetroFX;

private RetroFxSystem effects;

protected override void LoadContent()
{
    effects = new RetroFxSystem(
        GraphicsDevice,
        Content);

    effects.LoadBuiltInCatalog();
}
```

### Playing Effects

```csharp
effects.Play(
    "pixelfx/explosions/large",
    new EffectOptions
    {
        Position = enemyPosition,
        Scale = 1.5f,
        Intensity = 0.9f,
        Seed = 12345
    });
```

### Looping Effects

```csharp
var engineTrail = effects.Play(
    "particles/rocket-exhaust",
    new EffectOptions
    {
        Position = shipPosition,
        Loop = true,
        FollowTarget = shipTransform
    });
```

`FollowTarget` should be backed by a lightweight transform abstraction or resolver rather than requiring gameplay objects to implement framework-specific interfaces.

### Shader Effects

```csharp
effects.PostProcessing.Enable(
    "shaders/crt",
    new CrtSettings
    {
        ScanlineStrength = 0.25f,
        Curvature = 0.05f
    });
```

### Raster Effects

```csharp
effects.Raster.Play(
    "raster/heat-shimmer",
    new RasterEffectOptions
    {
        Region = exhaustRegion,
        Strength = 0.35f,
        Frequency = 6f
    });
```

### Updates

```csharp
protected override void Update(GameTime gameTime)
{
    effects.Update(gameTime);
}
```

### Rendering

Provide a high-level rendering interface supporting:

```csharp
effects.DrawWorld(spriteBatch, camera);
effects.DrawForeground(spriteBatch, camera);
effects.DrawScreenSpace(spriteBatch);
```

Provide separate post-processing composition operations.

Design around correct MonoGame SpriteBatch begin/end usage, GraphicsDevice state restoration and RenderTarget ownership.

If an effect needs a specific render target or blend mode, it must integrate without corrupting the consuming game's graphics state.

Provide both a convenient default pipeline and lower-level controls for advanced integration.

---

## 7. Deterministic Simulation

Determinism is a core requirement.

Implement:

- Seeded pseudo-random generation.
- Fixed-step simulation.
- Controlled accumulator behavior.
- Deterministic particle emission.
- Time-based procedural rendering.
- Repeatable parameter evaluation.
- Stable effect initialization.
- Reproducible effect timelines.

PixelFX-style simulated effects should support 120 Hz fixed-step behavior where appropriate.

The public API should not assume all effects operate at the same simulation rate.

Support effects rendered at 30, 60, 120 FPS or higher without coupling simulation timing to draw frequency.

Procedural effects should support time seeking.

Stateful effects should support deterministic replay, with optional snapshots for efficient seeking.

Document the distinction between exact reproducibility within a platform/build and cross-platform bit-identical results. Avoid promising bit-identical floating-point output without testing it.

---

## 8. Reusable Particle Engine

Build one native particle engine for all modules.

### Particle Properties

Support:

- Position.
- Velocity.
- Acceleration.
- Lifetime.
- Age.
- Size.
- Rotation.
- Rotation velocity.
- Color.
- Opacity.
- Scale.
- Glow.
- Drag.
- Gravity.
- Layer.
- Particle type.
- Optional trails.
- Custom parameters.

### Emitter Shapes

Implement:

- Point.
- Rectangle.
- Line.
- Circle.
- Ring.
- Arc.
- Cone.
- Radial burst.
- Directional stream.
- Spiral.
- Trail.
- Surface.
- Path.
- Mesh or polygon boundary where useful.

### Modifiers

Implement:

- Gravity.
- Drag.
- Turbulence.
- Noise.
- Attraction.
- Repulsion.
- Vortex.
- Rotation over lifetime.
- Color over lifetime.
- Size over lifetime.
- Opacity over lifetime.
- Velocity over lifetime.
- Pulsation.
- Flicker.
- Dissolve.
- Collision response.
- Bounce.
- Particle chaining.

### Curves

Support:

- Linear.
- Ease-in/out.
- Cubic.
- Smoothstep.
- Bezier.
- Keyframed curves.
- Step interpolation.
- Randomized parameter ranges.

Borrow useful concepts from Ember, but keep the final runtime coherent and independent.

### Particle Simulation

Prefer object pooling or data-oriented storage when profiling demonstrates benefits.

Minimize runtime allocations.

Support configurable particle capacity and budgets.

Do not make collision detection mandatory. Provide hooks for MonoGame games using Box2D, Jolt, or custom physics.

---

## 9. Procedural Pixel Effects

Port the complete eligible PixelFX catalog.

Also implement compatible algorithms and examples derived from SpriteFX.

Create reusable primitives for:

- Pixel drawing.
- Lines.
- Arcs.
- Filled polygons.
- Rectangles.
- Dithering.
- Noise.
- Flames.
- Smoke.
- Sparks.
- Lightning.
- Explosions.
- Rings.
- Shockwaves.
- Plasma.
- Water.
- Ice.
- Energy beams.
- Dissolve effects.
- Animated shapes.

Provide configurable logical effect resolution.

Support both:

**Pixel mode:** Hard-edged pixels, nearest-neighbor scaling, palette restrictions and pixel-stable animation.

**Smooth mode:** Higher-resolution effects with anti-aliasing, smooth scaling, continuous alpha and optional bloom.

Do not simply scale an effect and call it a high-resolution implementation.

Expose the output mode and quality settings in the effect metadata and workbench.

---

## 10. Complex Combat Effects

Build a reusable combat VFX composition system, informed by Pixel VFX Codex.

Support effect timelines containing parallel and sequential tracks.

Example:

```text
WeaponFire
  ├── ChargeGlow
  ├── MuzzleFlash
  ├── Projectile
  │    ├── Trail
  │    └── Light
  ├── Impact
  │    ├── Sparks
  │    ├── Explosion
  │    ├── Shockwave
  │    └── Debris
  └── Dissipation
```

Provide parameterized variants for:

- Laser shots.
- Plasma bolts.
- Ion projectiles.
- Railguns.
- Missile exhaust.
- Missile impacts.
- Bomb explosions.
- Shield impacts.
- Energy barriers.
- Electric arcs.
- Boss beams.
- Charged weapons.
- Shockwave attacks.
- Directional blasts.
- Large-scale explosions.

Support configurable anchors and moving targets.

Game-controlled behavior must be authoritative for hit detection and damage.

Do not make visual particle positions the sole basis of gameplay collision detection.

Effects may publish events such as:

- Started.
- Charged.
- Fired.
- Impact.
- PeakIntensity.
- Completed.

Audio, camera shake and gameplay response should be connected through optional event handlers.

---

## 11. Retro Raster Effects

Implement Tilengine-inspired raster effects as native MonoGame components.

Required effects:

1. Horizontal sine-wave distortion.
2. Vertical sine-wave distortion.
3. Independent scanline offsets.
4. Per-column displacement.
5. Palette cycling.
6. Raster color bars.
7. Copper-style gradients.
8. Screen splits.
9. Layer parallax displacement.
10. Heat haze.
11. Water reflection.
12. Ripple distortion.
13. Mosaic transitions.
14. Horizontal blinds.
15. Vertical blinds.
16. Wipes.
17. Screen wobble.
18. Background perspective scaling.
19. Retro sprite warping.
20. Palette fades and transitions.

Implement time-based animation, including support for independently controlled raster regions.

Allow effects to target:

- Entire screen.
- An individual RenderTarget2D.
- Background layers.
- Foreground layers.
- Rectangular regions.
- Selected game-specific surfaces.

Support palette limits inspired by classic hardware.

Include palette presets for Atari 8-bit, Atari ST, Amiga and C64 aesthetics where suitable and legally usable.

Do not make the visual workbench rely on emulated old hardware.

Use modern GPU techniques to reproduce the visual behavior.

---

## 12. Shader and Post-Processing Engine

Port applicable VesperaFX shader techniques into MonoGame HLSL.

Build a configurable post-processing pipeline.

Required capabilities:

- Pixelation.
- Palette reduction.
- Palette lookup.
- Ordered dithering.
- Bayer dithering.
- Color quantization.
- CRT scanlines.
- CRT curvature.
- Phosphor-like persistence where practical.
- RGB separation.
- Screen distortion.
- VHS glitches.
- Noise overlays.
- Color grading.
- Posterization.
- Color channel offsets.
- Vignette.
- Bloom integration.
- Heat distortion.
- Displacement maps.

Define a reusable shader abstraction.

Support:

- Shader registration.
- Parameter validation.
- Strongly typed settings.
- Serialization.
- Runtime parameter changes.
- Shader chaining.
- Enable/disable.
- Pipeline reordering.
- Render-target reuse.
- Per-effect quality options.

Implement resource-efficient ping-pong rendering for chained screen-space passes.

Provide a built-in diagnostic view for intermediate render targets.

Do not claim direct GLSL/Godot compatibility. Convert and validate shader behavior for the actual MonoGame backends.

---

## 13. Lighting and Composition

Implement an optional lighting module.

Support:

- Additive light buffers.
- Glow masks.
- Light flashes.
- Emissive particles.
- Soft light sprites.
- Light falloff.
- Flickering light.
- Explosion illumination.
- Screen-space light compositing.
- Optional bloom.
- Light intensity curves.

Maintain compatibility with the original PixelFX color/light buffer design.

Allow visual light effects without requiring a full dynamic lighting engine.

Provide optional interfaces for integration with external 2D lighting solutions.

A lighting module must not force every game to use deferred rendering.

Document practical limitations of additive glow versus physical scene illumination.

---

## 14. Effect Timeline and Composition

Implement a reusable composition model capable of combining multiple effect types.

A composed effect may contain:

- Particle tracks.
- Procedural tracks.
- Sprite animation tracks.
- Shader tracks.
- Raster tracks.
- Lighting tracks.
- Audio event markers.
- Camera event markers.
- Parameter animation tracks.

Support:

- Sequential execution.
- Parallel execution.
- Delayed start.
- Conditions supplied by the game.
- Repeat.
- Ping-pong where meaningful.
- Pause/resume.
- Playback speed.
- Time offset.
- Parameter binding.
- Completion callbacks.

Represent composites as JSON where practical.

Support nested effects with safeguards against recursive definitions.

Create reusable effects that can coordinate an explosion, shockwave, screen distortion and light flash through one call.

---

## 15. Effect Presets and Data

Use JSON for authorable effect definitions.

Maintain strongly typed APIs for runtime access.

Support:

- Parameter schemas.
- Default values.
- Validation.
- Preset inheritance.
- Named palettes.
- Seed overrides.
- Effect variants.
- Quality settings.
- Platform support metadata.
- Source provenance.
- Versioning and migration.

Provide a common catalog with categories:

- Explosions.
- Fire.
- Smoke.
- Sparks.
- Electricity.
- Plasma.
- Lasers.
- Missiles.
- Water.
- Ice.
- Nature.
- Weather.
- Magic.
- UI.
- Transitions.
- Raster.
- Post-processing.
- Lighting.
- Composite effects.

Each entry must identify its implementation type and source provenance.

---

## 16. Unified Visual Workbench

Create a standalone MonoGame desktop application:

**RetroFX.Workbench**

This is a required deliverable.

It should act as a visual laboratory for every type of effect.

### Main Layout

```text
+------------------------------------------------------+
| RetroFX Workbench                                    |
+---------------+----------------------+---------------+
|               |                      |               |
| EFFECT        | LIVE EFFECT PREVIEW  | PROPERTIES    |
| CATALOG       |                      |               |
|               |                      | Parameters    |
| Categories    | Background           | Palette       |
| Search        | Grid                 | Seed          |
| Favorites     | Transparency         | Timing        |
| Source        | Zoom                 | Layers        |
|               |                      | Lighting      |
|               |                      |               |
+---------------+----------------------+---------------+
| PLAYBACK / TIMELINE                                  |
| Play | Pause | Step | Restart | Loop | Speed          |
+------------------------------------------------------+
| PERFORMANCE / DEBUG                                  |
| FPS | Particles | Draw Calls | GPU/CPU | Allocations |
+------------------------------------------------------+
```

### Catalog Browser

Must support:

- Every effect from all eligible sources.
- Filtering by repository.
- Filtering by effect category.
- Searching by name.
- Searching by tags.
- Thumbnail previews.
- Favorites.
- Implementation status.
- Validation status.
- Pixel/smooth mode indicators.

### Preview

Support:

- Live effect playback.
- Configurable background.
- Checkerboard transparency.
- Multiple simultaneous effects.
- Different rendering resolutions.
- Zoom.
- Pixel-perfect mode.
- Smooth mode.
- Grid.
- Origin and anchor markers.
- Color/light channel inspection.
- Time scrubbing where supported.

### Particle Editor

Incorporate Ember-inspired functionality:

- Create emitters.
- Edit emission shapes.
- Edit rates.
- Edit velocity.
- Edit modifiers.
- Edit particle properties.
- Edit curves.
- Preview changes immediately.
- Save presets.

### Procedural Editor

Support:

- Effect parameter editing.
- Palette adjustments.
- Seed changes.
- Logical resolution changes.
- Procedural animation inspection.

### Timeline Editor

Support:

- Adding effects as tracks.
- Moving tracks.
- Adjusting phase timing.
- Parameter keyframes.
- Light flashes.
- Shader transitions.
- Event markers.
- Composite preview.

### Shader Editor

Support:

- Shader selection.
- Live parameter changes.
- Reordering.
- Enabling/disabling effects.
- Comparison views.
- Intermediate pass inspection.

### Raster Editor

Support interactive controls for:

- Wave amplitude.
- Frequency.
- Offset.
- Speed.
- Scanline ranges.
- Palette transitions.
- Displacement maps.
- Region selection.

### Export

Support:

- JSON presets.
- PNG frames.
- Sprite sheets.
- Animated GIF previews where practical.
- Effect metadata.
- Animation pivot metadata.
- Separate light maps.
- Shader parameter presets.

### Diagnostics

Display:

- FPS.
- Update time.
- Render time.
- Particle count.
- Active effects.
- Draw calls where measurable.
- GPU resource allocations.
- Render target usage.
- Managed memory allocations.
- Effect budget utilization.

An editor dependency may be introduced in the workbench, but must not become a required runtime dependency.

---

## 17. Sprite-Sheet Baking

Create:

`RetroFX.Baker`

Provide command-line export of eligible effects.

Support:

- Individual effects.
- Groups.
- Entire catalogs.
- Composite effects.
- Resolution.
- Frame rate.
- Duration.
- Seed.
- Palette.
- Quality.
- Transparent output.
- PNG sprite sheets.
- Frame metadata.
- Separate light maps.
- Loop metadata.

Example:

```bash
dotnet run --project tools/RetroFX.Baker \
  --effect pixelfx/explosions/large \
  --fps 60 \
  --seed 1234 \
  --output ./export
```

Use the same runtime implementations wherever possible.

GPU-dependent effects may require an offscreen graphics context and must document that requirement.

Support batch baking for release builds.

---

## 18. Performance and Resource Management

Optimize for real-time 2D games targeting at least 60 FPS on appropriate hardware.

Avoid per-frame:

- Large allocations.
- Texture creation.
- RenderTarget creation.
- Reflection-based dispatch.
- JSON parsing.
- Unnecessary array copying.
- Shader recompilation.
- Redundant buffer uploads.

Implement:

- Resource caching.
- Particle pooling.
- Effect pooling where appropriate.
- Render target pooling.
- Batching.
- Effect budgets.
- Quality levels.
- Spatial culling.
- Configurable simulation limits.
- Deterministic overload behavior.

Use BenchmarkDotNet or a suitable equivalent for CPU benchmarks.

Add actual MonoGame runtime performance scenarios for GPU-heavy effects.

Measure:

- Hundreds of simple effects.
- Thousands of particles.
- Large explosions.
- Overlapping transparent effects.
- Multiple light sources.
- Raster distortion.
- Multi-pass shader pipelines.
- Combined effects.

Do not invent benchmark results.

---

## 19. Sample Applications

Create independent runnable MonoGame sample projects.

### Basic Sample

Demonstrate:

- Procedural effects.
- Particle emitters.
- Shader effects.
- Raster effects.
- Composite effects.

### Shooter Sample — Centaurian-Style

Create a side-scrolling arcade demo with:

- Ship exhaust.
- Weapon muzzle flashes.
- Plasma bolts.
- Missile trails.
- Enemy explosions.
- Heat shimmer.
- Impact sparks.
- Shield effects.
- Atmospheric smoke.
- Boss-style energy attacks.

### Physics Sample — Marble Muddle-Style

Demonstrate:

- Collision sparks.
- Ball trails.
- Pinball flashes.
- Ricochets.
- Electric arcs.
- Smoke.
- Fire.
- Impact particles.
- Physics event integration.

Avoid requiring a specific physics engine.

### Raster Sample

Show:

- Atari-style raster bars.
- Amiga-style copper gradients.
- Heat shimmer.
- Wavy backgrounds.
- Water reflection.
- Scanline distortion.
- Palette cycling.

### Post-Processing Sample

Show:

- Pixelation.
- CRT effects.
- Dithering.
- Palette restriction.
- VHS distortion.
- Screen glitches.
- Chained shaders.

All samples must use the compiled library rather than copied effect implementations.

---

## 20. Automated Validation and Visual Parity

Build a validation workflow covering source-derived effects.

### Effect Inventory

For each source effect, record:

- Repository.
- Commit SHA.
- Source ID.
- Category.
- Source path.
- Description.
- Implementation strategy.
- Native effect ID.
- License.
- Porting status.
- Visual validation status.

Maintain this inventory as machine-readable JSON and human-readable Markdown.

### Validation Strategy

Render representative source outputs, using source tools where available.

Compare against native implementations at equivalent:

- Resolution.
- Seed.
- Time.
- Palette.
- Configuration.
- Composition settings.

Evaluate:

- Shape.
- Color.
- Motion.
- Timing.
- Loop quality.
- Light behavior.
- Pixel-art consistency.

Automate frame comparisons and contact sheet creation.

Use documented, effect-type-specific tolerances instead of declaring every non-identical frame a failure.

Do not claim visual parity without visual evidence.

### Catalog Coverage

Track separately:

1. Effects discovered.
2. Effects legally eligible.
3. Effects implemented.
4. Effects tested.
5. Effects visually validated.
6. Effects intentionally adapted.
7. Effects blocked or incomplete.

These figures must be available in the workbench and generated documentation.

---

## 21. Integration and Distribution

The solution should be reusable across multiple independent game repositories.

Provide NuGet packages for:

```text
RetroFX.Core
RetroFX.MonoGame
RetroFX.Particles
RetroFX.Procedural
RetroFX.Combat
RetroFX.Raster
RetroFX.Shaders
RetroFX.Lighting
RetroFX.Animation
```

Package only modules that are genuinely useful as independent dependencies.

A convenient umbrella package may reference common modules.

Provide:

- XML API documentation.
- Semantic versioning.
- Package metadata.
- Local NuGet feed instructions.
- Build scripts.
- Automated tests.
- Windows/macOS build verification.
- Content pipeline instructions.
- Shader packaging instructions.
- Example integration.

The consuming game must not need to clone or build any of the six source repositories.

The workbench, external source repositories, and development tools must remain optional.

---

## 22. Integration with My Existing Games

### Centaurian II

Focus on:
- Ship propulsion.
- Missiles.
- Projectiles.
- Boss weapons.
- Plasma.
- Explosions.
- Screen shake.
- Heat distortion.
- Atmospheric entry.
- Planetary environmental effects.

### Marble Muddle

Focus on:
- Pinball lighting.
- Marble collisions.
- Sparks.
- Trails.
- Smoke.
- Flashes.
- Object destruction.
- Electric effects.

### Fighting Front

Focus on:
- Artillery impacts.
- Smoke.
- Muzzle flashes.
- Fire.
- Battlefield weather.
- Explosion animation.
- Environmental effects.

Do not edit these existing game repositories.

Provide reusable integration examples that can be transferred into each game independently.

---

## 23. Development Roadmap

### Phase 1 — Source Research and Inventory

Clone all six repositories.

Read the source, licensing information and documentation.

Build a cross-repository capability matrix.

Record overlaps, unique algorithms, portability concerns and licensing restrictions.

Deliver the complete catalog and architecture.

### Phase 2 — Core Runtime

Implement:

- Solution structure.
- Effect registry.
- Effect lifecycle.
- Deterministic timing.
- Seeded randomness.
- Rendering abstraction.
- Resource management.
- Basic MonoGame integration.

Create a runnable sample.

### Phase 3 — Particle Engine

Implement a complete emitter system, modifiers, curves, and particle rendering.

Use Ember as a reference.

Add particle editor functionality progressively.

### Phase 4 — PixelFX Procedural Port

Port every eligible PixelFX effect.

Maintain full catalog coverage and visual parity results.

### Phase 5 — SpriteFX Integration

Implement compatible effect specifications and selected generation algorithms.

Port eligible source examples.

Implement sprite quality validation rules.

### Phase 6 — Pixel VFX Codex Integration

Port eligible effect definitions and reusable algorithms.

Implement complex timelines and combat effect composition.

### Phase 7 — Raster Effects

Implement the Tilengine-inspired raster and palette system.

Create the raster sample.

### Phase 8 — Shader Effects

Port relevant VesperaFX techniques.

Create the post-processing pipeline and sample.

### Phase 9 — Workbench

Complete:

- Effect catalog.
- Preview.
- Particle editor.
- Procedural inspector.
- Timeline.
- Raster editor.
- Shader controls.
- Diagnostics.
- Export.

### Phase 10 — Baking and Presets

Complete sprite-sheet baking, JSON presets, and batch exports.

### Phase 11 — Validation and Optimization

Run tests, visual parity comparisons, performance benchmarks and compatibility checks.

### Phase 12 — Packaging

Generate NuGet packages and integration documentation.

Run all samples.

Perform a final acceptance audit.

Maintain `docs/ROADMAP.md` continuously.

---

## 24. Acceptance Criteria

The solution is complete only when:

- All six repositories have been inspected.
- Source licenses and provenance are documented.
- The solution builds successfully.
- Core runtime functionality is native C#.
- No external source runtime is required by games.
- The complete eligible PixelFX catalog is ported.
- SpriteFX's relevant procedural methods and eligible definitions are incorporated.
- Pixel VFX Codex's relevant algorithms and eligible effect definitions are incorporated.
- Ember-inspired particle editing and simulation capabilities are implemented.
- Tilengine-inspired raster features are implemented.
- VesperaFX-inspired post-processing features are implemented.
- A single unified effect registry is available.
- Effects support deterministic playback.
- The visual workbench runs.
- The baking tool runs.
- The sample applications run.
- Shader and lighting composition works.
- Tests execute successfully.
- Performance results are documented.
- Licensing obligations are satisfied.
- The library can be referenced from multiple independent MonoGame projects.

Each source-derived effect must have an explicit implementation and validation status.

Do not substitute an undocumented generic effect for a required port.

---

## 25. Engineering Constraints

1. Use native C# for game runtime.
2. Target .NET 10.
3. Support MonoGame DesktopGL.
4. Keep core logic separate from rendering.
5. Minimize external dependencies.
6. Keep tools separate from runtime.
7. Preserve deterministic behavior.
8. Design for commercial game use.
9. Support both pixel-perfect and smooth effects.
10. Prevent source ID conflicts.
11. Do not duplicate particle engines.
12. Do not assume all source effects are equivalent.
13. Do not hide unported effects behind placeholders.
14. Do not silently omit licensing restrictions.
15. Avoid unnecessary abstractions that impair performance.
16. Avoid whole-engine dependencies where a focused implementation is sufficient.
17. Keep the solution buildable as phases progress.
18. Maintain accurate test and implementation status.
19. Do not claim features are complete without implementation and validation.
20. Prioritize practical maintainability for a small game development team.

---

## 26. Codex Execution Instructions

Begin immediately.

First, clone and inspect all six repositories and produce the source audit, complete inventory, architecture, and roadmap.

Next, create the full solution structure, core runtime, and an executable MonoGame demonstration.

Continue implementing phases in dependency order.

At the end of every phase:

1. Build the solution.
2. Execute relevant tests.
3. Run the applicable sample or validation tool.
4. Update the implementation catalog.
5. Update the roadmap.
6. Record known defects and incomplete effects.

Do not stop after producing documentation.

Do not mark an implementation complete merely because the effect has an ID or placeholder class.

When the complete scope exceeds the available execution context, preserve the buildable solution, document exact next steps, and leave sufficient instructions for subsequent Codex sessions to resume without repeated discovery.

Where reasonable, work independently and avoid requesting approval for ordinary implementation decisions.

### Final Deliverables

Provide:

- Full Visual Studio solution.
- Native MonoGame libraries.
- All eligible implemented source effects.
- Unified effect catalog.
- Particle editor.
- Procedural effects editor.
- Timeline editor.
- Raster effects editor.
- Shader post-processing editor.
- Sprite-sheet baker.
- Example applications.
- Automated tests.
- Performance benchmarks.
- NuGet packages.
- Licensing documentation.
- Integration guide.
- Updated roadmap.

### Final Report

Report:

- Source commits analyzed.
- Total effects discovered per repository.
- Total effects eligible for porting.
- Total effects implemented.
- Total effects visually validated.
- Remaining missing effects.
- Shader implementation coverage.
- Raster implementation coverage.
- Workbench feature coverage.
- Build results.
- Test results.
- Benchmark results.
- Supported runtime platforms.
- Exact commands to run every executable project.
- Exact steps to integrate into an existing MonoGame game.

**Ultimate objective: Build a cohesive, reusable, native MonoGame special-effects framework that combines the strongest features of PixelFX, SpriteFX, Pixel VFX Codex, Ember, Tilengine and VesperaFX, while remaining independent, performant, maintainable and usable across all my current and future retro-inspired games.**
