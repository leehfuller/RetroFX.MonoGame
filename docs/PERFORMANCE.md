# Performance

Measured 2026-11-30 on this Windows 10.0.19045 machine, Release .NET 10.0.15: 100 independently seeded fire emitters, warmed for 120 ticks, then updated for 240 ticks at 120 Hz. End count: 11,892 particles. Total 158.71 ms; 0.661 ms/tick; zero measured managed allocation in the timed update region. Raw output: artifacts/benchmark.txt.

Repeat with `dotnet run -c Release --project benchmarks/RetroFX.Benchmarks`. This is a single Stopwatch-based CPU measurement, not a hardware-independent guarantee or GPU result. JIT/load/hardware affect results.

Full-canvas CPU rendering/uploads scale with resolution and effects. Instance creation, replay seeking, export and workbench UI allocate. Source projectile ports preserve callback-based operations and are not allocation-free draw paths. Particle updates cache their step delegates and do not allocate in the measured region. Composite normal updates advance children; explicit seeks replay them.

The desktop rig rendered/read back twelve GPU modes. No GPU elapsed-time, overlapping-lights, overdraw, multi-pass stress or macOS performance result is claimed. These remain required before production acceptance.
