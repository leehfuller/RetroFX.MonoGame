# Architecture

Dependencies point toward Core. Engine-independent modules use System.Numerics and packed RGBA buffers. Only MonoGame and executable frontends reference MonoGame.Framework.DesktopGL. Presets assembles the registry and embeds source inventory JSON. Serialization depends only on Core. Editor dependencies are absent from runtime projects.

Core owns definitions, metadata, instances, options, registration, capabilities, deterministic math, curves, the fixed clock, CPU buffers and PNG encoding. Particles owns the sole stateful emitter implementation. Procedural owns time-evaluated renderers and source ports. Animation owns tracks, graph validation, markers and composition; Combat supplies example composites. Raster and Shaders provide independent frame transforms. Lighting owns a bounded point-light list. MonoGame owns texture uploads, SpriteBatch integration, GPU composition and sheet export.

The shared lifecycle is Definition → Create(options) → Update/Seek → Render → Dispose. FilterDefinition transforms existing color/light composition through distinct cached input/output buffers. TestScene is a development scene, never injected into games automatically. Workbench shader entries use HLSL; headless validation/baking uses CPU references.

Simulation uses 120 Hz ticks. FixedClock retains backlog and processes at most 240 ticks per call; Advance(0) can drain extreme backlog. Draw frequency is independent. Particle seeking resets/replays up to 3600 seconds. Snapshots are not implemented. Reproducibility is tested within this Windows build; cross-platform floating-point bit identity is not promised.

Particle arrays allocate once per instance, compact on death and reuse storage. At capacity, newest particles are dropped after consuming the same random inputs. Update delegates are cached. Texture2D and GPU ping/pong targets are reused until resolution changes. Shared particle-array pools, instance pools, spatial culling, generalized target pools and GPU lighting/particles remain future work.

Composite graphs reject recursion/nesting beyond 16 levels before instance allocation. Intervals support parallel/sequential/delayed tracks; conditions come from the game. Markers and completion events are visual notifications, never gameplay damage. Composite JSON, parameter bindings, ping-pong and a full timeline editor are not implemented.

Facade draw methods require an idle SpriteBatch and manage Begin/End. They restore blend, depth/stencil, rasterizer, slot-0 sampler and texture state. GPU composition also restores render targets and viewport. Callers using custom vertex/index buffers or shaders must reestablish those bindings after SpriteBatch. These APIs do not promise restoration of every GraphicsDevice binding.
