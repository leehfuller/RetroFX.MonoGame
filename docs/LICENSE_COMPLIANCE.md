# License compliance

Original RetroFX code is MIT. PixelFX ports, math/painter adaptations and SpriteFX timeline semantics retain MIT attribution in source and THIRD_PARTY_NOTICES.md. Source was inspected; no clean-room claim is made.

`content/shaders/PostProcess.fx` and `src/RetroFX.Shaders/PostProcessSettings.cs` carry MPL-2.0 notices for the VesperaFX-informed conversions. Applicable NuGet packages include covered source files and `licenses/MPL-2.0.txt`. RetroFX.Shaders and RetroFX.MonoGame advertise `MIT AND MPL-2.0`. Compilation into a DLL does not remove file-level source obligations. Preserve notices and make covered source, including downstream modifications, available when redistributing covered executable code.

Tilengine was inspected for scanline/column capabilities; no C file or binary dependency is redistributed in runtime packages. RasterProcessor contains original C# implementations of those general techniques. Future direct adaptations of covered Tilengine files must retain MPL notices and disclose covered source.

All packages include third-party notices and license texts. Restricted Patch Pixel fonts, Ember fonts/textures, Tilengine game assets and VesperaFX demo assets are excluded. BitmapFont contains original bitmap glyphs.

MIT and MPL permit commercial distribution subject to their respective terms. This records actual included material, not a completed review of future ports or every MonoGame native dependency. Before distributing a game, inventory its actual files and preserve the MonoGame and bundled SDL/OpenAL/native dependency notices.
