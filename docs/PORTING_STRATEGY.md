# Porting strategy

Use source-prefixed IDs only for corresponding implemented algorithms. Original recipes retain procedural/*, particles/*, combat/*, raster/*, shaders/* and lighting/* IDs. Never map hundreds of source names to generic effects.

PixelFX: preserve metadata, origin, dimensions, palette, seed/hash, simulation, back/front ordering and timing. Laser/arrow demonstrate the process. Compare color/light buffers separately before PNGs, whose clamped-byte rounding can differ. Extend development reference renders/native tests per port. Actor and simulation helpers need full translations rather than approximations.

SpriteFX: finish keyed values, SDF coverage, ramps, noise, erosion and particle stamps on its tick clock. The native importer preserves classic/fast/hold semantics and reports all rendering kinds unsupported. Parsing JSON alone does not implement an authored effect.

Codex: separate projection/scene presentation from attack algorithms. Document each 2D adaptation and lost camera/crowd behavior. Omit damage/kill logic. Do not relabel the original charged-plasma recipe as a Codex port.

Ember: reuse the existing particle engine, adding validated XML migration/editor controls and reviewing texture licenses. Tilengine: implement focused scanline/column/palette operations; direct covered-file adaptations require MPL notices/source. VesperaFX: extend marked HLSL/CPU source and preserve settings relationships; handle LUT/history requirements separately.

Every port must update registration, source inventory, provenance/license notices, source comparisons, tests, roadmap and workbench status. Sampled parity is not full parameter/platform validation.
