# RetroFX continuation

Read docs/ROADMAP.md and docs/IMPLEMENTATION_REPORT.md before modifying this implementation. The attached full request is preserved in docs/IMPLEMENTATION_REQUEST.md. Full acceptance is incomplete; never label unported source IDs implemented by assigning generic recipes.

Use `. ./scripts/env.ps1` to select the local .NET 10 SDK. `scripts/build.ps1 -Pack` builds/tests/validates/packages. Reference checkouts under external/ are ignored development inputs. Source lock and inventory are in docs/source-lock.json and content/catalog/source-inventory.json. The runtime must remain native C# without upstream runtime dependencies.

For source changes, preserve file-level license/provenance, update inventory and extend real source comparisons. Two projectile ports already match source color/light buffers at six times. `node scripts/source-parity.mjs` regenerates optional comparison inputs. Do not confuse sampled matches, render smoke tests and full visual acceptance.

HLSL compilation: matching local mgfxc via scripts/build-shaders.ps1. Covered shader CPU/HLSL source is MPL-2.0 and must remain packaged with notices. Do not incorporate restricted fonts or unreviewed assets.
