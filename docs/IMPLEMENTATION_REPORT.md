# Implementation report — 2026-11-30

## Visual Studio SDK fix — 2026-12-01

The previous SDK pin was discoverable only through the local CLI helper, leaving Visual Studio unable to resolve it. `global.json` now explicitly searches `.dotnet` and then the host installation, accepts stable .NET 10 feature bands from 10.0.100 onward, and keeps the projects targeting net10.0. This uses the documented [SDK search-path configuration](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json#paths).

Verified using Visual Studio 2026 Professional 18.12's own MSBuild.exe, without sourcing scripts/env.ps1: all 22 solution projects restored and built successfully in Debug, with no reported warnings/errors. The standard system `dotnet` host also resolved the workspace-local 10.0.404 SDK. All 78 tests passed. Logs: artifacts/visual-studio-build.log and artifacts/visual-studio-tests.log. Reopen an already loaded solution to refresh Visual Studio's SDK evaluation.

**Partial implementation; full prompt acceptance has not been met.**

The solution contains 11 runtime modules, four tools, five runnable MonoGame samples, a native test harness and CPU benchmark: 22 projects. .NET 10 / MonoGame DesktopGL 3.8.6.1. Release builds passed with zero warnings/errors. Local packages are in artifacts/packages; no remote publication occurred.

## Coverage

| Source | Discovered | Source effects implemented | Sampled source comparisons |
|---|---:|---:|---:|
| PixelFX | 244 effects | 2 | 2 |
| SpriteFX | 34 definitions | 0 | 0 |
| Pixel VFX Codex | 138 effects | 0 | 0 |
| Ember | 4 example presets | 0; native architecture only | 0 |
| Tilengine | 4 selected reference samples | 0 direct ports; 12 original raster modes | 0 |
| VesperaFX | 10 include modules + 7 examples | No full source-file conversions claimed; 12 native modes | 0 source-suite comparisons |

The 441 upstream entries are tracked separately from 59 runnable native entries. Direct ports: pixelfx/projectiles/laser-bolt and pixelfx/projectiles/arrow. The other 57 entries are original recipes, emitter demonstrations and techniques. Repository-license-eligible code is inventoried; unused restricted fonts/assets are excluded.

Laser/arrow color and light buffers matched exactly at six timestamps each, seed 1234, original dimensions/default palettes. Committed reports: docs/validation/. These establish sampled cases only, not whole-catalog/cross-platform parity. Fully visually validated effects across all requested settings/platforms: zero; sampled source-buffer-verified ports: two. Inventory marks all 441 source-code entries eligible under the recorded repository license, subject to the asset exclusions and continuing per-port review in SOURCE_AUDIT.md.

## Executed verification

- Release build passed, zero warnings/errors.
- Native deterministic, lifecycle, serialization, clock, catalog, phase-import and source-comparison tests: 78 passed, zero failed (including optional source comparisons).
- Headless render smoke: 59/59 native entries passed.
- Desktop workbench opened/rendered/captured; twelve GPU modes rendered and read back.
- Basic, Shooter, Physics, Raster and PostProcessing each launched/rendered/exited successfully with --smoke.
- Baker exported all 59 native entries at 64×64, 4 FPS, .5 seconds. All 118 color/light PNGs decoded through MonoGame with expected dimensions. Source-port sheets and frame/pivot metadata also exported successfully.
- Eleven local NuGet packages generated with notices/licenses and covered shader source. A separate package-only consumer loaded all 59 entries and rendered the arrow without project references.
- CPU benchmark: 100 emitters, 11,892 particles, 240 ticks: 158.71 ms total, .661 ms/tick, zero measured update allocation on this Windows machine. No GPU benchmark claimed.

README.md contains exact commands for every executable; INTEGRATION_GUIDE.md covers project/package/game integration. SOURCE_AUDIT.md/source-lock.json record source SHAs. Windows DesktopGL was executed; macOS/Linux remain unverified design targets.

The test rig can display/test every **implemented** entry and expose every inventoried source entry's status. It **cannot display unported effects**. Complete upstream porting, advanced editors, SpriteFX/Codex rendering, full quality audits, temporal shaders, stress benchmarks and platform acceptance remain. ROADMAP.md provides continuation instructions.
