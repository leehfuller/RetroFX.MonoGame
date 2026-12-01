namespace RetroFX;

public delegate void FrameProcessor(ReadOnlySpan<uint> source, Span<uint> target, int width, int height, double time, EffectOptions options);
public sealed class FilterDefinition(string id, EffectMetadata metadata, FrameProcessor processor) : IEffectDefinition
{
    public string Id { get; } = id;
    public EffectMetadata Metadata { get; } = metadata;
    public double Duration => 8;
    public bool Loop => true;
    public IEffectInstance Create(EffectOptions options) { options.Validate(); return new Instance(this, options, processor); }
    private sealed class Instance(FilterDefinition d, EffectOptions o, FrameProcessor processor) : EffectInstance(d, o)
    {
        private uint[] scratch = [];
        public override void Render(PixelCanvas canvas)
        {
            if (!IsAlive) return;
            if (scratch.Length != canvas.Color.Length) scratch = new uint[canvas.Color.Length];
            canvas.Composite(scratch);
            processor(scratch, canvas.Color, canvas.Width, canvas.Height, LocalTime, Options);
            Array.Clear(canvas.Light);
        }
    }
}
public static class TestScene
{
    public static void Render(PixelCanvas canvas, double time = 0)
    {
        for (int y = 0; y < canvas.Height; y++) for (int x = 0; x < canvas.Width; x++)
        {
            double u = (double)x / canvas.Width, v = (double)y / canvas.Height;
            bool tile = ((x / 16) + (y / 16)) % 2 == 0;
            canvas.Color[y * canvas.Width + x] = PixelCanvas.Rgba((int)(u * 200 + (tile ? 25 : 0)), (int)(v * 200 + (tile ? 25 : 0)), (int)((1 - u) * 180));
        }
        canvas.Place(canvas.Width * .5, canvas.Height * .5);
        canvas.Disc(Math.Sin(time) * canvas.Width * .2, 0, canvas.Height * .2, 0xffe8daff);
        canvas.Ring(0, 0, canvas.Height * .35, 0xffffffff);
    }
}
