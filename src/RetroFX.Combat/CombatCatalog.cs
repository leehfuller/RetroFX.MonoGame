using RetroFX.Animation;
namespace RetroFX.Combat;

public static class CombatCatalog
{
    public static void Register(EffectRegistry registry)
    {
        registry.Register(new CompositeDefinition("combat/charged-plasma", "Charged plasma attack", 3.5, false, registry,
            [new("procedural/plasma", 0, .7), new("procedural/beam", .7, .8), new("procedural/explosion", 1.5, 2)],
            [new(.65, "Charged"), new(.7, "Fired"), new(1.5, "Impact"), new(1.5, "CameraShake", .7f), new(1.52, "ScreenFlash", .5f)]));
        registry.Register(new CompositeDefinition("combat/missile-impact", "Missile impact", 3, false, registry,
            [new("particles/sparks", 0, 2), new("procedural/explosion", 0, 2.4), new("particles/smoke", .2, 2.8)], [new(0, "Impact")]));
    }
}
