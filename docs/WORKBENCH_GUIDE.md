# Workbench / test rig

Run `scripts/run-workbench.ps1` or `dotnet run --project tools/RetroFX.Workbench`. Add `-- --effect ID` to select an implemented entry initially.

Click a row, or use Up/Down; mouse wheel scrolls the catalog. Click SEARCH or press `/` to search names, IDs and tags. Enter exits editing; Backspace edits. CATEGORY and SOURCE buttons cycle filters. RUNNABLE toggles the full source inventory, including unavailable entries. Favorites persist in `workbench-favorites.json`. Unported entries are labeled and cannot run.

Space toggles playback. N/STEP advances 1/120 second. R restarts. L toggles loop override. Click the timeline to seek. SPEED cycles .25/.5/1/2. Stateful seeking uses deterministic replay. Click the preview to add a one-shot instance. Extra instances finish independently; selection changes do not stop them immediately.

BACKGROUND cycles checkerboard/black/light. GRID shows grid/origin. CHANNEL inspects composition, color or light. RES cycles actual rendering between 320×180, 640×360 and 160×90 in the same preview area. PIXEL/SMOOTH controls drawing/sampling. Soft-disc rasterization exists, but source ports remain pixel-designed; changing resolution does not produce newly authored high-resolution art.

PROPERTIES / SWITCH PANEL opens particle controls: velocity multiplier, size, rate, gravity, drag and turbulence. Normal controls include scale, shader/raster strength, emission multiplier, frequency, mosaic/pixel size and quantization levels. Parameters apply only to relevant kinds. Emitter shapes are separate `particles/shapes/*` entries. Palettes apply to procedural/particle effects; the current shader palette mode uses a fixed green luminance mapping. Curve dragging and arbitrary modifier editing remain unavailable.

| Action | Result |
|---|---|
| F5 | Render-smoke every implemented native definition. Does not claim source parity. |
| F6 | Current GPU preview to exports/frame.png. |
| F7 | Native JSON preset to exports/preset.json. |
| F8 | PNG sheet, separate light sheet and frame/pivot JSON. Uses CPU references for shaders. |

Exports overwrite corresponding names. Diagnostics report FPS, CPU update/draw time, live particles, extra instances and update-thread allocation deltas. FPS requires warm-up. GPU timing/draw-call/resource accounting is not implemented.

Full timeline/curve/modifier authoring, thumbnails, arbitrary zoom, region editing, shader reorder UI, A/B/intermediate-pass views, GIF, drag/drop imports and complete upstream ports remain outstanding. Shader ordering exists through the code API.

Automated desktop check: `dotnet run --project tools/RetroFX.Workbench -- --smoke`. It captures `artifacts/workbench.png`, renders/reads back twelve GPU modes, then exits. This verifies rendering, not every interactive control.
