namespace RayTracer;

public static class ColorWriter
{
    public static void WriteColor(TextWriter output, Vec3 color)
    { 
        int r = (int)(255.999 * color.X);
        int g = (int)(255.999 * color.Y);
        int b = (int)(255.999 * color.Z);
        
        output.Write($"{r} {g} {b}\n");
        }
}