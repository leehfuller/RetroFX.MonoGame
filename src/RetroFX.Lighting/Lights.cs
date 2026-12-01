using System.Numerics;
namespace RetroFX.Lighting;

public readonly record struct PointLight(Vector2 Position, float Radius, uint Color, float Intensity);
public sealed class LightBuffer(int capacity = 256)
{
    private readonly PointLight[] lights = new PointLight[capacity];
    public int Count { get; private set; }
    public bool Add(PointLight light)
    { if (Count == lights.Length) return false; lights[Count++] = light; return true; }
    public void Clear() => Count = 0;
    public void Render(PixelCanvas canvas)
    { canvas.Place(0, 0); for (int i = 0; i < Count; i++) { var l = lights[i]; canvas.Glow(l.Position.X, l.Position.Y, l.Radius, l.Color, l.Intensity); } }
}
