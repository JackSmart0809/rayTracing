namespace RayTracer;

public static class ColorWriter
{
    private static readonly Interval Intensity = new(0.000, 0.999);
    public static void WriteColor(TextWriter output, Vec3 color)
    { 
        int r = (int)(256 * Intensity.Clamp(color.X));
        int g = (int)(256 * Intensity.Clamp(color.Y));
        int b = (int)(256 * Intensity.Clamp(color.Z));

        output.Write($"{r} {g} {b}\n");
        }
}