# RetroFX.MonoGame

Native C# / .NET 10 / MonoGame DesktopGL effects framework and desktop test rig.

**Status: buildable 0.1 implementation, not completion of the full attached assignment.** There are 59 runnable entries: two direct PixelFX ports and 57 original recipes, emitter shape demonstrations, raster techniques, post-process modes, lighting and composites. The 441-entry upstream inventory preserves unported source identities. Selecting an unported entry displays its status, without substituting another effect.

## Run the test rig

From this directory in PowerShell:

```powershell
./scripts/run-workbench.ps1
# Or with .NET 10 on PATH:
dotnet run --project tools/RetroFX.Workbench
```

A workspace-local .NET 10 SDK is installed on this machine. Helper scripts select it automatically. To use it directly, first run `. ./scripts/env.ps1`.

### Visual Studio

Open `RetroFX.MonoGame.sln` in Visual Studio 2026 or newer. Set **RetroFX.Workbench** as the startup project, then build/run. `global.json` searches the repository's `.dotnet` SDK installation first and the normal host installation second, allowing stable .NET 10 SDK feature bands from 10.0.100 onward. No special launch environment is needed in Visual Studio. The projects still target `net10.0`.

If the solution was already open when SDK settings changed, close and reopen it to refresh project evaluation. On another machine, install the .NET 10 SDK globally or into `.dotnet`; Visual Studio 2022 cannot build this .NET 10 solution.

The rig includes catalog search, category/source filters, favorites, playback, pause, single-step, restart, looping, scrubbing, speed, pixel/smooth sampling, three render resolutions, palettes, particle parameters, raster/shader controls, simultaneous instances, PNG frames, JSON presets, sprite sheets, light maps and diagnostics. See [the workbench guide](docs/WORKBENCH_GUIDE.md).

## Build and verify

```powershell
./scripts/build.ps1 -Pack
# Optional source comparisons, with reference checkouts and Node:
node scripts/source-parity.mjs
dotnet run --project tests/RetroFX.Tests
```

Compiled HLSL bytecode is included. Ordinary builds do not need the shader compiler or upstream checkouts. For shader changes, install `dotnet-mgfxc` 3.8.6.1 into `.tools` and run `./scripts/build-shaders.ps1`. The standard MGCB equivalent is in `content/shaders/Content.mgcb`.

See [integration](docs/INTEGRATION_GUIDE.md), [results and gaps](docs/IMPLEMENTATION_REPORT.md), [source audit](docs/SOURCE_AUDIT.md), and [continuation plan](docs/ROADMAP.md).

## Tools and samples

```powershell
dotnet run --project tools/RetroFX.Catalog
dotnet run --project tools/RetroFX.Catalog -- --sources
dotnet run --project tools/RetroFX.Validation
dotnet run --project tools/RetroFX.Baker -- --effect procedural/explosion --fps 30 --seed 1234 --output exports
dotnet run --project benchmarks/RetroFX.Benchmarks -c Release
dotnet run --project samples/RetroFX.Sample.Basic
dotnet run --project samples/RetroFX.Sample.Shooter
dotnet run --project samples/RetroFX.Sample.Physics
dotnet run --project samples/RetroFX.Sample.Raster
dotnet run --project samples/RetroFX.Sample.PostProcessing
```

Samples use compiled libraries. Arrow keys move the ship; Space triggers an attack. Physics runs an engine-independent bouncing ball. Right arrow cycles raster/post-process modes. Escape closes each app.

Runtime packages do not require JavaScript, Python, Godot, Tilengine, Ember or MonoGame.Extended. Windows DesktopGL was executed; macOS/Linux remain unverified. External sources are ignored reference checkouts. No other game repositories were edited.

MIT except files carrying MPL-2.0 notices. Preserve [third-party notices](THIRD_PARTY_NOTICES.md) and [covered source obligations](docs/LICENSE_COMPLIANCE.md).
