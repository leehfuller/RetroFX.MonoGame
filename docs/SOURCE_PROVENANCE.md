# Source provenance

The [441-entry inventory](../content/catalog/source-inventory.json) records source paths, IDs, commit, license, strategy, status and native IDs.

| Native feature | Origin | Treatment/evidence |
|---|---|---|
| Core/RandomMath | PixelFX core/math.js | MIT hash/Mulberry32/noise adaptation; known RNG sequence tested. |
| Core/PixelCanvas | PixelFX painter/color/frame model | MIT-attributed buffer/glow adaptations with original extra API and smooth-disc rasterization. |
| Procedural/PixelFxLaser | projectiles/laser-bolt.js, _lib.js beat, sim.js sparkle, painter.js | Direct port; source-sized default-palette color/light buffers matched at six times, seed 1234. |
| Procedural/PixelFxArrow | projectiles/arrow.js and same helpers | Direct port including authored pattern arrays; six sampled color/light buffers matched. |
| Serialization/SpriteFxTimeline | SpriteFX fx/timeline.py | MIT phase/cadence/hold conversion; source layers remain unsupported. |
| Shaders/PostProcessSettings; content/shaders/PostProcess.fx | VesperaFX CRT/VHS relationships and methodology | MPL-marked CPU reference/HLSL conversion. Twelve modes rendered; no full suite parity claim. |
| Raster/RasterProcessor | Tilengine capabilities and Wobble studied | Original C# general scanline/column algorithms; no source sample port claim. |
| Particles/Particles | Ember architecture studied | Original unified engine. No Extended/Ember runtime source copied. |
| CombatCatalog, ProceduralEffects | Original RetroFX | Distinct IDs, never substitutes for unported source effects. |

Sampled comparison reports: [arrow](validation/arrow-comparison.json), [laser bolt](validation/laser-bolt-comparison.json). Samples are 0, .05, .1, .2, .35 and .49 seconds, seed 1234, original dimensions/default palettes. They do not establish arbitrary-parameter, whole-loop or cross-platform parity. Reproduce with `node scripts/source-parity.mjs`, then the native tests. Node is development-only.

No Codex definition, SpriteFX authored example renderer or Ember texture/preset is claimed implemented. Original recipes use procedural/*, particles/* and combat/* IDs.
