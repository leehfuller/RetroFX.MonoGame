# Roadmap and continuation instructions

The full assignment is preserved in IMPLEMENTATION_REQUEST.md. **Acceptance is incomplete.** This session leaves a buildable native framework/test rig and two source ports with sampled buffer comparisons. Do not report the 441 source inventory entries as implemented effects.

| Phase | Current state | Remaining acceptance work |
|---|---|---|
| Sources/audit | Six repositories inspected; complete exported PixelFX/SpriteFX/Codex catalog enumeration | Deep per-effect algorithm/third-party review during further ports. Tilengine/Vespera counts represent reference files/techniques. |
| Core | Tested native foundation | Sprite-sheet player, advanced resource/camera/culling APIs and production API review. |
| Particles | One native engine and basic parameter editor | Surface/mesh emitters, authorable modifier chains, Bezier curves, particle chaining, snapshots, texture sprites and complete editor. |
| PixelFX | 2/244 effects ported | Remaining 242 individually listed as NotPorted. Preserve source behavior; no generic aliases. |
| SpriteFX | Phase/cadence/hold importer | All 34 authored example renderers unported; SDF/noise/erosion/stamp engines and complete quality rules. |
| Codex | Original native combat infrastructure | All 138 definitions unported; documented 2D adaptations and source comparisons. |
| Raster | 12 original techniques | Full indexed palette banks/cycles/transitions, per-line tables and region/layer stacks. |
| Shaders | 12 GPU modes plus CPU reference | Source parameter-equivalent LUT/PS1/history/blue-noise/error diffusion features and multi-pass benchmarks. |
| Workbench | Working catalog test rig/basic live editing | Thumbnails, full track/keyframe/curve/modifier authoring, regions, arbitrary zoom, shader reorder/intermediate-pass UI. |
| Baking | Native sheets, light maps, frame/pivot JSON, group/catalog CLI | GIF, events/tags, richer metadata and GPU-context batch export. |
| Validation | Native tests, sampled source parity, render smoke, CPU benchmark | Remaining source comparisons, quality thresholds, cross-platform and GPU/overdraw benchmarks. |
| Packaging | Local packages generated | Release metadata policy, CI and platform/consumer acceptance. No external publication. |

## Resume without repeating discovery

1. Read IMPLEMENTATION_REPORT.md, SOURCE_PROVENANCE.md and WORKBENCH_GUIDE.md. Checkouts exist in external/, local SDK in .dotnet/, compiler in .tools/. Run `. ./scripts/env.ps1` in PowerShell.
2. Run `scripts/build.ps1`. Regenerate source inputs with `node scripts/source-parity.mjs`, then run native tests. Embedded shader bytecode is included; ordinary builds need no upstream tools.
3. Choose the next NotPorted PixelFX entry from content/catalog/source-inventory.json, preferably a neighboring projectile. Inspect its complete helper dependencies. Translate the actual algorithm, register its exact source ID, preserve dimensions/origin, extend source comparisons and update the inventory/status.
4. Port SpriteFX keyed-value/SDF/noise/layer engines on the existing native timeline clock. Cadence/hold semantics have a native test. Unsupported rendering layers must remain explicit, not silently approximated.
5. Implement an editable composite document/timeline UI before describing the workbench as a full editor. CompositeDefinition already provides recursion checks and game-owned markers.
6. `scripts/acquire-sources.ps1` respects the source lock and refuses mismatching existing checkouts without overwriting changes. `scripts/inventory.cjs` generates JSON/Markdown from development-only JS metadata and authored data.
7. Keep MPL-covered shader sources in packages, preserve asset exclusions, and update attribution per actual inclusion.

## Known limitations

Core renderers use CPU canvases and full-buffer uploads. There is no spatial culling, per-play particle array pool or GPU lighting. Very large update gaps retain simulation backlog; effect Time can lead simulation until it drains. Explicit composite replay can be expensive. Source projectile draw callbacks allocate. Light maps are additive RGB, not occlusion-aware lighting. Moving-follow replay requires the same caller-supplied transform history; only fixed inputs are inherently replayable. Source pixel art does not become re-authored smooth artwork. Parameters have only partial schemas. Workbench saves presets; baker loads them. No root git repository existed, so no commit was made.
