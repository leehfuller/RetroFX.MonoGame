# API reference

XML documentation is generated alongside DLLs.

| API | Responsibility |
|---|---|
| EffectRegistry | Unique registration, runnable definitions, unavailable-ID errors. |
| IEffectDefinition / IEffectInstance | Metadata/factory; update, seek, render, pause, stop, disposal. |
| EffectOptions | Position, scale, intensity, seed, loop, smooth, layer, follow resolver, palette, parameters. |
| FixedClock / SeededRandom / Curve | Repeatable ticks, randomness and scalar interpolation. |
| ParticleDefinition / EmitterSettings / ParticleInstance | Unified fixed-step simulation, profiles, forces, curves, budgets and collision callback. |
| CompositeDefinition / CompositeInstance | Validated tracks, game conditions, events, speed and completion. Seeking suppresses notifications. |
| PixelCanvas | Packed straight-alpha color, separate additive light and drawing/composition. |
| RasterProcessor / RasterSettings | Distinct-buffer CPU frame/layer transforms. |
| PostProcessReference / PostProcessSettings / CrtSettings | CPU reference and strongly typed shader settings. |
| GpuPostProcessing | Enable, Disable, Move, Clear, Apply and owned cached targets. |
| EffectPreset / PresetJson | Validated version-1 native JSON, no delegate serialization. |
| SpriteFxTimelineImporter | Source phase/cadence/hold import with unsupported render-kind reporting. |
| RetroFxSystem | Public MonoGame registry/play/update/draw facade and GPU composition. |
| SpriteSheetExporter / PngWriter | Shared-renderer export, pivots and light maps. |

Query IDs/default metadata with `tools/RetroFX.Catalog --json`. There is no full modifier graph, composite JSON importer, sprite-sheet runtime player, preset inheritance or version migration beyond rejection of unsupported versions. ROADMAP.md distinguishes planned APIs from available ones.
