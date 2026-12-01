using System.Text.Json;
using RetroFX.Presets;
var registry = BuiltInCatalog.Create();
if (args.Contains("--json")) Console.WriteLine(JsonSerializer.Serialize(registry.Definitions.Select(d => new { d.Id, d.Metadata, d.Duration, d.Loop }), new JsonSerializerOptions { WriteIndented = true }));
else if (args.Contains("--sources")) foreach (var g in BuiltInCatalog.Sources.GroupBy(s => s.Repository)) Console.WriteLine($"{g.Key}: {g.Count()} entries, {g.Count(s => s.NativeId != null && registry.Contains(s.NativeId))} implemented");
else foreach (var d in registry.Definitions.OrderBy(d => d.Id)) Console.WriteLine($"{d.Id,-40} {d.Metadata.Kind,-12} {d.Metadata.Status}");
