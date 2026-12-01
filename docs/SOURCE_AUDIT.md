# Source audit

Locked repositories inspected on 2026-11-30. [Machine lock](source-lock.json), [JSON inventory](../content/catalog/source-inventory.json), [human inventory](EFFECT_CATALOG.md).

| Repository | Commit | Language | Declared license | Entries |
|---|---|---|---|---:|
| [PixelFX](https://github.com/patch-gg/pixelfx) | 5294518ce7c72e48b6100a744596e0acf57f2826 | JavaScript | MIT | 244 |
| [SpriteFX](https://github.com/HoangLong256/spritefx) | e5867cc05f6e1dc6207b8e1c3c65cef75e6ba51a | Python | MIT | 34 |
| [Pixel VFX Codex](https://github.com/888wing/pixel-vfx-codex) | 7636ee640563ecdb018e3afb6e8a92f260e4f4bc | JavaScript | MIT | 138 |
| [Ember](https://github.com/MonoGame-Extended/Ember) | 310192c44c84798eedb7b0d5e3f059fbcbe0c606 | C# | MIT | 4 |
| [Tilengine](https://github.com/megamarc/Tilengine) | 79895a48f0e316e2ba9086e8726d875efa315f6e | C | MPL-2.0 | 4 |
| [VesperaFX](https://github.com/devkcud/VesperaFX) | 048e40611f5d710f653130c68c5613a164f6f564 | Godot shader | MPL-2.0 | 17 |

Counts are not interchangeable. PixelFX counts exported modules with metadata; SpriteFX counts authored example specifications; Codex counts metadata entries; Ember counts four .ember XML examples; Tilengine counts selected relevant reference samples (Wobble, Scaling, ColorCycle, Mode7); VesperaFX counts ten include modules and seven example shaders. Utilities are not standalone visual effects. The three authored effect catalogs are fully enumerated; Tilengine's entire engine is outside scope.

## Capability and inspection matrix

| Source | Inspected material | Reusable capabilities | Decision/status |
|---|---|---|---|
| PixelFX | core math/fx/color/painter/sim/shapes; metadata across every effect module; projectile laser/arrow and helpers; water/weather examples; categories, LICENSE, NOTICE | Hash/Mulberry32, procedural animation, pixel primitives, color/light buffers, simulation | Native primitives and two direct projectile ports. Remaining 242 effects unported. Actor rigs, moves and simulated smoke require further porting. |
| SpriteFX | fx/spec.py, timeline.py, layers/shape.py, example definitions, schema layout, pyproject, LICENSE | Tick phases, classic/smooth cadence, holds, ramps, SDF, noise/erosion, stamps and audits | Native phase importer tested. All rendering layer kinds explicitly reported unsupported. No authored renderer port claimed. |
| Codex | data/meta.json, engine/kit.js, fx/plasma-bolt.js, README/authoring descriptions, LICENSE | Charge/core/slash/travel/impact/aftermath, projection and crowd LOD | Original native 2D composites, not catalog ports. All 138 authored effects unported. Future adaptations must remove gameplay/crowd kill logic. |
| Ember | project dependencies, .gitmodules, ModifiersView.cs, four XML presets including spark, asset inventory, LICENSE | Profiles, modifier lists, interpolators, serialization/editor architecture | One native particle engine and basic live parameter editing. No Extended dependency. XML/texture import unimplemented. |
| Tilengine | Wobble.c, Layer.c, sample inventory, LICENSE | Per-line horizontal displacement, column offsets, palettes/scaling | Twelve original native raster techniques. No covered C file, tile asset or binary copied into runtime. Reference samples not marked ported. |
| VesperaFX | README, main/include/example inventory, CRT/dither/palette includes, LICENSE | CRT/VHS relationships, Bayer quantization, warp/palette methodology | Twelve GPU modes plus CPU reference. Not a full conversion of inventoried files. LUT, history trails, PS1, blue noise/error diffusion remain incomplete. |

## Assets and dependencies

PixelFX NOTICE identifies MIT Sprite Fusion/Hugo Duprez algorithms and Hollow Crown animation code. Its Patch Pixel gallery font is **all rights reserved** and excluded. No gallery images/fonts are copied. Arrow patterns are source-code arrays under MIT and retain attribution.

SpriteFX uses numpy, Pillow and jsonschema; none is a RetroFX runtime dependency. Codex references 00GameDevs inspiration; no Codex code/assets are redistributed yet. Ember uses MonoGame.Extended/Hexa.NET.ImGui and bundles JetBrains Mono/Font Awesome assets; none is copied. Its submodule was not fetched because no Extended code is incorporated. Tilengine sample game artwork and SDL dependency are excluded. VesperaFX example screenshots, palettes, textures and demo GIF are excluded.

The sole external gameplay NuGet dependency is MonoGame.Framework.DesktopGL 3.8.6.1. Its stable version list was checked before pinning. Its packaged native platform libraries retain their own license requirements.

Inventory eligibility records repository-licensed source-code conversion, **not permission to redistribute every asset**. Review each unused asset before any future inclusion. No source effect is currently classified license-blocked; restricted fonts/assets are excluded separately. Detailed per-effect legal/algorithm review continues as ports are added.
