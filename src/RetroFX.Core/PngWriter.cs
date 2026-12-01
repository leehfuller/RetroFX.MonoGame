using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
namespace RetroFX;

/// <summary>Minimal PNG encoder for straight-alpha RGBA buffers; requires no graphics context.</summary>
public static class PngWriter
{
    public static void Save(string path, int width, int height, ReadOnlySpan<uint> pixels)
    {
        if (width <= 0 || height <= 0 || (long)width * height != pixels.Length) throw new ArgumentException("PNG dimensions mismatch.");
        using var file = File.Create(path); file.Write(new byte[] { 137,80,78,71,13,10,26,10 });
        Span<byte> header = stackalloc byte[13]; BinaryPrimitives.WriteInt32BigEndian(header, width); BinaryPrimitives.WriteInt32BigEndian(header[4..], height); header[8] = 8; header[9] = 6; header[10] = header[11] = header[12] = 0;
        Chunk(file, "IHDR", header);
        using var compressed = new MemoryStream();
        using (var zip = new ZLibStream(compressed, CompressionLevel.Optimal, true))
        {
            byte[] row = new byte[checked(width * 4 + 1)];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++) BinaryPrimitives.WriteUInt32LittleEndian(row.AsSpan(1 + x * 4), pixels[y * width + x]);
                zip.Write(row);
            }
        }
        Chunk(file, "IDAT", compressed.GetBuffer().AsSpan(0, (int)compressed.Length)); Chunk(file, "IEND", []);
    }
    private static void Chunk(Stream file, string type, ReadOnlySpan<byte> bytes)
    {
        Span<byte> word = stackalloc byte[4]; BinaryPrimitives.WriteInt32BigEndian(word, bytes.Length); file.Write(word);
        byte[] name = Encoding.ASCII.GetBytes(type); file.Write(name); file.Write(bytes); uint crc = 0xffffffff;
        void Update(byte b) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xedb88320u : 0); }
        foreach (byte b in name) Update(b); foreach (byte b in bytes) Update(b);
        BinaryPrimitives.WriteUInt32BigEndian(word, ~crc); file.Write(word);
    }
}
